namespace FrameBitrateUnlocker
{
    partial class MainForm
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.lblDllPath = new System.Windows.Forms.Label();
            this.txtDllPath = new System.Windows.Forms.TextBox();
            this.btnBrowseDll = new System.Windows.Forms.Button();
            this.btnAutoDetect = new System.Windows.Forms.Button();
            this.lblDllStatus = new System.Windows.Forms.Label();
            this.grpDllOptions = new System.Windows.Forms.GroupBox();
            this.rb500M = new System.Windows.Forms.RadioButton();
            this.rb1G = new System.Windows.Forms.RadioButton();
            this.rb2G = new System.Windows.Forms.RadioButton();
            this.lblSettingsPath = new System.Windows.Forms.Label();
            this.txtSettingsPath = new System.Windows.Forms.TextBox();
            this.btnBrowseSettings = new System.Windows.Forms.Button();
            this.lblSettingsStatus = new System.Windows.Forms.Label();
            this.grpSettingsOptions = new System.Windows.Forms.GroupBox();
            this.chkPatchSettings = new System.Windows.Forms.CheckBox();
            this.rbBandwidthAuto = new System.Windows.Forms.RadioButton();
            this.rbBandwidth1000 = new System.Windows.Forms.RadioButton();
            this.rbBandwidthMatchDll = new System.Windows.Forms.RadioButton();
            this.chkAutoBackup = new System.Windows.Forms.CheckBox();
            this.btnPatch = new System.Windows.Forms.Button();
            this.btnRestore = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.cmbLanguage = new System.Windows.Forms.ComboBox();
            this.grpDllOptions.SuspendLayout();
            this.grpSettingsOptions.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblLanguage
            // 
            this.lblLanguage.AutoSize = true;
            this.lblLanguage.Location = new System.Drawing.Point(418, 10);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.Size = new System.Drawing.Size(66, 17);
            this.lblLanguage.TabIndex = 15;
            this.lblLanguage.Text = "Language:";
            // 
            // cmbLanguage
            // 
            this.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLanguage.FormattingEnabled = true;
            this.cmbLanguage.Items.AddRange(new object[] {
            "English",
            "日本語",
            "繁體中文"});
            this.cmbLanguage.Location = new System.Drawing.Point(490, 7);
            this.cmbLanguage.Name = "cmbLanguage";
            this.cmbLanguage.Size = new System.Drawing.Size(118, 25);
            this.cmbLanguage.TabIndex = 16;
            this.cmbLanguage.SelectedIndexChanged += new System.EventHandler(this.CmbLanguage_SelectedIndexChanged);
            // 
            // lblDllPath
            // 
            this.lblDllPath.AutoSize = true;
            this.lblDllPath.Location = new System.Drawing.Point(16, 14);
            this.lblDllPath.Name = "lblDllPath";
            this.lblDllPath.Size = new System.Drawing.Size(145, 25);
            this.lblDllPath.TabIndex = 0;
            this.lblDllPath.Text = "Driver DLL Path:";
            // 
            // txtDllPath
            // 
            this.txtDllPath.Location = new System.Drawing.Point(16, 36);
            this.txtDllPath.Name = "txtDllPath";
            this.txtDllPath.Size = new System.Drawing.Size(418, 33);
            this.txtDllPath.TabIndex = 1;
            this.txtDllPath.TextChanged += new System.EventHandler(this.TxtDllPath_TextChanged);
            // 
            // btnBrowseDll
            // 
            this.btnBrowseDll.Location = new System.Drawing.Point(440, 35);
            this.btnBrowseDll.Name = "btnBrowseDll";
            this.btnBrowseDll.Size = new System.Drawing.Size(76, 27);
            this.btnBrowseDll.TabIndex = 2;
            this.btnBrowseDll.Text = "Browse...";
            this.btnBrowseDll.UseVisualStyleBackColor = true;
            this.btnBrowseDll.Click += new System.EventHandler(this.BtnBrowseDll_Click);
            // 
            // btnAutoDetect
            // 
            this.btnAutoDetect.Location = new System.Drawing.Point(522, 35);
            this.btnAutoDetect.Name = "btnAutoDetect";
            this.btnAutoDetect.Size = new System.Drawing.Size(86, 27);
            this.btnAutoDetect.TabIndex = 3;
            this.btnAutoDetect.Text = "Auto Detect";
            this.btnAutoDetect.UseVisualStyleBackColor = true;
            this.btnAutoDetect.Click += new System.EventHandler(this.BtnAutoDetect_Click);
            // 
            // lblDllStatus
            // 
            this.lblDllStatus.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblDllStatus.Location = new System.Drawing.Point(16, 68);
            this.lblDllStatus.Name = "lblDllStatus";
            this.lblDllStatus.Size = new System.Drawing.Size(592, 22);
            this.lblDllStatus.TabIndex = 4;
            this.lblDllStatus.Text = "DLL Status: Not loaded.";
            // 
            // grpDllOptions
            // 
            this.grpDllOptions.Controls.Add(this.rb500M);
            this.grpDllOptions.Controls.Add(this.rb1G);
            this.grpDllOptions.Controls.Add(this.rb2G);
            this.grpDllOptions.Location = new System.Drawing.Point(16, 95);
            this.grpDllOptions.Name = "grpDllOptions";
            this.grpDllOptions.Size = new System.Drawing.Size(592, 65);
            this.grpDllOptions.TabIndex = 5;
            this.grpDllOptions.TabStop = false;
            this.grpDllOptions.Text = "Target Bitrate Ceiling (Patches both Dongle & Steam Link Overall Limits)";
            // 
            // rb500M
            // 
            this.rb500M.AutoSize = true;
            this.rb500M.Location = new System.Drawing.Point(20, 28);
            this.rb500M.Name = "rb500M";
            this.rb500M.Size = new System.Drawing.Size(187, 29);
            this.rb500M.TabIndex = 0;
            this.rb500M.Text = "500 Mbps (Stable)";
            this.rb500M.UseVisualStyleBackColor = true;
            // 
            // rb1G
            // 
            this.rb1G.AutoSize = true;
            this.rb1G.Checked = true;
            this.rb1G.Location = new System.Drawing.Point(165, 28);
            this.rb1G.Name = "rb1G";
            this.rb1G.Size = new System.Drawing.Size(338, 29);
            this.rb1G.TabIndex = 1;
            this.rb1G.TabStop = true;
            this.rb1G.Text = "1 Gbps (1000 Mbps, Recommended)";
            this.rb1G.UseVisualStyleBackColor = true;
            // 
            // rb2G
            // 
            this.rb2G.AutoSize = true;
            this.rb2G.Location = new System.Drawing.Point(415, 28);
            this.rb2G.Name = "rb2G";
            this.rb2G.Size = new System.Drawing.Size(222, 29);
            this.rb2G.TabIndex = 2;
            this.rb2G.Text = "2 Gbps (Experimental)";
            this.rb2G.UseVisualStyleBackColor = true;
            // 
            // lblSettingsPath
            // 
            this.lblSettingsPath.AutoSize = true;
            this.lblSettingsPath.Location = new System.Drawing.Point(16, 174);
            this.lblSettingsPath.Name = "lblSettingsPath";
            this.lblSettingsPath.Size = new System.Drawing.Size(196, 25);
            this.lblSettingsPath.TabIndex = 6;
            this.lblSettingsPath.Text = "SteamVR Setting Path:";
            // 
            // txtSettingsPath
            // 
            this.txtSettingsPath.Location = new System.Drawing.Point(16, 196);
            this.txtSettingsPath.Name = "txtSettingsPath";
            this.txtSettingsPath.Size = new System.Drawing.Size(500, 33);
            this.txtSettingsPath.TabIndex = 7;
            this.txtSettingsPath.TextChanged += new System.EventHandler(this.TxtSettingsPath_TextChanged);
            // 
            // btnBrowseSettings
            // 
            this.btnBrowseSettings.Location = new System.Drawing.Point(522, 195);
            this.btnBrowseSettings.Name = "btnBrowseSettings";
            this.btnBrowseSettings.Size = new System.Drawing.Size(86, 27);
            this.btnBrowseSettings.TabIndex = 8;
            this.btnBrowseSettings.Text = "Browse...";
            this.btnBrowseSettings.UseVisualStyleBackColor = true;
            this.btnBrowseSettings.Click += new System.EventHandler(this.BtnBrowseSettings_Click);
            // 
            // lblSettingsStatus
            // 
            this.lblSettingsStatus.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblSettingsStatus.Location = new System.Drawing.Point(16, 228);
            this.lblSettingsStatus.Name = "lblSettingsStatus";
            this.lblSettingsStatus.Size = new System.Drawing.Size(592, 22);
            this.lblSettingsStatus.TabIndex = 9;
            this.lblSettingsStatus.Text = "Settings Status: Not loaded.";
            // 
            // grpSettingsOptions
            // 
            this.grpSettingsOptions.Controls.Add(this.chkPatchSettings);
            this.grpSettingsOptions.Controls.Add(this.rbBandwidthAuto);
            this.grpSettingsOptions.Controls.Add(this.rbBandwidth1000);
            this.grpSettingsOptions.Controls.Add(this.rbBandwidthMatchDll);
            this.grpSettingsOptions.Location = new System.Drawing.Point(16, 255);
            this.grpSettingsOptions.Name = "grpSettingsOptions";
            this.grpSettingsOptions.Size = new System.Drawing.Size(592, 90);
            this.grpSettingsOptions.TabIndex = 10;
            this.grpSettingsOptions.TabStop = false;
            this.grpSettingsOptions.Text = "TargetBandwidth in vr setting";
            // 
            // chkPatchSettings
            // 
            this.chkPatchSettings.AutoSize = true;
            this.chkPatchSettings.Checked = true;
            this.chkPatchSettings.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkPatchSettings.Location = new System.Drawing.Point(16, 24);
            this.chkPatchSettings.Name = "chkPatchSettings";
            this.chkPatchSettings.Size = new System.Drawing.Size(436, 29);
            this.chkPatchSettings.TabIndex = 0;
            this.chkPatchSettings.Text = "Update steamvr.vrsettings when applying patch";
            this.chkPatchSettings.UseVisualStyleBackColor = true;
            this.chkPatchSettings.CheckedChanged += new System.EventHandler(this.ChkPatchSettings_CheckedChanged);
            // 
            // rbBandwidthAuto
            // 
            this.rbBandwidthAuto.AutoSize = true;
            this.rbBandwidthAuto.Checked = true;
            this.rbBandwidthAuto.Location = new System.Drawing.Point(20, 54);
            this.rbBandwidthAuto.Name = "rbBandwidthAuto";
            this.rbBandwidthAuto.Size = new System.Drawing.Size(380, 29);
            this.rbBandwidthAuto.TabIndex = 1;
            this.rbBandwidthAuto.TabStop = true;
            this.rbBandwidthAuto.Text = "Set to Auto (Remove key, Recommended)";
            this.rbBandwidthAuto.UseVisualStyleBackColor = true;
            // 
            // rbBandwidth1000
            // 
            this.rbBandwidth1000.AutoSize = true;
            this.rbBandwidth1000.Location = new System.Drawing.Point(305, 54);
            this.rbBandwidth1000.Name = "rbBandwidth1000";
            this.rbBandwidth1000.Size = new System.Drawing.Size(130, 29);
            this.rbBandwidth1000.TabIndex = 2;
            this.rbBandwidth1000.Text = "Set to 1000";
            this.rbBandwidth1000.UseVisualStyleBackColor = true;
            // 
            // rbBandwidthMatchDll
            // 
            this.rbBandwidthMatchDll.AutoSize = true;
            this.rbBandwidthMatchDll.Location = new System.Drawing.Point(415, 54);
            this.rbBandwidthMatchDll.Name = "rbBandwidthMatchDll";
            this.rbBandwidthMatchDll.Size = new System.Drawing.Size(168, 29);
            this.rbBandwidthMatchDll.TabIndex = 3;
            this.rbBandwidthMatchDll.Text = "Match DLL Rate";
            this.rbBandwidthMatchDll.UseVisualStyleBackColor = true;
            // 
            // chkAutoBackup
            // 
            this.chkAutoBackup.AutoSize = true;
            this.chkAutoBackup.Checked = true;
            this.chkAutoBackup.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoBackup.Location = new System.Drawing.Point(16, 358);
            this.chkAutoBackup.Name = "chkAutoBackup";
            this.chkAutoBackup.Size = new System.Drawing.Size(677, 29);
            this.chkAutoBackup.TabIndex = 11;
            this.chkAutoBackup.Text = "Create original backup (.bak) before patching (skips if backup already exists)";
            this.chkAutoBackup.UseVisualStyleBackColor = true;
            // 
            // btnPatch
            // 
            this.btnPatch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnPatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatch.ForeColor = System.Drawing.Color.White;
            this.btnPatch.Location = new System.Drawing.Point(16, 390);
            this.btnPatch.Name = "btnPatch";
            this.btnPatch.Size = new System.Drawing.Size(288, 38);
            this.btnPatch.TabIndex = 12;
            this.btnPatch.Text = "Apply Patch & Save Settings";
            this.btnPatch.UseVisualStyleBackColor = false;
            this.btnPatch.Click += new System.EventHandler(this.BtnPatch_Click);
            // 
            // btnRestore
            // 
            this.btnRestore.Location = new System.Drawing.Point(320, 390);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(288, 38);
            this.btnRestore.TabIndex = 13;
            this.btnRestore.Text = "Restore Original Backups (.bak)";
            this.btnRestore.UseVisualStyleBackColor = true;
            this.btnRestore.Click += new System.EventHandler(this.BtnRestore_Click);
            // 
            // txtLog
            // 
            this.txtLog.BackColor = System.Drawing.Color.White;
            this.txtLog.Location = new System.Drawing.Point(16, 440);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(592, 118);
            this.txtLog.TabIndex = 14;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(624, 571);
            this.Controls.Add(this.lblLanguage);
            this.Controls.Add(this.cmbLanguage);
            this.Controls.Add(this.lblDllPath);
            this.Controls.Add(this.txtDllPath);
            this.Controls.Add(this.btnBrowseDll);
            this.Controls.Add(this.btnAutoDetect);
            this.Controls.Add(this.lblDllStatus);
            this.Controls.Add(this.grpDllOptions);
            this.Controls.Add(this.lblSettingsPath);
            this.Controls.Add(this.txtSettingsPath);
            this.Controls.Add(this.btnBrowseSettings);
            this.Controls.Add(this.lblSettingsStatus);
            this.Controls.Add(this.grpSettingsOptions);
            this.Controls.Add(this.chkAutoBackup);
            this.Controls.Add(this.btnPatch);
            this.Controls.Add(this.btnRestore);
            this.Controls.Add(this.txtLog);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Frame Bitrate Unlocker";
            this.grpDllOptions.ResumeLayout(false);
            this.grpDllOptions.PerformLayout();
            this.grpSettingsOptions.ResumeLayout(false);
            this.grpSettingsOptions.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cmbLanguage;
        private System.Windows.Forms.Label lblDllPath;
        private System.Windows.Forms.TextBox txtDllPath;
        private System.Windows.Forms.Button btnBrowseDll;
        private System.Windows.Forms.Button btnAutoDetect;
        private System.Windows.Forms.Label lblDllStatus;
        private System.Windows.Forms.GroupBox grpDllOptions;
        private System.Windows.Forms.RadioButton rb500M;
        private System.Windows.Forms.RadioButton rb1G;
        private System.Windows.Forms.RadioButton rb2G;
        private System.Windows.Forms.Label lblSettingsPath;
        private System.Windows.Forms.TextBox txtSettingsPath;
        private System.Windows.Forms.Button btnBrowseSettings;
        private System.Windows.Forms.Label lblSettingsStatus;
        private System.Windows.Forms.GroupBox grpSettingsOptions;
        private System.Windows.Forms.CheckBox chkPatchSettings;
        private System.Windows.Forms.RadioButton rbBandwidthAuto;
        private System.Windows.Forms.RadioButton rbBandwidth1000;
        private System.Windows.Forms.RadioButton rbBandwidthMatchDll;
        private System.Windows.Forms.CheckBox chkAutoBackup;
        private System.Windows.Forms.Button btnPatch;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.TextBox txtLog;
    }
}