\# Frame Bitrate Unlocker



\[English](README.md) | \*\*日本語\*\* | \[繁體中文](README.zh-TW.md)



SteamVR の Steam Link におけるビットレート上限を解除するための Windows ユーティリティです



<img width="375" alt="image" src="https://github.com/user-attachments/assets/6136e383-ac04-47d6-ae1c-4e915ff01b9f" />



\## 主な機能



\- \*\*自動検出\*\*: `driver\_vrlink.dll`（カスタムの Steam ライブラリフォルダを含む）および `steamvr.vrsettings` のパスを自動的に検出します。

\- \*\*ビットレート上限パッチ\*\*: Steam Link ドライバー全体のビットレート上限を \*\*500 Mbps\*\*、\*\*1 Gbps\*\*、または \*\*2 Gbps\*\* に変更します。

\- \*\*設定の同期\*\*: `steamvr.vrsettings` 内の `targetBandwidth` を更新します。\*\*Auto\*\*（手動上限の解除）、\*\*1000\*\*、または選択した DLL ビットレートに合わせる設定に対応しています。

\- \*\*安全なバックアップと復元\*\*: ファイル変更前に自動で `.bak` バックアップを作成し（既存のオリジナルバックアップは上書きしません）、ワンクリックでの復元に対応しています。



\## 比較



\*\*テスト環境:\*\*

\- \*\*ハードウェア\*\*: AMD Ryzen 7 9800X3D + NVIDIA GeForce RTX 5080

\- \*\*SteamVR バージョン\*\*: 2.19.6

\- \*\*SteamVR 解像度設定\*\*: 3036 × 3036 (解像度 150%) @ 120Hz



<img width="897" height="439" alt="Comp" src="https://github.com/user-attachments/assets/72b794a7-ad49-4b9b-b4e0-32a5e5662e0f" />



| 変更前 (デフォルト 250Mbps) | 変更後 (パッチ適用 1Gbps) |

| :---: | :---: |

| <img width="3072" height="4080" alt="250\_1" src="https://github.com/user-attachments/assets/3cb8e8c4-b05b-42f4-b409-f289bd25cbc2" /> | <img width="3072" height="4080" alt="1G\_1" src="https://github.com/user-attachments/assets/119c8b17-3b96-4392-b4ed-62dd6c8d9ea0" /> |

| <img width="3072" height="4080" alt="250\_2" src="https://github.com/user-attachments/assets/c262526a-4db6-46ba-a09b-3729ae2c59e2" /> | <img width="3072" height="4080" alt="1G\_2" src="https://github.com/user-attachments/assets/cf9aee34-04cd-43b6-b72a-b1611c3e5cc0" /> |



\## 使い方



1\. \*\*SteamVR を完全に終了します\*\*（`vrmonitor` と `vrserver` が実行されていないことを確認してください）。

2\. `FrameDriverRateModifier.exe` を起動します。

3\. `driver\_vrlink.dll` と `steamvr.vrsettings` のパスが正しく検出されていることを確認します（検出されない場合は \*\*Browse...\*\* から手動で選択してください）。

4\. 希望する \*\*Target Bitrate Ceiling\*\*（目標ビットレート上限）を選択します（1 Gbps を推奨）。

5\. \*\*targetBandwidth\*\* オプションを選択します（手動の 350 Mbps 上限を解除するため、Auto を推奨）。

6\. \*\*Apply Patch \& Save Settings\*\* をクリックします。

7\. 変更を反映するため、SteamVR を再起動します。



\## ソースからのビルド



\- \*\*フレームワーク\*\*: .NET Framework 4.8 + WinForms

\- \*\*IDE\*\*: Visual Studio 2022



\## 免責事項



\- 本ツールは SteamVR のバイナリファイルを直接変更します

\- 今後の SteamVR のアップデートにより `driver\_vrlink.dll` が上書きされたり、内部のバイトパターンが変更されたりした場合、パッチの再適用が必要になることがあります。



\## クレジット



\- 参考: \[Steam Frame Dongle Bandwidth Limit Increase](https://www.reddit.com/r/SteamFrame/comments/1yaqcta/steam\_frame\_dongle\_bandwidth\_limit\_increase/)

