using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace FrameBitrateUnlocker
{
    public partial class MainForm : Form
    {
        private readonly DriverPatcher _patcher = new DriverPatcher();

        public MainForm()
        {
            InitializeComponent();
            InitializeLanguage();
            AutoDetectSteamPaths();
        }

        private void InitializeLanguage()
        {
            LanguageManager.DetectSystemLanguage();

            switch (LanguageManager.CurrentLanguage)
            {
                case AppLanguage.Japanese:
                    {
                        cmbLanguage.SelectedIndex = 1;
                        break;
                    }
                case AppLanguage.TraditionalChinese:
                    {
                        cmbLanguage.SelectedIndex = 2;
                        break;
                    }
                default:
                    {
                        cmbLanguage.SelectedIndex = 0;
                        break;
                    }
            }

            ApplyLanguage();
        }

        private void CmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbLanguage.SelectedIndex)
            {
                case 1:
                    {
                        LanguageManager.CurrentLanguage = AppLanguage.Japanese;
                        break;
                    }
                case 2:
                    {
                        LanguageManager.CurrentLanguage = AppLanguage.TraditionalChinese;
                        break;
                    }
                default:
                    {
                        LanguageManager.CurrentLanguage = AppLanguage.English;
                        break;
                    }
            }

            ApplyLanguage();
        }

        private void ApplyLanguage()
        {
            this.Text = LanguageManager.Get("FormTitle");
            lblLanguage.Text = LanguageManager.Get("LblLanguage");
            lblDllPath.Text = LanguageManager.Get("LblDllPath");
            btnBrowseDll.Text = LanguageManager.Get("BtnBrowse");
            btnAutoDetect.Text = LanguageManager.Get("BtnAutoDetect");
            grpDllOptions.Text = LanguageManager.Get("GrpDllOptions");
            rb500M.Text = LanguageManager.Get("Rb500M");
            rb1G.Text = LanguageManager.Get("Rb1G");
            rb2G.Text = LanguageManager.Get("Rb2G");
            lblSettingsPath.Text = LanguageManager.Get("LblSettingsPath");
            btnBrowseSettings.Text = LanguageManager.Get("BtnBrowse");
            grpSettingsOptions.Text = LanguageManager.Get("GrpSettingsOptions");
            chkPatchSettings.Text = LanguageManager.Get("ChkPatchSettings");
            rbBandwidthAuto.Text = LanguageManager.Get("RbBandwidthAuto");
            rbBandwidth1000.Text = LanguageManager.Get("RbBandwidth1000");
            rbBandwidthMatchDll.Text = LanguageManager.Get("RbBandwidthMatchDll");
            chkAutoBackup.Text = LanguageManager.Get("ChkAutoBackup");
            btnPatch.Text = LanguageManager.Get("BtnPatch");
            btnRestore.Text = LanguageManager.Get("BtnRestore");

            RefreshDllStatus();
            RefreshSettingsStatus();
        }

        private void TxtDllPath_TextChanged(object sender, EventArgs e)
        {
            RefreshDllStatus();
        }

        private void BtnAutoDetect_Click(object sender, EventArgs e)
        {
            AutoDetectSteamPaths();
        }

        private void TxtSettingsPath_TextChanged(object sender, EventArgs e)
        {
            RefreshSettingsStatus();
        }

        private void ChkPatchSettings_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSettingsRadioState();
        }

        private void UpdateSettingsRadioState()
        {
            bool enabled = chkPatchSettings.Checked;
            rbBandwidthAuto.Enabled = enabled;
            rbBandwidth1000.Enabled = enabled;
            rbBandwidthMatchDll.Enabled = enabled;
        }

        private void Log(string message)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        }

        private void BtnBrowseDll_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = LanguageManager.Get("DialogDllFilter");
                ofd.Title = LanguageManager.Get("DialogDllTitle");

                if (File.Exists(txtDllPath.Text))
                {
                    ofd.InitialDirectory = Path.GetDirectoryName(txtDllPath.Text);
                }

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtDllPath.Text = ofd.FileName;
                }
            }
        }

        private void BtnBrowseSettings_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = LanguageManager.Get("DialogSettingsFilter");
                ofd.Title = LanguageManager.Get("DialogSettingsTitle");

                if (File.Exists(txtSettingsPath.Text))
                {
                    ofd.InitialDirectory = Path.GetDirectoryName(txtSettingsPath.Text);
                }

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtSettingsPath.Text = ofd.FileName;
                }
            }
        }

        private void AutoDetectSteamPaths()
        {
            string steamRoot = _patcher.GetSteamRootPath();
            string foundDll = _patcher.FindSteamVRDriverDll(steamRoot);
            string foundSettings = _patcher.FindSteamVRSettings(steamRoot);

            if (!string.IsNullOrEmpty(foundDll))
            {
                txtDllPath.Text = foundDll;
                Log(LanguageManager.Get("LogAutoDetectedDll", foundDll));
            }
            else
            {
                Log(LanguageManager.Get("LogAutoDetectDllFail"));
            }

            if (!string.IsNullOrEmpty(foundSettings))
            {
                txtSettingsPath.Text = foundSettings;
                Log(LanguageManager.Get("LogAutoDetectedSettings", foundSettings));
            }
            else
            {
                Log(LanguageManager.Get("LogAutoDetectSettingsFail"));
            }
        }

        private void RefreshDllStatus()
        {
            DllInspectResult result = _patcher.InspectDll(txtDllPath.Text.Trim());
            lblDllStatus.Text = result.Message;
            lblDllStatus.ForeColor = result.Success ? Color.DarkGreen : Color.DarkRed;
        }

        private void RefreshSettingsStatus()
        {
            SettingsInspectResult result = _patcher.InspectSettings(txtSettingsPath.Text.Trim());
            lblSettingsStatus.Text = result.Message;

            if (!result.Success)
            {
                lblSettingsStatus.ForeColor = Color.DarkRed;
            }
            else if (result.IsManual)
            {
                lblSettingsStatus.ForeColor = Color.DarkOrange;
            }
            else
            {
                lblSettingsStatus.ForeColor = Color.DarkGreen;
            }
        }

        private void BtnPatch_Click(object sender, EventArgs e)
        {
            string dllPath = txtDllPath.Text.Trim();
            if (!File.Exists(dllPath))
            {
                MessageBox.Show(
                    LanguageManager.Get("MsgInvalidDll"),
                    LanguageManager.Get("TitleError"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            float targetMbps = 1000.0f;
            if (rb500M.Checked)
            {
                targetMbps = 500.0f;
            }
            else if (rb1G.Checked)
            {
                targetMbps = 1000.0f;
            }
            else if (rb2G.Checked)
            {
                targetMbps = 2000.0f;
            }

            try
            {
                _patcher.PatchDll(dllPath, targetMbps, chkAutoBackup.Checked, Log);
                RefreshDllStatus();

                if (chkPatchSettings.Checked)
                {
                    string settingsPath = txtSettingsPath.Text.Trim();
                    if (File.Exists(settingsPath))
                    {
                        int? targetBandwidth = null;
                        if (rbBandwidthAuto.Checked)
                        {
                            targetBandwidth = null;
                        }
                        else if (rbBandwidth1000.Checked)
                        {
                            targetBandwidth = 1000;
                        }
                        else if (rbBandwidthMatchDll.Checked)
                        {
                            targetBandwidth = (int)targetMbps;
                        }

                        _patcher.PatchSettings(settingsPath, targetBandwidth, chkAutoBackup.Checked, Log);
                        RefreshSettingsStatus();
                    }
                    else
                    {
                        Log(LanguageManager.Get("LogSkippedSettings"));
                    }
                }

                MessageBox.Show(
                    LanguageManager.Get("MsgPatchSuccess"),
                    LanguageManager.Get("TitleSuccess"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (IOException ioEx)
            {
                Log(LanguageManager.Get("LogWriteFailed", ioEx.Message));
                MessageBox.Show(
                    LanguageManager.Get("MsgFileInUseWrite", ioEx.Message),
                    LanguageManager.Get("TitleFileInUse"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Log(LanguageManager.Get("LogError", ex.Message));
                MessageBox.Show(
                    LanguageManager.Get("MsgPatchError", ex.Message),
                    LanguageManager.Get("TitleError"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void BtnRestore_Click(object sender, EventArgs e)
        {
            try
            {
                bool restored = _patcher.RestoreBackups(txtDllPath.Text.Trim(), txtSettingsPath.Text.Trim(), Log);
                RefreshDllStatus();
                RefreshSettingsStatus();

                if (restored)
                {
                    MessageBox.Show(
                        LanguageManager.Get("MsgRestoreSuccess"),
                        LanguageManager.Get("TitleRestoreComplete"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        LanguageManager.Get("MsgNoBackups"),
                        LanguageManager.Get("TitleInfo"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (IOException ioEx)
            {
                Log(LanguageManager.Get("LogRestoreFailed", ioEx.Message));
                MessageBox.Show(
                    LanguageManager.Get("MsgFileInUseRestore", ioEx.Message),
                    LanguageManager.Get("TitleFileInUse"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Log(LanguageManager.Get("LogRestoreError", ex.Message));
                MessageBox.Show(
                    LanguageManager.Get("MsgRestoreError", ex.Message),
                    LanguageManager.Get("TitleError"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}