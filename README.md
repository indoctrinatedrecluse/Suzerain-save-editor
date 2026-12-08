# Suzerain Save Editor

A Windows desktop app for viewing and editing Suzerain save files. It provides structured editors for the base game, the Rizia DLC, and The Neutral Lens story, along with a save browser and a raw save editor.

> **Back up your saves before editing.** Some variables can have unexpected effects or make a save unusable. After editing, return to the game's main menu and load the save there; reloading from the pause menu may not apply all changes.

## Editors

### Base Game

Edit common campaign values and grouped story, political, economic, military, and relationship variables. The **Exhaustive List** at the bottom provides a searchable, grouped list of additional base-game variables with contextual notes where available.

### Rizia DLC

Edit Rizia's resources, military, diplomacy, family relationships, and other campaign variables. The tab also includes a searchable **Exhaustive List** and the **War Support Mini Guide**, which collects the speech choices for the war address.

### Neutral Lens Story

Edit story-specific values, switches, relationships, correspondents, and sponsorships. Its **Exhaustive List** provides searchable access to additional Neutral Lens variables.

### Save Browser

The browser looks for `.json` saves whose names begin with `Active_`, `FinalSave_`, `ManualSave_`, `Autosave_`, or `TurnSave_`. By default, it checks:

```text
%USERPROFILE%\AppData\LocalLow\Torpor Games\Suzerain
```

Use **Set Save Directory** to choose a different folder. That folder is remembered and used as the default location when loading saves from the other tabs. The list can be sorted by modified date or name in either direction. Selecting a save loads it across the editors so you can switch between saves easily.

### Raw Save Editing

Browse and search the save's raw variables and edit supported boolean and numeric values. The Neutral Lens rating history array is also supported. Raw edits are shared with the structured editors. Use care: editing unlabelled variables can cause unexpected behavior or corrupt a save.

Each structured tab has its own load, save, and export controls as well, so you can work from that tab independently.

## Getting the app

Download the Windows executable from the [GitHub Releases page](https://github.com/indoctrinatedrecluse/Suzerain-save-editor/releases). Release assets are published for Windows x64.

## Build locally

The project uses the **.NET 11 SDK** (pinned to `11.0.100` in `global.json`) and the .NET MAUI Windows workload. On Windows, run:

```powershell
.\build.ps1
```

Or use the shell script from Cygwin or Git Bash:

```bash
./build.sh
```

Both scripts restore, clean, and publish a Windows x64 executable to `bin/Release/net11.0-windows10.0.19041.0/win-x64/publish/SuzerainSaveEditor.exe`. Signing is optional; use `sign` or `nosign` as the script argument. A local `sign` build uses a temporary self-signed certificate.

## Release signing

The GitHub release workflow runs when a `v*` tag is pushed. The tag must be annotated with either `sign` or `nosign` as its message. For signed releases, configure these GitHub repository secrets:

- `CODE_SIGNING_CERTIFICATE_BASE64`: Base64-encoded PFX certificate.
- `CODE_SIGNING_CERTIFICATE_PASSWORD`: PFX password.
- `CODE_SIGNING_TIMESTAMP_URL`: RFC 3161 timestamp URL.

If signing credentials are not configured, a `sign` release falls back to an unsigned executable. A self-signed certificate does not establish public trust or remove Windows SmartScreen warnings; it is intended for testing or controlled distribution.

To generate a self-signed certificate for local testing or to prepare signing secrets, run:

```powershell
.\generate-code-signing-secrets.ps1 -CopyBase64ToClipboard
```

Never commit the generated PFX, password, Base64 certificate, or GitHub secret values.
