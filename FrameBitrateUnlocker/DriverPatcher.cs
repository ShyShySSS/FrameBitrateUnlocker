using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace FrameBitrateUnlocker
{
    public class DllInspectResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public float DongleLimitMbps { get; set; }
        public float OverallLimitMbps { get; set; }
        public int Offset { get; set; }
    }

    public class SettingsInspectResult
    {
        public bool Success { get; set; }
        public bool IsManual { get; set; }
        public string Message { get; set; }
    }

    public class DriverPatcher
    {
        // 12-byte prefix + 8-byte target floats (Dongle Limit, Overall Limit) + 12-byte suffix
        private static readonly byte[] PrefixPattern =
        {
            0xCD, 0xCC, 0xCC, 0xCC, 0xCC, 0xCC, 0xEC, 0x3F, 0x00, 0x00, 0x40, 0x41
        };

        private static readonly byte[] SuffixPattern =
        {
            0x00, 0x50, 0x43, 0x47, 0x00, 0x1B, 0x37, 0x4A, 0x89, 0x88, 0x88, 0xBD
        };

        private const int TotalBlockLength = 32;
        private const string TargetDllRelativePath = @"steamapps\common\SteamVR\drivers\vrlink\bin\win64\driver_vrlink.dll";
        private const string TargetSettingsRelativePath = @"config\steamvr.vrsettings";

        public string GetSteamRootPath()
        {
            string steamRoot = null;

            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Valve\Steam"))
            {
                if (key != null)
                {
                    steamRoot = key.GetValue("SteamPath") as string;
                }
            }

            if (string.IsNullOrEmpty(steamRoot))
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\WOW6432Node\Valve\Steam"))
                {
                    if (key != null)
                    {
                        steamRoot = key.GetValue("InstallPath") as string;
                    }
                }
            }

            if (!string.IsNullOrEmpty(steamRoot))
            {
                return steamRoot.Replace("/", "\\");
            }

            return null;
        }

        public string FindSteamVRDriverDll(string steamRoot)
        {
            List<string> steamLibraries = new List<string>();

            if (!string.IsNullOrEmpty(steamRoot))
            {
                steamLibraries.Add(steamRoot);

                string vdfPath = Path.Combine(steamRoot, @"steamapps\libraryfolders.vdf");
                if (File.Exists(vdfPath))
                {
                    string vdfContent = File.ReadAllText(vdfPath);
                    MatchCollection matches = Regex.Matches(vdfContent, "\"path\"\\s+\"([^\"]+)\"");
                    foreach (Match match in matches)
                    {
                        string libPath = match.Groups[1].Value.Replace("\\\\", "\\");
                        if (!steamLibraries.Contains(libPath))
                        {
                            steamLibraries.Add(libPath);
                        }
                    }
                }
            }

            string[] fallbackPaths =
            {
                @"C:\Program Files (x86)\Steam",
                @"C:\Program Files\Steam",
                @"D:\Steam",
                @"D:\SteamLibrary",
                @"E:\SteamLibrary"
            };

            foreach (string path in fallbackPaths)
            {
                if (!steamLibraries.Contains(path))
                {
                    steamLibraries.Add(path);
                }
            }

            foreach (string lib in steamLibraries)
            {
                string candidate = Path.Combine(lib, TargetDllRelativePath);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            return null;
        }

        public string FindSteamVRSettings(string steamRoot)
        {
            List<string> candidates = new List<string>();

            if (!string.IsNullOrEmpty(steamRoot))
            {
                candidates.Add(Path.Combine(steamRoot, TargetSettingsRelativePath));
            }

            candidates.Add(@"C:\Program Files (x86)\Steam\config\steamvr.vrsettings");
            candidates.Add(@"C:\Program Files\Steam\config\steamvr.vrsettings");
            candidates.Add(@"D:\Steam\config\steamvr.vrsettings");

            foreach (string path in candidates)
            {
                if (File.Exists(path))
                {
                    return path;
                }
            }

            return null;
        }

        public int FindPatternOffset(byte[] data)
        {
            int maxIndex = data.Length - TotalBlockLength;

            for (int i = 0; i <= maxIndex; i++)
            {
                bool prefixMatch = true;
                for (int j = 0; j < PrefixPattern.Length; j++)
                {
                    if (data[i + j] != PrefixPattern[j])
                    {
                        prefixMatch = false;
                        break;
                    }
                }

                if (!prefixMatch)
                {
                    continue;
                }

                bool suffixMatch = true;
                int suffixStart = i + PrefixPattern.Length + 8;
                for (int k = 0; k < SuffixPattern.Length; k++)
                {
                    if (data[suffixStart + k] != SuffixPattern[k])
                    {
                        suffixMatch = false;
                        break;
                    }
                }

                if (suffixMatch)
                {
                    return i;
                }
            }

            return -1;
        }

        public DllInspectResult InspectDll(string dllPath)
        {
            if (string.IsNullOrWhiteSpace(dllPath) || !File.Exists(dllPath))
            {
                return new DllInspectResult
                {
                    Success = false,
                    Message = LanguageManager.Get("DllStatusNotFound")
                };
            }

            try
            {
                byte[] data = File.ReadAllBytes(dllPath);
                int offset = FindPatternOffset(data);

                if (offset == -1)
                {
                    return new DllInspectResult
                    {
                        Success = false,
                        Message = LanguageManager.Get("DllStatusPatternNotFound")
                    };
                }

                float dongleLimit = BitConverter.ToSingle(data, offset + 12);
                float overallLimit = BitConverter.ToSingle(data, offset + 16);

                return new DllInspectResult
                {
                    Success = true,
                    DongleLimitMbps = dongleLimit,
                    OverallLimitMbps = overallLimit,
                    Offset = offset,
                    Message = LanguageManager.Get("DllStatusValues", dongleLimit, overallLimit, offset)
                };
            }
            catch (Exception ex)
            {
                return new DllInspectResult
                {
                    Success = false,
                    Message = LanguageManager.Get("DllStatusReadFailed", ex.Message)
                };
            }
        }

        public SettingsInspectResult InspectSettings(string settingsPath)
        {
            if (string.IsNullOrWhiteSpace(settingsPath) || !File.Exists(settingsPath))
            {
                return new SettingsInspectResult
                {
                    Success = false,
                    Message = LanguageManager.Get("SettingsStatusNotFound")
                };
            }

            try
            {
                string content = File.ReadAllText(settingsPath, Encoding.UTF8);
                Match sectionMatch = Regex.Match(content, "\"driver_vrlink\"\\s*:\\s*\\{([^}]*)\\}", RegexOptions.Singleline);

                if (!sectionMatch.Success)
                {
                    return new SettingsInspectResult
                    {
                        Success = true,
                        IsManual = false,
                        Message = LanguageManager.Get("SettingsStatusNoSection")
                    };
                }

                string blockBody = sectionMatch.Groups[1].Value;
                Match bwMatch = Regex.Match(blockBody, "\"targetBandwidth\"\\s*:\\s*([0-9.]+)");

                if (bwMatch.Success)
                {
                    return new SettingsInspectResult
                    {
                        Success = true,
                        IsManual = true,
                        Message = LanguageManager.Get("SettingsStatusManual", bwMatch.Groups[1].Value)
                    };
                }

                return new SettingsInspectResult
                {
                    Success = true,
                    IsManual = false,
                    Message = LanguageManager.Get("SettingsStatusAuto")
                };
            }
            catch (Exception ex)
            {
                return new SettingsInspectResult
                {
                    Success = false,
                    Message = LanguageManager.Get("SettingsStatusReadFailed", ex.Message)
                };
            }
        }

        public void PatchDll(string dllPath, float targetMbps, bool createBackup, Action<string> log)
        {
            byte[] data = File.ReadAllBytes(dllPath);
            int offset = FindPatternOffset(data);

            if (offset == -1)
            {
                throw new InvalidDataException(LanguageManager.Get("ErrPatternNotFound"));
            }

            if (createBackup)
            {
                string dllBackupPath = dllPath + ".bak";
                if (!File.Exists(dllBackupPath))
                {
                    File.Copy(dllPath, dllBackupPath, false);
                    log?.Invoke(LanguageManager.Get("LogDllBackupCreated", dllBackupPath));
                }
                else
                {
                    log?.Invoke(LanguageManager.Get("LogDllBackupExists"));
                }
            }

            byte[] newBytes = BitConverter.GetBytes(targetMbps);
            Array.Copy(newBytes, 0, data, offset + 12, 4);
            Array.Copy(newBytes, 0, data, offset + 16, 4);
            File.WriteAllBytes(dllPath, data);

            string hexString = BitConverter.ToString(newBytes).Replace("-", " ");
            log?.Invoke(LanguageManager.Get("LogDllPatched", offset, targetMbps, hexString));
        }

        public void PatchSettings(string settingsPath, int? targetBandwidth, bool createBackup, Action<string> log)
        {
            if (createBackup)
            {
                string backupPath = settingsPath + ".bak";
                if (!File.Exists(backupPath))
                {
                    File.Copy(settingsPath, backupPath, false);
                    log?.Invoke(LanguageManager.Get("LogSettingsBackupCreated", backupPath));
                }
                else
                {
                    log?.Invoke(LanguageManager.Get("LogSettingsBackupExists"));
                }
            }

            string content = File.ReadAllText(settingsPath, Encoding.UTF8);
            Regex sectionRegex = new Regex("(\"driver_vrlink\"\\s*:\\s*\\{)([^}]*)(\\})", RegexOptions.Singleline);
            Match sectionMatch = sectionRegex.Match(content);

            if (!sectionMatch.Success)
            {
                if (!targetBandwidth.HasValue)
                {
                    log?.Invoke(LanguageManager.Get("LogSettingsNoSectionAuto"));
                    return;
                }

                int lastBrace = content.LastIndexOf('}');
                if (lastBrace == -1)
                {
                    throw new InvalidDataException(LanguageManager.Get("ErrInvalidSettingsFormat"));
                }

                string beforeLastBrace = content.Substring(0, lastBrace).TrimEnd();
                string comma = beforeLastBrace.EndsWith("{") ? "" : ",";
                string newSection = $"{comma}\r\n   \"driver_vrlink\" : {{\r\n      \"targetBandwidth\" : {targetBandwidth.Value}\r\n   }}\r\n";
                content = beforeLastBrace + newSection + "}";
                File.WriteAllText(settingsPath, content, new UTF8Encoding(false));
                log?.Invoke(LanguageManager.Get("LogSettingsSectionAdded", targetBandwidth.Value));
                return;
            }

            string prefix = sectionMatch.Groups[1].Value;
            string body = sectionMatch.Groups[2].Value;
            string suffix = sectionMatch.Groups[3].Value;

            if (!targetBandwidth.HasValue)
            {
                string updatedBody = Regex.Replace(
                    body,
                    "[ \\t]*\"targetBandwidth\"\\s*:\\s*[0-9.]+\\s*,?\\s*\\r?\\n?",
                    string.Empty);

                updatedBody = Regex.Replace(updatedBody, ",(\\s*)$", "$1");

                string newContent = content.Substring(0, sectionMatch.Index)
                    + prefix + updatedBody + suffix
                    + content.Substring(sectionMatch.Index + sectionMatch.Length);

                File.WriteAllText(settingsPath, newContent, new UTF8Encoding(false));
                log?.Invoke(LanguageManager.Get("LogSettingsRemovedAuto"));
            }
            else
            {
                string updatedBody;
                if (Regex.IsMatch(body, "\"targetBandwidth\"\\s*:\\s*[0-9.]+"))
                {
                    updatedBody = Regex.Replace(
                        body,
                        "(\"targetBandwidth\"\\s*:\\s*)[0-9.]+",
                        "${1}" + targetBandwidth.Value);
                }
                else
                {
                    bool isEmpty = string.IsNullOrWhiteSpace(body);
                    string trailingComma = isEmpty ? "" : ",";
                    updatedBody = $"\r\n      \"targetBandwidth\" : {targetBandwidth.Value}{trailingComma}" + body;
                }

                string newContent = content.Substring(0, sectionMatch.Index)
                    + prefix + updatedBody + suffix
                    + content.Substring(sectionMatch.Index + sectionMatch.Length);

                File.WriteAllText(settingsPath, newContent, new UTF8Encoding(false));
                log?.Invoke(LanguageManager.Get("LogSettingsUpdated", targetBandwidth.Value));
            }
        }

        public bool RestoreBackups(string dllPath, string settingsPath, Action<string> log)
        {
            bool restoredAny = false;

            if (!string.IsNullOrWhiteSpace(dllPath))
            {
                string dllBackup = dllPath + ".bak";
                if (File.Exists(dllBackup))
                {
                    File.Copy(dllBackup, dllPath, true);
                    log?.Invoke(LanguageManager.Get("LogDllRestored"));
                    restoredAny = true;
                }
            }

            if (!string.IsNullOrWhiteSpace(settingsPath))
            {
                string settingsBackup = settingsPath + ".bak";
                if (File.Exists(settingsBackup))
                {
                    File.Copy(settingsBackup, settingsPath, true);
                    log?.Invoke(LanguageManager.Get("LogSettingsRestored"));
                    restoredAny = true;
                }
            }

            return restoredAny;
        }
    }
}