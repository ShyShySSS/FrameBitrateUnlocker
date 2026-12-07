# Frame Bitrate Unlocker

**English** | [日本語](README.ja.md) | [繁體中文](README.zh-TW.md)

A simple Windows utility for unlocking the bitrate ceiling of SteamVR's Steam Link.

<img width="375" alt="image" src="https://github.com/user-attachments/assets/6136e383-ac04-47d6-ae1c-4e915ff01b9f" />

## Features

- **Auto-Detection**: Automatically locates `driver_vrlink.dll` (including custom Steam Library folders) and `steamvr.vrsettings`.
- **Bitrate Ceiling Patching**: Patches Steam Link driver overall bitrate limits to **500 Mbps**, **1 Gbps**, or **2 Gbps**.
- **Settings Synchronization**: Updates `targetBandwidth` in `steamvr.vrsettings`—supports setting it to **Auto** (removes manual cap), **1000**, or matching the selected DLL bitrate.
- **Safe Backup & Restore**: Automatically creates `.bak` backups before modifying files (without overwriting existing originals) and supports one-click restoration.

## Comparison

**Test Environment:**
- **Hardware**: AMD Ryzen 7 9800X3D + NVIDIA GeForce RTX 5080
- **SteamVR Version**: 2.19.6
- **SteamVR Resolution Settings**: 3036 × 3036 (150% Resolution) @ 120Hz

<img width="897" height="439" alt="Comp" src="https://github.com/user-attachments/assets/72b794a7-ad49-4b9b-b4e0-32a5e5662e0f" />

| Before (Default 250Mbps) | After (Patched 1Gbps) |
| :---: | :---: |
| <img width="3072" height="4080" alt="250_1" src="https://github.com/user-attachments/assets/3cb8e8c4-b05b-42f4-b409-f289bd25cbc2" /> | <img width="3072" height="4080" alt="1G_1" src="https://github.com/user-attachments/assets/119c8b17-3b96-4392-b4ed-62dd6c8d9ea0" /> |
| <img width="3072" height="4080" alt="250_2" src="https://github.com/user-attachments/assets/c262526a-4db6-46ba-a09b-3729ae2c59e2" /> | <img width="3072" height="4080" alt="1G_2" src="https://github.com/user-attachments/assets/cf9aee34-04cd-43b6-b72a-b1611c3e5cc0" /> |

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
- Future SteamVR updates may overwrite `driver_vrlink.dll` or change its internal byte pattern, requiring to re-apply the patch.

## Credits

- Reference: [Steam Frame Dongle Bandwidth Limit Increase](https://www.reddit.com/r/SteamFrame/comments/1yaqcta/steam_frame_dongle_bandwidth_limit_increase/)