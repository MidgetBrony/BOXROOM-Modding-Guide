# BoxMate distribution and manifests

> New to this? Start with the [plain-English version](Start-Here/BoxMate.md).

BoxMate is the Windows and Linux/Steam Deck manager for BOXROOM mods and companion tools. It discovers packages through manifests, resolves required dependencies, downloads GitHub release assets, verifies SHA-256 and installs the files. This guide describes the inspected **BoxMate 1.4.4 source**, not a live verification of the public service.

For newer builds, check the [BoxMate source and releases](https://github.com/MidgetBrony/BoxMate/releases) and the [current catalogue](https://github.com/MidgetBrony/BoxMate-Mods). The package's Experimental warning is separate from its release channel. Test the exact package and channel your players will use; a ZIP on disk is not proof the updater picked it up. When adding updater diagnostics, make the copied report actionable and omit personal paths, credentials and private URLs.

## The three manifest types

| `type` | Purpose | Install location |
| --- | --- | --- |
| `mod` (default) | A BOXROOM mod and its runtime files | Allowed paths within the selected game folder |
| `tool` | A separate desktop companion program | Per-user `BoxMate/Tools/<id>` directory |
| `collection` | A catalogue of repositories | No release of its own; expands member manifests |

These manifests are separate from the game's Workshop furniture `manifest.json`. BoxMate describes distribution and dependencies; the game's `ModManifest` describes imported furniture models. They also do not replace MelonLoader assembly attributes.

## How players discover your mod

Put `manifest.json` at your GitHub repository root. Players can add `OWNER/REPOSITORY`, the full repository URL, or a direct HTTPS manifest URL in BoxMate. Repository discovery tries `main`, then `master` if the first manifest returns 404. A GitHub `/blob/...` page is not a repository source or raw JSON URL.

The built-in catalogue is the `MidgetBrony/BoxMate-Mods` collection. Inclusion adds your repository to its `mods` array; it does not copy your release metadata into the catalogue. A separately added repository can be installed without catalogue inclusion.

## Complete mod example

Save this as your repository's `manifest.json`. Replace the example identity and repository, and set dependency minimums to the versions you actually require. This example uses the inspected SDK baseline. It expects a ZIP containing `Mods/ExampleMedia.dll` and any additional consumer-owned assets, with no outer wrapper directory.

```json
{
  "schemaVersion": 1,
  "type": "mod",
  "id": "yourname-example-media",
  "name": "Example Media",
  "author": "Your Name",
  "description": "Adds a custom physical media library to BOXROOM.",
  "repository": "https://github.com/OWNER/ExampleMedia",
  "requirements": {
    "melonLoader": "0.7.0"
  },
  "dependencies": [
    {
      "manifest": "https://raw.githubusercontent.com/MidgetBrony/ModsPanel/refs/heads/master/manifest.json",
      "minimumVersion": "2.6.2",
      "required": true
    },
    {
      "manifest": "https://raw.githubusercontent.com/MidgetBrony/BR-MediaAPI/refs/heads/main/manifest.json",
      "minimumVersion": "1.0.2",
      "required": true
    }
  ],
  "release": {
    "provider": "github",
    "asset": "ExampleMedia.zip",
    "checksumAsset": "SHA256SUMS.txt"
  }
}
```

Dependency URLs must point to published manifests. The SDK URLs above were checked against their public default branches. Check your own dependency URLs and minimum versions before publishing. For a ModsPanel-only mod, omit the MediaAPI dependency. Declare your directly required SDKs even when another dependency currently brings them in transitively.

## Top-level fields

| Field | Contract |
| --- | --- |
| `schemaVersion` | Required; exactly `1`. |
| `type` | `mod`, `tool` or `collection`; defaults to `mod` when omitted. |
| `id` | Required stable package identity. ASCII letters/digits, `-`, `_` and `.` are accepted. Use a distinctive slug. |
| `name` | Required display name. |
| `author`, `description` | Display metadata. |
| `repository` | For downloadable packages, a full HTTPS `github.com/OWNER/REPOSITORY` URL. |
| `requirements` | Loader/game compatibility metadata; see enforcement limits below. |
| `dependencies` | Required package relationships. Defaults to an empty list. |
| `release` | Download and installation settings for mods/tools. |
| `mods`, `deprecatedMods` | Collection entries and retirement metadata. |

Keep the package ID stable through renames and updates: installed records and dependency handling use it. Duplicate IDs from different manifests are rejected case-insensitively. A display name, assembly name, media ID and BoxMate package ID serve different purposes and need not be identical.

## Release selection and versions

| `release` field | Behavior |
| --- | --- |
| `provider` | Only `github` is supported; this is also the default. |
| `asset` | Exact filename or wildcard pattern shared across platforms. |
| `assetWindows`, `assetLinux` | Platform-specific selection; falls back to `asset` when the relevant field is absent/null. |
| `checksumAsset` | Exact checksum asset filename, used when the selected GitHub asset has no valid digest. |
| `destination` | ZIP destination prefix, or full relative destination filename for a non-ZIP asset. |
| `entryPoint` | Tool launch path relative to its install root. |
| `entryPointWindows`, `entryPointLinux` | Platform overrides for the tool launch path. |

BoxMate queries the repository's `/releases/latest` endpoint. A source push or a tag without a release does not provide an update. There is no manifest version field, tag pinning field or prerelease-channel selector in this schema. Package version is the returned release tag with leading `v`/`V` removed.

Asset matching is case-insensitive, anchored to the whole name, and supports `*` and `?`. Exactly one asset must match. For example, `ExampleMedia-v*.zip` fails if the same release contains both matching platform archives. Use platform-specific patterns in that case. Prefer omitting an unused platform field to setting it to an empty string, because an empty override does not fall back.

Use simple numeric tags such as `v1.2.3` for dependency compatibility. Minimum versions use .NET `Version.TryParse`, not a full SemVer range parser: `>=1.2.3`, `1.2.3+`, prerelease labels and build metadata are not supported minimum expressions.

## Dependency resolution

Each dependency has `manifest` (an HTTPS source), optional `minimumVersion`, and `required` (defaults to true). Required dependencies are traversed recursively and installed before the requesting package. Cycles are rejected. `required: false` entries are skipped by the resolver and installer; they are not automatically offered as optional installs.

Use direct raw HTTPS manifest URLs for dependency declarations. The repository-root discovery path exists for added sources, but this version's minimum-version and installation-order lookups rely on resolved manifest URL identity. A repository shorthand is unsuitable for `dependencies[].manifest`, and repository URLs are not interchangeable with resolved raw URLs throughout these checks.

BoxMate compares the dependency's resolved latest-release version with the minimum. It does not search historical releases for a compatible combination. Dependency installation is sequential; if a later package fails, earlier successfully installed dependencies can remain installed.

Declare the runtime assembly dependency in your mod too:

```csharp
[assembly: MelonAdditionalDependencies("BR_MediaAPI", "ModsPanel")]
```

BoxMate fetches the packages; MelonLoader handles loading their assemblies. `br-mediaapi` is the package ID, `BR_MediaAPI` is the assembly name, and `BR-MediaAPI` is its product name.

## Requirements: what is actually enforced

`requirements.melonLoader` is displayed as a minimum requirement. When the requested mod declares it and MelonLoader is missing, the main UI installs the latest loader before installing the mod. The package installer's requirement check checks for the `MelonLoader` directory; it does **not** compare the installed loader version against the declared string. Declare the requirement on your own mod rather than relying only on a dependency to trigger setup.

`requirements.gameVersion` is displayed on the package card but is not enforced as a game-version constraint in the inspected installer. Document and test compatibility yourself. Neither field establishes runtime compatibility simply by being present.

## ZIP layouts and destinations

For mods, use paths under `Mods`, `Plugins`, `UserLibs`, `UserData`, or the narrowly scoped `BOXROOM_Data/Plugins/x86_64` native-runtime directory. Other game data destinations are unsupported.

### Game-root layout: omit destination

```text
ExampleMedia.zip
  Mods/ExampleMedia.dll
  Mods/examplemedia_assets
  BOXROOM_Data/Plugins/x86_64/example-native.dll
```

The native library line is only needed if your mod requires one. Do not include an enclosing `ExampleMedia/` folder. A top-level README or licence file also needs an allowed installation location if included in a mod ZIP; keep package documentation in a suitable mod-owned subdirectory or publish it separately.

### Flat mod layout: destination Mods

```json
"release": {
  "provider": "github",
  "asset": "ExampleMedia.zip",
  "checksumAsset": "SHA256SUMS.txt",
  "destination": "Mods"
}
```

Here the ZIP contains `ExampleMedia.dll` and `examplemedia_assets` at its root. BoxMate prefixes `Mods/`. Entries already starting with the configured prefix are not prefixed again. Avoid mixing flat and game-root layouts: an entry under `UserData/` combined with destination `Mods` becomes `Mods/UserData/...`.

### Single file

For an asset named `ExampleMedia.dll`, use `"destination": "Mods/ExampleMedia.dll"`. A non-ZIP download requires a full destination. The package installer only expands `.zip`; a `.tar.gz` is treated as a single file, not unpacked. Companion-tool releases should therefore use ZIPs for BoxMate installation even if you also publish tarballs for manual users.

## Checksums

BoxMate first uses a valid `sha256:` digest from the GitHub asset metadata. If absent, it reads `release.checksumAsset` and selects a SHA-256 line for the downloaded filename. A digest must be 64 hexadecimal characters. A conventional file has one line per archive:

```text
<actual 64-character SHA-256>  ExampleMedia.zip
```

Generate the file from the final archive, then upload both assets to the same release. This PowerShell example writes a usable checksum file when run beside your finished archive:

```powershell
$packagePath = Join-Path $PWD 'ExampleMedia.zip'
$packageHash = (Get-FileHash -LiteralPath $packagePath -Algorithm SHA256).Hash.ToLowerInvariant()
"$packageHash  ExampleMedia.zip" | Set-Content -LiteralPath 'SHA256SUMS.txt' -Encoding ascii
```

The downloaded file is hashed before extraction. A checksum is verified on download; the installed-state status is not a continuing file-integrity scan.

## Installation, updates and uninstall

Mod records live in `UserData/BoxMate/installed.json`. Each records ID, name, version, manifest URL, archive SHA-256 and installed file paths. Treat this as BoxMate-owned state.

Status checks compare the recorded version string with the resolved release version and check that recorded files exist. A different version is marked outdated; missing files make the package modified. A same-version changed binary is not detected by a byte-level hash comparison. Publish a new version for updates instead of silently replacing an existing archive.

The installer stages content, checks destinations and duplicate paths, backs up files being replaced, and rolls back recorded replacements if the copy loop fails. This is a per-package copy rollback, not an atomic transaction over the entire dependency graph or every post-copy action.

Updates record the new file list but do not reconcile and delete every path omitted from the new package. Plan explicitly for renamed/retired DLLs so an obsolete assembly is not left loading beside its replacement. Do not assume repair performs that cleanup either.

Uninstall removes recorded files, preserves paths also recorded by other installed packages, and blocks removal of a mod dependency required by another resolved installed mod. Newly created user files that were never recorded are not part of that list. Conversely, a default config shipped in the ZIP is recorded and can be overwritten on update or removed on uninstall. Prefer creating editable configuration at first run when missing.

## Companion tools

Tools such as Boxroom Studio and BR-QImport install separately from the game. Use this complete structural example with your own identity and release files:

```json
{
  "schemaVersion": 1,
  "type": "tool",
  "id": "yourname-example-tool",
  "name": "Example BOXROOM Tool",
  "author": "Your Name",
  "description": "A desktop companion for BOXROOM.",
  "repository": "https://github.com/OWNER/ExampleTool",
  "requirements": {},
  "dependencies": [],
  "release": {
    "provider": "github",
    "assetWindows": "ExampleTool-v*-win-x64.zip",
    "assetLinux": "ExampleTool-v*-linux-x64.zip",
    "checksumAsset": "SHA256SUMS.txt",
    "entryPointWindows": "ExampleTool.exe",
    "entryPointLinux": "ExampleTool"
  }
}
```

Windows installs under `%LOCALAPPDATA%/BoxMate/Tools/<id>`; Linux uses .NET's per-user LocalApplicationData location. The tool's record is `.boxmate-installed.json` inside its install directory. Entry-point paths are relative to that directory. If the ZIP contains a wrapper folder, include it in the entry point or remove it from the archive.

The installer sets executable permission on the Linux entry point. Do not assume it sets executable permission for every helper program in the package. Package all required runtime files and test the exact installed result. Close the tool before update or uninstall.

## Collections and deprecated packages

```json
{
  "schemaVersion": 1,
  "type": "collection",
  "id": "yourname-boxroom-collection",
  "name": "Example BOXROOM Collection",
  "author": "Your Name",
  "description": "A collection of BOXROOM mods and tools.",
  "mods": [
    { "repository": "OWNER/ExampleMedia", "recommended": true },
    { "repository": "OWNER/ExampleTool", "recommended": false }
  ],
  "deprecatedMods": [
    {
      "id": "yourname-old-mod",
      "name": "[Deprecated] Old Mod",
      "repository": "OWNER/OldMod",
      "replacement": "OWNER/ExampleMedia",
      "reason": "Example Media replaces this package."
    }
  ]
}
```

Collections require at least one `mods` member. Member repositories accept `OWNER/REPOSITORY` or full GitHub repository URLs. `recommended` is parsed metadata but does not drive automatic installation in the inspected resolver. Membership makes packages catalogue entries; their own dependencies still apply.

Deprecated records preserve the old package ID so BoxMate can identify installed copies. The UI presents installed deprecated packages for removal with replacement information; they are not new install candidates. The replacement string is guidance, not an automatic migration or replacement install instruction.

## Author release checklist

1. Set a stable package ID, correct repository, required SDK manifests and precise asset pattern.
2. Build and stage only the complete runtime payload using one of the documented layouts.
3. Create the ZIP and its checksum; inspect paths and dependencies.
4. Publish the GitHub release with a numeric version tag and upload the assets.
5. Publish or update your root manifest. Add catalogue membership after the referenced manifest and release exist.
6. Refresh BoxMate and confirm version, selected filename, dependency resolution and checksum.
7. Install from the published download into a test installation; verify every runtime file and then test in BOXROOM.
8. Test update and uninstall behavior, including any retired filenames or shipped defaults.

This checklist documents the mod release process; publishing this documentation does not change the SDKs or the BoxMate catalogue.

## Troubleshooting

| Symptom | Check |
| --- | --- |
| No manifest found | Root `manifest.json` on main/master, or a direct raw HTTPS source. |
| Latest release has no matching asset | Actual uploaded filename, operating-system override and wildcard. |
| More than one matching asset | Narrow the pattern to one runtime package. |
| Dependency version fails | Numeric release tag and numeric minimum; do not use range notation. |
| Dependency lookup fails with a repository URL | Use a direct raw manifest URL consistently. |
| No SHA-256 / invalid checksum | GitHub digest or checksum asset with the exact archive filename. |
| Files install under the wrong directory | ZIP wrapper and destination prefix. |
| No update after pushing source | Publish a new release; refresh the catalogue. |
| Status says Current despite edited DLL | Status checks version and existence, not per-file hashes. |
| Old DLL remains after an update | Removed archive entries are not automatically cleaned up. |

## Source baseline

Inspected BoxMate 1.4.4 at commit `737f8464c2a606c7e6ef3f2f77a981e202cbab09` (clean checkout). Primary references: `Models/ManifestModels.cs`, `Services/ManifestService.cs`, `Services/ManifestSourceHelper.cs`, `Services/InstallationService.cs`, `MainWindow.axaml.cs`, and `README.md`. Catalogue reference: BoxMate-Mods `manifest.json` at commit `2ba0186bd2a1db65f3e2e7485a4021f3ff5093c5`. See also the BR-MediaAPI repository's `manifest.json` for its actual ModsPanel dependency.

Examples were checked for JSON syntax and against these source contracts. Their example repositories are placeholders; this pass did not publish packages or run a live BoxMate installation.
