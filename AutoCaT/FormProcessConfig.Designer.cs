namespace AutoCaT
{
    partial class FormProcessConfig
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.clbProcesses = new System.Windows.Forms.CheckedListBox();
            this.lblProcesses = new System.Windows.Forms.Label();
            this.dgvDurations = new System.Windows.Forms.DataGridView();
            this.colProcess = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuration = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblDuration = new System.Windows.Forms.Label();
            this.cmbProcessDevice = new System.Windows.Forms.ComboBox();
            this.lblDeviceConfig = new System.Windows.Forms.Label();
            this.chkChamber = new System.Windows.Forms.CheckBox();
            this.chkTurntable = new System.Windows.Forms.CheckBox();
            this.chkTurntableChamber = new System.Windows.Forms.CheckBox();
            this.chkPower = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblRule = new System.Windows.Forms.Label();
            this.btnAddProcess = new System.Windows.Forms.Button();
            this.btnEditProcess = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDurations)).BeginInit();
            this.SuspendLayout();
            // 
            // clbProcesses
            // 
            this.clbProcesses.CheckOnClick = true;
            this.clbProcesses.FormattingEnabled = true;
            this.clbProcesses.Location = new System.Drawing.Point(16, 39);
            this.clbProcesses.Name = "clbProcesses";
            this.clbProcesses.Size = new System.Drawing.Size(237, 124);
            this.clbProcesses.TabIndex = 0;
            this.clbProcesses.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbProcesses_ItemCheck);
            // 
            // lblProcesses
            // 
            this.lblProcesses.AutoSize = true;
            this.lblProcesses.Location = new System.Drawing.Point(13, 15);
            this.lblProcesses.Name = "lblProcesses";
            this.lblProcesses.Size = new System.Drawing.Size(67, 15);
            this.lblProcesses.TabIndex = 1;
            this.lblProcesses.Text = "选择工序";
            // 
            // dgvDurations
            // 
            this.dgvDurations.AllowUserToAddRows = false;
            this.dgvDurations.AllowUserToDeleteRows = false;
            this.dgvDurations.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDurations.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProcess,
            this.colMode,
            this.colDuration});
            this.dgvDurations.Location = new System.Drawing.Point(269, 39);
            this.dgvDurations.Name = "dgvDurations";
            this.dgvDurations.RowHeadersVisible = false;
            this.dgvDurations.RowHeadersWidth = 51;
            this.dgvDurations.RowTemplate.Height = 27;
            this.dgvDurations.Size = new System.Drawing.Size(406, 124);
            this.dgvDurations.TabIndex = 2;
            // 
            // colProcess
            // 
            this.colProcess.HeaderText = "工序";
            this.colProcess.MinimumWidth = 6;
            this.colProcess.Name = "colProcess";
            this.colProcess.ReadOnly = true;
            this.colProcess.Width = 150;
            // 
            // colMode
            // 
            this.colMode.HeaderText = "计时方式";
            this.colMode.MinimumWidth = 6;
            this.colMode.Name = "colMode";
            this.colMode.ReadOnly = true;
            this.colMode.Width = 120;
            // 
            // colDuration
            // 
            this.colDuration.HeaderText = "时长(秒)";
            this.colDuration.MinimumWidth = 6;
            this.colDuration.Name = "colDuration";
            this.colDuration.Width = 110;
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(266, 15);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(142, 15);
            this.lblDuration.TabIndex = 3;
            this.lblDuration.Text = "倒计时工序时长配置";
            // 
            // cmbProcessDevice
            // 
            this.cmbProcessDevice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProcessDevice.FormattingEnabled = true;
            this.cmbProcessDevice.Location = new System.Drawing.Point(16, 203);
            this.cmbProcessDevice.Name = "cmbProcessDevice";
            this.cmbProcessDevice.Size = new System.Drawing.Size(237, 23);
            this.cmbProcessDevice.TabIndex = 4;
            this.cmbProcessDevice.SelectedIndexChanged += new System.EventHandler(this.cmbProcessDevice_SelectedIndexChanged);
            // 
            // lblDeviceConfig
            // 
            this.lblDeviceConfig.AutoSize = true;
            this.lblDeviceConfig.Location = new System.Drawing.Point(13, 180);
            this.lblDeviceConfig.Name = "lblDeviceConfig";
            this.lblDeviceConfig.Size = new System.Drawing.Size(97, 15);
            this.lblDeviceConfig.TabIndex = 5;
            this.lblDeviceConfig.Text = "外设配置工序";
            // 
            // chkChamber
            // 
            this.chkChamber.AutoSize = true;
            this.chkChamber.Location = new System.Drawing.Point(269, 205);
            this.chkChamber.Name = "chkChamber";
            this.chkChamber.Size = new System.Drawing.Size(89, 19);
            this.chkChamber.TabIndex = 6;
            this.chkChamber.Text = "温箱设备";
            this.chkChamber.UseVisualStyleBackColor = true;
            this.chkChamber.CheckedChanged += new System.EventHandler(this.DeviceCheck_Changed);
            // 
            // chkTurntable
            // 
            this.chkTurntable.AutoSize = true;
            this.chkTurntable.Location = new System.Drawing.Point(359, 205);
            this.chkTurntable.Name = "chkTurntable";
            this.chkTurntable.Size = new System.Drawing.Size(89, 19);
            this.chkTurntable.TabIndex = 7;
            this.chkTurntable.Text = "转台设备";
            this.chkTurntable.UseVisualStyleBackColor = true;
            this.chkTurntable.CheckedChanged += new System.EventHandler(this.DeviceCheck_Changed);
            // 
            // chkTurntableChamber
            // 
            this.chkTurntableChamber.AutoSize = true;
            this.chkTurntableChamber.Location = new System.Drawing.Point(449, 205);
            this.chkTurntableChamber.Name = "chkTurntableChamber";
            this.chkTurntableChamber.Size = new System.Drawing.Size(119, 19);
            this.chkTurntableChamber.TabIndex = 8;
            this.chkTurntableChamber.Text = "转台温箱设备";
            this.chkTurntableChamber.UseVisualStyleBackColor = true;
            this.chkTurntableChamber.CheckedChanged += new System.EventHandler(this.DeviceCheck_Changed);
            // 
            // chkPower
            // 
            this.chkPower.AutoSize = true;
            this.chkPower.Location = new System.Drawing.Point(554, 205);
            this.chkPower.Name = "chkPower";
            this.chkPower.Size = new System.Drawing.Size(89, 19);
            this.chkPower.TabIndex = 9;
            this.chkPower.Text = "电源设备";
            this.chkPower.UseVisualStyleBackColor = true;
            this.chkPower.CheckedChanged += new System.EventHandler(this.DeviceCheck_Changed);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(269, 268);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 31);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "保存配置";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(398, 268);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(110, 31);
            this.btnStart.TabIndex = 11;
            this.btnStart.Text = "开始执行";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(527, 268);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 31);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "关闭";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblRule
            // 
            this.lblRule.Location = new System.Drawing.Point(16, 239);
            this.lblRule.Name = "lblRule";
            this.lblRule.Size = new System.Drawing.Size(237, 60);
            this.lblRule.TabIndex = 13;
            this.lblRule.Text = "规则：单选任一工序；联动仅允许“转台标定 + 转台测试”。";
            // 
            // btnAddProcess
            // 
            this.btnAddProcess.Location = new System.Drawing.Point(104, 10);
            this.btnAddProcess.Name = "btnAddProcess";
            this.btnAddProcess.Size = new System.Drawing.Size(70, 24);
            this.btnAddProcess.TabIndex = 14;
            this.btnAddProcess.Text = "新增";
            this.btnAddProcess.UseVisualStyleBackColor = true;
            this.btnAddProcess.Click += new System.EventHandler(this.btnAddProcess_Click);
            // 
            // btnEditProcess
            // 
            this.btnEditProcess.Location = new System.Drawing.Point(183, 10);
            this.btnEditProcess.Name = "btnEditProcess";
            this.btnEditProcess.Size = new System.Drawing.Size(70, 24);
            this.btnEditProcess.TabIndex = 15;
            this.btnEditProcess.Text = "修改";
            this.btnEditProcess.UseVisualStyleBackColor = true;
            this.btnEditProcess.Click += new System.EventHandler(this.btnEditProcess_Click);
            // 
            // FormProcessConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(692, 318);
            this.Controls.Add(this.btnEditProcess);
            this.Controls.Add(this.btnAddProcess);
            this.Controls.Add(this.lblRule);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.chkPower);
            this.Controls.Add(this.chkTurntableChamber);
            this.Controls.Add(this.chkTurntable);
            this.Controls.Add(this.chkChamber);
            this.Controls.Add(this.lblDeviceConfig);
            this.Controls.Add(this.cmbProcessDevice);
            this.Controls.Add(this.lblDuration);
            this.Controls.Add(this.dgvDurations);
            this.Controls.Add(this.lblProcesses);
            this.Controls.Add(this.clbProcesses);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormProcessConfig";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "工序配置";
            this.Load += new System.EventHandler(this.FormProcessConfig_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDurations)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckedListBox clbProcesses;
        private System.Windows.Forms.Label lblProcesses;
        private System.Windows.Forms.DataGridView dgvDurations;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.ComboBox cmbProcessDevice;
        private System.Windows.Forms.Label lblDeviceConfig;
        private System.Windows.Forms.CheckBox chkChamber;
        private System.Windows.Forms.CheckBox chkTurntable;
        private System.Windows.Forms.CheckBox chkTurntableChamber;
        private System.Windows.Forms.CheckBox chkPower;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblRule;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProcess;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDuration;
        private System.Windows.Forms.Button btnAddProcess;
        private System.Windows.Forms.Button btnEditProcess;
    }
}
