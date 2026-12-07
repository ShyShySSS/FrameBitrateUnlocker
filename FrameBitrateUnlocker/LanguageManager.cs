using System;
using System.Collections.Generic;
using System.Globalization;

namespace FrameBitrateUnlocker
{
    public enum AppLanguage
    {
        English,
        Japanese,
        TraditionalChinese
    }

    public static class LanguageManager
    {
        public static AppLanguage CurrentLanguage { get; set; } = AppLanguage.English;

        private static readonly Dictionary<AppLanguage, Dictionary<string, string>> Translations =
            new Dictionary<AppLanguage, Dictionary<string, string>>
            {
                {
                    AppLanguage.English,
                    new Dictionary<string, string>
                    {
                        { "FormTitle", "Frame Bitrate Unlocker" },
                        { "LblLanguage", "Language:" },
                        { "LblDllPath", "Driver DLL Path:" },
                        { "BtnBrowse", "Browse..." },
                        { "BtnAutoDetect", "Auto Detect" },
                        { "GrpDllOptions", "Target Bitrate Ceiling (Patches both Dongle & Steam Link Overall Limits)" },
                        { "Rb500M", "500 Mbps (Stable)" },
                        { "Rb1G", "1 Gbps (1000 Mbps, Recommended)" },
                        { "Rb2G", "2 Gbps (Experimental)" },
                        { "LblSettingsPath", "SteamVR Setting Path:" },
                        { "GrpSettingsOptions", "Target Bandwidth in SteamVR's vrsettings" },
                        { "ChkPatchSettings", "Update SteamVR's vrsettings when applying patch" },
                        { "RbBandwidthAuto", "Set to Auto (Remove key, Recommended)" },
                        { "RbBandwidth1000", "Set to 1000" },
                        { "RbBandwidthMatchDll", "Match DLL Rate" },
                        { "ChkAutoBackup", "Create original backup (.bak) before patching (skips if backup already exists)" },
                        { "BtnPatch", "Apply Patch & Save Settings" },
                        { "BtnRestore", "Restore Original Backups (.bak)" },

                        { "DialogDllTitle", "Select driver_vrlink.dll" },
                        { "DialogDllFilter", "SteamVR Driver (driver_vrlink.dll)|driver_vrlink.dll|DLL Files (*.dll)|*.dll" },
                        { "DialogSettingsTitle", "Select steamvr.vrsettings" },
                        { "DialogSettingsFilter", "SteamVR Settings (steamvr.vrsettings)|steamvr.vrsettings|All Files (*.*)|*.*" },

                        { "LogAutoDetectedDll", "Auto-detected DLL: {0}" },
                        { "LogAutoDetectDllFail", "Could not auto-detect driver_vrlink.dll. Please browse manually." },
                        { "LogAutoDetectedSettings", "Auto-detected settings: {0}" },
                        { "LogAutoDetectSettingsFail", "Could not auto-detect steamvr.vrsettings. Please browse manually." },
                        { "LogSkippedSettings", "Skipped settings update: steamvr.vrsettings not found." },
                        { "LogWriteFailed", "Write failed: {0}" },
                        { "LogError", "Error: {0}" },
                        { "LogRestoreFailed", "Restore failed: {0}" },
                        { "LogRestoreError", "Restore error: {0}" },

                        { "MsgInvalidDll", "Please select a valid driver_vrlink.dll file." },
                        { "MsgPatchSuccess", "Patch applied successfully!\nPlease restart SteamVR for changes to take effect." },
                        { "MsgFileInUseWrite", "Unable to write file. Please make sure SteamVR is completely closed and try again.\n\nDetails: {0}" },
                        { "MsgPatchError", "An error occurred while patching:\n\n{0}" },
                        { "MsgRestoreSuccess", "Original files have been restored from .bak backups." },
                        { "MsgNoBackups", "No .bak backup files were found." },
                        { "MsgFileInUseRestore", "Unable to overwrite files. Please close SteamVR first and try again.\n\nDetails: {0}" },
                        { "MsgRestoreError", "An error occurred while restoring:\n\n{0}" },

                        { "TitleError", "Error" },
                        { "TitleSuccess", "Success" },
                        { "TitleFileInUse", "File In Use" },
                        { "TitleRestoreComplete", "Restore Complete" },
                        { "TitleInfo", "Info" },

                        { "DllStatusNotFound", "DLL Status: File not found." },
                        { "DllStatusPatternNotFound", "DLL Status: Pattern not found (incompatible SteamVR version)." },
                        { "DllStatusValues", "DLL Values: Dongle = {0:0} Mbps | Overall = {1:0} Mbps (Offset: 0x{2:X8})" },
                        { "DllStatusReadFailed", "DLL Status: Read failed ({0})" },

                        { "SettingsStatusNotFound", "Settings Status: File not found." },
                        { "SettingsStatusNoSection", "Settings Status: driver_vrlink section not found (defaults to Auto)." },
                        { "SettingsStatusManual", "Settings Value: targetBandwidth = {0} Mbps (Manual cap active)" },
                        { "SettingsStatusAuto", "Settings Value: targetBandwidth = Auto (Uncapped)" },
                        { "SettingsStatusReadFailed", "Settings Status: Read failed ({0})" },

                        { "ErrPatternNotFound", "Target byte pattern not found in driver_vrlink.dll." },
                        { "LogDllBackupCreated", "Created DLL backup: {0}" },
                        { "LogDllBackupExists", "DLL backup (.bak) already exists. Skipped overwrite." },
                        { "LogDllPatched", "Patched DLL at 0x{0:X8} to {1:0} Mbps ({2})." },

                        { "LogSettingsBackupCreated", "Created settings backup: {0}" },
                        { "LogSettingsBackupExists", "Settings backup (.bak) already exists. Skipped overwrite." },
                        { "LogSettingsNoSectionAuto", "No driver_vrlink section found; already in Auto mode." },
                        { "ErrInvalidSettingsFormat", "Invalid steamvr.vrsettings format: missing closing brace." },
                        { "LogSettingsSectionAdded", "Added driver_vrlink section with targetBandwidth = {0}." },
                        { "LogSettingsRemovedAuto", "Removed targetBandwidth from steamvr.vrsettings (restored to Auto)." },
                        { "LogSettingsUpdated", "Updated targetBandwidth in steamvr.vrsettings to {0}." },

                        { "LogDllRestored", "Restored original driver_vrlink.dll from backup." },
                        { "LogSettingsRestored", "Restored original steamvr.vrsettings from backup." }
                    }
                },
                {
                    AppLanguage.Japanese,
                    new Dictionary<string, string>
                    {
                        { "FormTitle", "Frame Bitrate Unlocker" },
                        { "LblLanguage", "言語:" },
                        { "LblDllPath", "ドライバー DLL パス:" },
                        { "BtnBrowse", "参照..." },
                        { "BtnAutoDetect", "自動検出" },
                        { "GrpDllOptions", "ビットレート上限 (ドングルと Steam Link 全体の上限を同時に変更)" },
                        { "Rb500M", "500 Mbps (安定)" },
                        { "Rb1G", "1 Gbps (1000 Mbps・推奨)" },
                        { "Rb2G", "2 Gbps (実験的)" },
                        { "LblSettingsPath", "SteamVR 設定ファイルパス:" },
                        { "GrpSettingsOptions", "SteamVR の Target Bandwidth 設定" },
                        { "ChkPatchSettings", "パッチ適用時に SteamVR の vrsettings も更新する" },
                        { "RbBandwidthAuto", "自動 (キーを削除・推奨)" },
                        { "RbBandwidth1000", "1000 に設定" },
                        { "RbBandwidthMatchDll", "DLL と同じ値" },
                        { "ChkAutoBackup", "パッチ前に元のバックアップ (.bak) を作成 (既存の場合は上書きしない)" },
                        { "BtnPatch", "パッチ適用＆設定を保存" },
                        { "BtnRestore", "バックアップ (.bak) から復元" },

                        { "DialogDllTitle", "driver_vrlink.dll を選択" },
                        { "DialogDllFilter", "SteamVR ドライバー (driver_vrlink.dll)|driver_vrlink.dll|DLL ファイル (*.dll)|*.dll" },
                        { "DialogSettingsTitle", "steamvr.vrsettings を選択" },
                        { "DialogSettingsFilter", "SteamVR 設定 (steamvr.vrsettings)|steamvr.vrsettings|すべてのファイル (*.*)|*.*" },

                        { "LogAutoDetectedDll", "DLL を自動検出しました: {0}" },
                        { "LogAutoDetectDllFail", "driver_vrlink.dll を自動検出できませんでした。手動で選択してください。" },
                        { "LogAutoDetectedSettings", "設定ファイルを自動検出しました: {0}" },
                        { "LogAutoDetectSettingsFail", "steamvr.vrsettings を自動検出できませんでした。手動で選択してください。" },
                        { "LogSkippedSettings", "設定の更新をスキップしました: steamvr.vrsettings が見つかりません。" },
                        { "LogWriteFailed", "書き込みに失敗しました: {0}" },
                        { "LogError", "エラー: {0}" },
                        { "LogRestoreFailed", "復元に失敗しました: {0}" },
                        { "LogRestoreError", "復元エラー: {0}" },

                        { "MsgInvalidDll", "有効な driver_vrlink.dll ファイルを選択してください。" },
                        { "MsgPatchSuccess", "パッチの適用が完了しました！\n変更を反映するため SteamVR を再起動してください。" },
                        { "MsgFileInUseWrite", "ファイルを書き込めません。SteamVR を完全に終了してから再試行してください。\n\n詳細: {0}" },
                        { "MsgPatchError", "パッチ適用中にエラーが発生しました:\n\n{0}" },
                        { "MsgRestoreSuccess", ".bak バックアップから元のファイルを復元しました。" },
                        { "MsgNoBackups", ".bak バックアップファイルが見つかりませんでした。" },
                        { "MsgFileInUseRestore", "ファイルを上書きできません。SteamVR を終了してから再試行してください。\n\n詳細: {0}" },
                        { "MsgRestoreError", "復元中にエラーが発生しました:\n\n{0}" },

                        { "TitleError", "エラー" },
                        { "TitleSuccess", "完了" },
                        { "TitleFileInUse", "ファイルが使用中" },
                        { "TitleRestoreComplete", "復元完了" },
                        { "TitleInfo", "情報" },

                        { "DllStatusNotFound", "DLL 状態: ファイルが見つかりません。" },
                        { "DllStatusPatternNotFound", "DLL 状態: パターンが見つかりません (非対応の SteamVR バージョン)。" },
                        { "DllStatusValues", "DLL 現在値: Dongle = {0:0} Mbps | 全体 = {1:0} Mbps (Offset: 0x{2:X8})" },
                        { "DllStatusReadFailed", "DLL 状態: 読み込み失敗 ({0})" },

                        { "SettingsStatusNotFound", "設定状態: ファイルが見つかりません。" },
                        { "SettingsStatusNoSection", "設定状態: driver_vrlink セクションなし (デフォルト自動)。" },
                        { "SettingsStatusManual", "設定現在値: targetBandwidth = {0} Mbps (手動上限あり)" },
                        { "SettingsStatusAuto", "設定現在値: targetBandwidth = 自動 (上限なし)" },
                        { "SettingsStatusReadFailed", "設定状態: 読み込み失敗 ({0})" },

                        { "ErrPatternNotFound", "driver_vrlink.dll 内に該当するバイトパターンが見つかりません。" },
                        { "LogDllBackupCreated", "DLL のバックアップを作成しました: {0}" },
                        { "LogDllBackupExists", "DLL のバックアップ (.bak) は既に存在するため上書きをスキップしました。" },
                        { "LogDllPatched", "DLL (0x{0:X8}) を {1:0} Mbps ({2}) にパッチしました。" },

                        { "LogSettingsBackupCreated", "設定のバックアップを作成しました: {0}" },
                        { "LogSettingsBackupExists", "設定のバックアップ (.bak) は既に存在するため上書きをスキップしました。" },
                        { "LogSettingsNoSectionAuto", "driver_vrlink セクションが存在しないため既に自動モードです。" },
                        { "ErrInvalidSettingsFormat", "steamvr.vrsettings の形式が無効です: 閉じ括弧が見つかりません。" },
                        { "LogSettingsSectionAdded", "driver_vrlink セクションを追加し targetBandwidth を {0} に設定しました。" },
                        { "LogSettingsRemovedAuto", "steamvr.vrsettings から targetBandwidth を削除しました (自動モードに復元)。" },
                        { "LogSettingsUpdated", "steamvr.vrsettings の targetBandwidth を {0} に更新しました。" },

                        { "LogDllRestored", "バックアップから元の driver_vrlink.dll を復元しました。" },
                        { "LogSettingsRestored", "バックアップから元の steamvr.vrsettings を復元しました。" }
                    }
                },
                {
                    AppLanguage.TraditionalChinese,
                    new Dictionary<string, string>
                    {
                        { "FormTitle", "Frame Bitrate Unlocker" },
                        { "LblLanguage", "語言:" },
                        { "LblDllPath", "DLL 驅動檔案路徑:" },
                        { "BtnBrowse", "瀏覽..." },
                        { "BtnAutoDetect", "自動偵測" },
                        { "GrpDllOptions", "目標頻寬上限 (同時修改接收器與 Steam Link 總傳輸上限)" },
                        { "Rb500M", "500 Mbps (穩定)" },
                        { "Rb1G", "1 Gbps (1000 Mbps，推薦)" },
                        { "Rb2G", "2 Gbps (實驗性)" },
                        { "LblSettingsPath", "SteamVR 設定檔路徑:" },
                        { "GrpSettingsOptions", "SteamVR 中的目標頻寬設定" },
                        { "ChkPatchSettings", "套用 Patch 時同步更新 SteamVR的 vrsettings" },
                        { "RbBandwidthAuto", "設為自動 (移除此項目，推薦)" },
                        { "RbBandwidth1000", "設為 1000" },
                        { "RbBandwidthMatchDll", "跟隨 DLL 頻寬" },
                        { "ChkAutoBackup", "修改前建立原始備份 (.bak，若已存在則不覆蓋)" },
                        { "BtnPatch", "執行 Patch 並儲存設定" },
                        { "BtnRestore", "還原原始備份 (.bak)" },

                        { "DialogDllTitle", "選擇 driver_vrlink.dll" },
                        { "DialogDllFilter", "SteamVR 驅動 (driver_vrlink.dll)|driver_vrlink.dll|DLL 檔案 (*.dll)|*.dll" },
                        { "DialogSettingsTitle", "選擇 steamvr.vrsettings" },
                        { "DialogSettingsFilter", "SteamVR 設定 (steamvr.vrsettings)|steamvr.vrsettings|所有檔案 (*.*)|*.*" },

                        { "LogAutoDetectedDll", "已自動偵測 DLL: {0}" },
                        { "LogAutoDetectDllFail", "無法自動偵測 driver_vrlink.dll，請手動瀏覽選擇。" },
                        { "LogAutoDetectedSettings", "已自動偵測設定檔: {0}" },
                        { "LogAutoDetectSettingsFail", "無法自動偵測 steamvr.vrsettings，請手動瀏覽選擇。" },
                        { "LogSkippedSettings", "略過設定檔更新: 找不到 steamvr.vrsettings。" },
                        { "LogWriteFailed", "寫入失敗: {0}" },
                        { "LogError", "錯誤: {0}" },
                        { "LogRestoreFailed", "還原失敗: {0}" },
                        { "LogRestoreError", "還原錯誤: {0}" },

                        { "MsgInvalidDll", "請先選擇有效的 driver_vrlink.dll 檔案。" },
                        { "MsgPatchSuccess", "Patch 已套用完成！\n請重新啟動 SteamVR 以讓變更生效。" },
                        { "MsgFileInUseWrite", "無法寫入檔案，請確認 SteamVR 已完全關閉後再試。\n\n詳細資訊: {0}" },
                        { "MsgPatchError", "執行 Patch 時發生錯誤:\n\n{0}" },
                        { "MsgRestoreSuccess", "已成功從 .bak 備份還原原始檔案。" },
                        { "MsgNoBackups", "找不到任何 .bak 備份檔案。" },
                        { "MsgFileInUseRestore", "無法覆蓋檔案，請先關閉 SteamVR 後再試。\n\n詳細資訊: {0}" },
                        { "MsgRestoreError", "還原時發生錯誤:\n\n{0}" },

                        { "TitleError", "錯誤" },
                        { "TitleSuccess", "完成" },
                        { "TitleFileInUse", "檔案使用中" },
                        { "TitleRestoreComplete", "還原完成" },
                        { "TitleInfo", "提示" },

                        { "DllStatusNotFound", "DLL 狀態: 找不到檔案。" },
                        { "DllStatusPatternNotFound", "DLL 狀態: 找不到特徵碼 (不相容的 SteamVR 版本)。" },
                        { "DllStatusValues", "DLL 目前數值: Dongle = {0:0} Mbps | 總上限 = {1:0} Mbps (Offset: 0x{2:X8})" },
                        { "DllStatusReadFailed", "DLL 狀態: 讀取失敗 ({0})" },

                        { "SettingsStatusNotFound", "設定檔狀態: 找不到檔案。" },
                        { "SettingsStatusNoSection", "設定檔狀態: 尚未建立 driver_vrlink 區塊 (預設為自動)。" },
                        { "SettingsStatusManual", "設定檔數值: targetBandwidth = {0} Mbps (手動上限生效中)" },
                        { "SettingsStatusAuto", "設定檔數值: targetBandwidth = 自動 (無手動上限)" },
                        { "SettingsStatusReadFailed", "設定檔狀態: 讀取失敗 ({0})" },

                        { "ErrPatternNotFound", "在 driver_vrlink.dll 中找不到目標位元組特徵碼。" },
                        { "LogDllBackupCreated", "已建立 DLL 備份: {0}" },
                        { "LogDllBackupExists", "DLL 備份 (.bak) 已存在，略過覆蓋。" },
                        { "LogDllPatched", "已於 0x{0:X8} 將 DLL 修改為 {1:0} Mbps ({2})。" },

                        { "LogSettingsBackupCreated", "已建立設定檔備份: {0}" },
                        { "LogSettingsBackupExists", "設定檔備份 (.bak) 已存在，略過覆蓋。" },
                        { "LogSettingsNoSectionAuto", "找不到 driver_vrlink 區塊，目前已是自動模式。" },
                        { "ErrInvalidSettingsFormat", "steamvr.vrsettings 格式無效: 找不到結尾大括號。" },
                        { "LogSettingsSectionAdded", "已新增 driver_vrlink 區塊並將 targetBandwidth 設為 {0}。" },
                        { "LogSettingsRemovedAuto", "已從 steamvr.vrsettings 移除 targetBandwidth (還原為自動模式)。" },
                        { "LogSettingsUpdated", "已將 steamvr.vrsettings 的 targetBandwidth 更新為 {0}。" },

                        { "LogDllRestored", "已從備份還原原始 driver_vrlink.dll。" },
                        { "LogSettingsRestored", "已從備份還原原始 steamvr.vrsettings。" }
                    }
                }
            };

        public static void DetectSystemLanguage()
        {
            string cultureName = CultureInfo.CurrentUICulture.Name.ToLowerInvariant();
            if (cultureName.StartsWith("ja"))
            {
                CurrentLanguage = AppLanguage.Japanese;
            }
            else if (cultureName.StartsWith("zh"))
            {
                CurrentLanguage = AppLanguage.TraditionalChinese;
            }
            else
            {
                CurrentLanguage = AppLanguage.English;
            }
        }

        public static string Get(string key, params object[] args)
        {
            string template = key;

            if (Translations.TryGetValue(CurrentLanguage, out Dictionary<string, string> dict) &&
                dict.TryGetValue(key, out string value))
            {
                template = value;
            }
            else if (Translations[AppLanguage.English].TryGetValue(key, out string fallback))
            {
                template = fallback;
            }

            if (args != null && args.Length > 0)
            {
                return string.Format(template, args);
            }

            return template;
        }
    }
}