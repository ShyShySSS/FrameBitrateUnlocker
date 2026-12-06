# Frame Driver Rate Modifier

A simple Windows utility for unlocking the bitrate ceiling of SteamVR's Steam Link.

## Features

- **Auto-Detection**: Automatically locates `driver_vrlink.dll` (including custom Steam Library folders) and `steamvr.vrsettings`.
- **Bitrate Ceiling Patching**: Patches both Dongle and Steam Link overall bitrate limits to **500 Mbps**, **1 Gbps **, or **2 Gbps **.
- **Settings Synchronization**: Updates `targetBandwidth` in `steamvr.vrsettings`—supports setting it to **Auto** (removes manual cap), **1000**, or matching the selected DLL bitrate.
- **Safe Backup & Restore**: Automatically creates `.bak` backups before modifying files (without overwriting existing originals) and supports one-click restoration.

## Usage

1. **Close SteamVR completely** (ensure `vrmonitor` and `vrserver` are not running).
2. Run `FrameDriverRateModifier.exe`.
3. Verify that the paths for `driver_vrlink.dll` and `steamvr.vrsettings` are detected (or click **Browse...** to select them manually).
4. Choose your desired **Target Bitrate Ceiling** (1 Gbps is recommended).
5. Choose your **targetBandwidth** option (Auto is recommended to remove the manual 350 Mbps cap).
6. Click **Apply Patch & Save Settings**.
7. Restart SteamVR for the changes to take effect.

## Building from Source

- **Framework**: .NET Framework 4.8 + WinForms
- **IDE**: Visual Studio 2022

## Disclaimer
- This tool modifies binary files belonging to SteamVR. Use at your own risk.
- Future SteamVR updates may overwrite `driver_vrlink.dll` or change its internal byte pattern, requiring you to re-apply the patch.
