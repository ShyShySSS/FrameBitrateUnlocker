using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace FrameDriverRateModifier
{
    public partial class MainForm : Form
    {
        private readonly DriverPatcher _patcher = new DriverPatcher();

        public MainForm()
        {
            InitializeComponent();
            AutoDetectSteamPaths();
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
                ofd.Filter = "SteamVR Driver (driver_vrlink.dll)|driver_vrlink.dll|DLL Files (*.dll)|*.dll";
                ofd.Title = "Select driver_vrlink.dll";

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
                ofd.Filter = "SteamVR Settings (steamvr.vrsettings)|steamvr.vrsettings|All Files (*.*)|*.*";
                ofd.Title = "Select steamvr.vrsettings";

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
                Log($"Auto-detected DLL: {foundDll}");
            }
            else
            {
                Log("Could not auto-detect driver_vrlink.dll. Please browse manually.");
            }

            if (!string.IsNullOrEmpty(foundSettings))
            {
                txtSettingsPath.Text = foundSettings;
                Log($"Auto-detected settings: {foundSettings}");
            }
            else
            {
                Log("Could not auto-detect steamvr.vrsettings. Please browse manually.");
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
                MessageBox.Show("Please select a valid driver_vrlink.dll file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                        Log("Skipped settings update: steamvr.vrsettings not found.");
                    }
                }

                MessageBox.Show("Patch applied successfully!\nPlease restart SteamVR for changes to take effect.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException ioEx)
            {
                Log($"Write failed: {ioEx.Message}");
                MessageBox.Show("Unable to write file. Please make sure SteamVR is completely closed and try again.\n\nDetails: " + ioEx.Message, "File In Use", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Log($"Error: {ex.Message}");
                MessageBox.Show("An error occurred while patching:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                    MessageBox.Show("Original files have been restored from .bak backups.", "Restore Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No .bak backup files were found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (IOException ioEx)
            {
                Log($"Restore failed: {ioEx.Message}");
                MessageBox.Show("Unable to overwrite files. Please close SteamVR first and try again.\n\nDetails: " + ioEx.Message, "File In Use", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                Log($"Restore error: {ex.Message}");
                MessageBox.Show("An error occurred while restoring:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}