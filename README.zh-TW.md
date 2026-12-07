\# Frame Bitrate Unlocker



\[English](README.md) | \[日本語](README.ja.md) | \*\*繁體中文\*\*



解除 SteamVR 內建 Steam Link 的位元率（Bitrate）上限



<img width="375" alt="image" src="https://github.com/user-attachments/assets/6136e383-ac04-47d6-ae1c-4e915ff01b9f" />



\## 功能特色



\- \*\*自動偵測路徑\*\*：自動尋找 `driver\_vrlink.dll`（支援自訂的 Steam 收藏庫資料夾）與 `steamvr.vrsettings`。

\- \*\*位元率上限修補\*\*：將 Steam Link 驅動程式的整體位元率上限調整為 \*\*500 Mbps\*\*、\*\*1 Gbps\*\* 或 \*\*2 Gbps\*\*。

\- \*\*設定檔同步更新\*\*：同步更新 `steamvr.vrsettings` 中的 `targetBandwidth`，支援設為 \*\*Auto\*\*（移除手動上限）、\*\*1000\*\*，或與所選的 DLL 位元率同步。

\- \*\*安全備份與還原\*\*：修改檔案前自動建立 `.bak` 備份檔（不會覆蓋既有的原始備份），並支援一鍵還原。



\## 效果比較



\*\*測試環境：\*\*

\- \*\*硬體規格\*\*：AMD Ryzen 7 9800X3D + NVIDIA GeForce RTX 5080

\- \*\*SteamVR 版本\*\*：2.19.6

\- \*\*SteamVR 解析度設定\*\*：3036 × 3036（150% ）@ 120Hz



<img width="897" height="439" alt="Comp" src="https://github.com/user-attachments/assets/72b794a7-ad49-4b9b-b4e0-32a5e5662e0f" />



| 修改前（預設 350Mbps） | 修改後（調整為 1Gbps） |

| :---: | :---: |

| <img width="3072" height="4080" alt="250\_1" src="https://github.com/user-attachments/assets/3cb8e8c4-b05b-42f4-b409-f289bd25cbc2" /> | <img width="3072" height="4080" alt="1G\_1" src="https://github.com/user-attachments/assets/119c8b17-3b96-4392-b4ed-62dd6c8d9ea0" /> |

| <img width="3072" height="4080" alt="250\_2" src="https://github.com/user-attachments/assets/c262526a-4db6-46ba-a09b-3729ae2c59e2" /> | <img width="3072" height="4080" alt="1G\_2" src="https://github.com/user-attachments/assets/cf9aee34-04cd-43b6-b72a-b1611c3e5cc0" /> |



\## 使用方式



1\. \*\*完全關閉 SteamVR\*\*（請確認 `vrmonitor` 與 `vrserver` 均未在背景執行）。

2\. 執行 `FrameDriverRateModifier.exe`。

3\. 確認工具已正確偵測到 `driver\_vrlink.dll` 與 `steamvr.vrsettings` 的路徑（或點擊 \*\*瀏覽...\*\* 手動選取）。

4\. 選擇想要的 \*\*Target Bitrate Ceiling\*\*（目標位元率上限，建議選擇 1 Gbps）。

5\. 選擇 \*\*targetBandwidth\*\* 選項（建議選擇 Auto 以移除原本 350 Mbps 的手動上限）。

6\. 點擊 \*\*Apply Patch \& Save Settings\*\*。

7\. 重新啟動 SteamVR 即可套用變更。



\## 從原始碼建置



\- \*\*開發框架\*\*：.NET Framework 4.8 + WinForms

\- \*\*開發環境\*\*：Visual Studio 2022



\## 免責聲明



\- 本工具會直接修改 SteamVR 的二進位檔案

\- 未來 SteamVR 更新可能會覆蓋 `driver\_vrlink.dll` 或變更其內部特徵碼，屆時需重新套用



\## 參考



\- 參考來源：\[Steam Frame Dongle Bandwidth Limit Increase](https://www.reddit.com/r/SteamFrame/comments/1yaqcta/steam\_frame\_dongle\_bandwidth\_limit\_increase/)

