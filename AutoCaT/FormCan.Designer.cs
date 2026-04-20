namespace AutoCaT
{
    partial class FormCan
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.mainPanel = new System.Windows.Forms.Panel();
            this.deviceGroup = new System.Windows.Forms.GroupBox();
            this.ckb_MockData = new System.Windows.Forms.CheckBox();
            this.logGroup = new System.Windows.Forms.GroupBox();
            this.logTextBox = new System.Windows.Forms.TextBox();
            this.btnProductCommand = new System.Windows.Forms.Button();
            this.btnImuGrid = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.devBox0 = new System.Windows.Forms.GroupBox();
            this.openDevButton0 = new System.Windows.Forms.Button();
            this.closeDevButton0 = new System.Windows.Forms.Button();
            this.ch2Status0 = new System.Windows.Forms.Label();
            this.ch2Label0 = new System.Windows.Forms.Label();
            this.ch1Status0 = new System.Windows.Forms.Label();
            this.ch1Label0 = new System.Windows.Forms.Label();
            this.openButton = new System.Windows.Forms.Button();
            this.devBox1 = new System.Windows.Forms.GroupBox();
            this.openDevButton1 = new System.Windows.Forms.Button();
            this.closeDevButton1 = new System.Windows.Forms.Button();
            this.ch2Status1 = new System.Windows.Forms.Label();
            this.ch2Label1 = new System.Windows.Forms.Label();
            this.ch1Status1 = new System.Windows.Forms.Label();
            this.ch1Label1 = new System.Windows.Forms.Label();
            this.devBox2 = new System.Windows.Forms.GroupBox();
            this.openDevButton2 = new System.Windows.Forms.Button();
            this.closeDevButton2 = new System.Windows.Forms.Button();
            this.ch2Status2 = new System.Windows.Forms.Label();
            this.ch2Label2 = new System.Windows.Forms.Label();
            this.ch1Status2 = new System.Windows.Forms.Label();
            this.ch1Label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cob_Protocol = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cob_Can1Protocol = new System.Windows.Forms.ComboBox();
            this.cob_Can2Protocol = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cob_Can3Protocol = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.mainPanel.SuspendLayout();
            this.deviceGroup.SuspendLayout();
            this.logGroup.SuspendLayout();
            this.devBox0.SuspendLayout();
            this.devBox1.SuspendLayout();
            this.devBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.Controls.Add(this.deviceGroup);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Padding = new System.Windows.Forms.Padding(10, 9, 10, 9);
            this.mainPanel.Size = new System.Drawing.Size(472, 439);
            this.mainPanel.TabIndex = 0;
            // 
            // deviceGroup
            // 
            this.deviceGroup.Controls.Add(this.ckb_MockData);
            this.deviceGroup.Controls.Add(this.logGroup);
            this.deviceGroup.Controls.Add(this.btnProductCommand);
            this.deviceGroup.Controls.Add(this.btnImuGrid);
            this.deviceGroup.Controls.Add(this.closeButton);
            this.deviceGroup.Controls.Add(this.devBox0);
            this.deviceGroup.Controls.Add(this.openButton);
            this.deviceGroup.Controls.Add(this.devBox1);
            this.deviceGroup.Controls.Add(this.devBox2);
            this.deviceGroup.Location = new System.Drawing.Point(10, 10);
            this.deviceGroup.Name = "deviceGroup";
            this.deviceGroup.Size = new System.Drawing.Size(453, 532);
            this.deviceGroup.TabIndex = 0;
            this.deviceGroup.TabStop = false;
            this.deviceGroup.Text = "设备管理";
            // 
            // ckb_MockData
            // 
            this.ckb_MockData.AutoSize = true;
            this.ckb_MockData.Location = new System.Drawing.Point(354, 36);
            this.ckb_MockData.Name = "ckb_MockData";
            this.ckb_MockData.Size = new System.Drawing.Size(89, 19);
            this.ckb_MockData.TabIndex = 12;
            this.ckb_MockData.Text = "模拟数据";
            this.ckb_MockData.UseVisualStyleBackColor = true;
            // 
            // logGroup
            // 
            this.logGroup.Controls.Add(this.logTextBox);
            this.logGroup.Location = new System.Drawing.Point(3, 264);
            this.logGroup.Name = "logGroup";
            this.logGroup.Size = new System.Drawing.Size(443, 165);
            this.logGroup.TabIndex = 1;
            this.logGroup.TabStop = false;
            this.logGroup.Text = "日志";
            // 
            // logTextBox
            // 
            this.logTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logTextBox.Location = new System.Drawing.Point(3, 21);
            this.logTextBox.Multiline = true;
            this.logTextBox.Name = "logTextBox";
            this.logTextBox.ReadOnly = true;
            this.logTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.logTextBox.Size = new System.Drawing.Size(437, 141);
            this.logTextBox.TabIndex = 0;
            this.logTextBox.TextChanged += new System.EventHandler(this.logTextBox_TextChanged);
            // 
            // btnProductCommand
            // 
            this.btnProductCommand.Location = new System.Drawing.Point(336, 24);
            this.btnProductCommand.Name = "btnProductCommand";
            this.btnProductCommand.Size = new System.Drawing.Size(107, 40);
            this.btnProductCommand.TabIndex = 13;
            this.btnProductCommand.Text = "产品命令";
            this.btnProductCommand.UseVisualStyleBackColor = true;
            this.btnProductCommand.Click += new System.EventHandler(this.btnProductCommand_Click);
            // 
            // btnImuGrid
            // 
            this.btnImuGrid.Location = new System.Drawing.Point(226, 24);
            this.btnImuGrid.Name = "btnImuGrid";
            this.btnImuGrid.Size = new System.Drawing.Size(104, 40);
            this.btnImuGrid.TabIndex = 14;
            this.btnImuGrid.Text = "IMU Grid";
            this.btnImuGrid.UseVisualStyleBackColor = true;
            this.btnImuGrid.Click += new System.EventHandler(this.btnImuGrid_Click);
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(116, 24);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(104, 40);
            this.closeButton.TabIndex = 3;
            this.closeButton.Text = "关闭所有canfd设备";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // devBox0
            // 
            this.devBox0.Controls.Add(this.openDevButton0);
            this.devBox0.Controls.Add(this.closeDevButton0);
            this.devBox0.Controls.Add(this.ch2Status0);
            this.devBox0.Controls.Add(this.ch2Label0);
            this.devBox0.Controls.Add(this.ch1Status0);
            this.devBox0.Controls.Add(this.ch1Label0);
            this.devBox0.Location = new System.Drawing.Point(3, 76);
            this.devBox0.Name = "devBox0";
            this.devBox0.Size = new System.Drawing.Size(443, 48);
            this.devBox0.TabIndex = 0;
            this.devBox0.TabStop = false;
            this.devBox0.Text = "CANFD200U 设备 1";
            // 
            // openDevButton0
            // 
            this.openDevButton0.Location = new System.Drawing.Point(248, 11);
            this.openDevButton0.Name = "openDevButton0";
            this.openDevButton0.Size = new System.Drawing.Size(86, 28);
            this.openDevButton0.TabIndex = 8;
            this.openDevButton0.Tag = "0";
            this.openDevButton0.Text = "打开设备";
            this.openDevButton0.UseVisualStyleBackColor = true;
            this.openDevButton0.Click += new System.EventHandler(this.openDevButton_Click);
            // 
            // closeDevButton0
            // 
            this.closeDevButton0.Location = new System.Drawing.Point(337, 11);
            this.closeDevButton0.Name = "closeDevButton0";
            this.closeDevButton0.Size = new System.Drawing.Size(91, 28);
            this.closeDevButton0.TabIndex = 9;
            this.closeDevButton0.Tag = "0";
            this.closeDevButton0.Text = "关闭设备";
            this.closeDevButton0.UseVisualStyleBackColor = true;
            this.closeDevButton0.Click += new System.EventHandler(this.closeDevButton_Click);
            // 
            // ch2Status0
            // 
            this.ch2Status0.ForeColor = System.Drawing.Color.Red;
            this.ch2Status0.Location = new System.Drawing.Point(193, 18);
            this.ch2Status0.Name = "ch2Status0";
            this.ch2Status0.Size = new System.Drawing.Size(100, 19);
            this.ch2Status0.TabIndex = 5;
            this.ch2Status0.Text = "未打开";
            // 
            // ch2Label0
            // 
            this.ch2Label0.Location = new System.Drawing.Point(133, 18);
            this.ch2Label0.Name = "ch2Label0";
            this.ch2Label0.Size = new System.Drawing.Size(60, 19);
            this.ch2Label0.TabIndex = 4;
            this.ch2Label0.Text = "通道2:";
            // 
            // ch1Status0
            // 
            this.ch1Status0.ForeColor = System.Drawing.Color.Red;
            this.ch1Status0.Location = new System.Drawing.Point(70, 18);
            this.ch1Status0.Name = "ch1Status0";
            this.ch1Status0.Size = new System.Drawing.Size(100, 19);
            this.ch1Status0.TabIndex = 1;
            this.ch1Status0.Text = "未打开";
            // 
            // ch1Label0
            // 
            this.ch1Label0.Location = new System.Drawing.Point(10, 18);
            this.ch1Label0.Name = "ch1Label0";
            this.ch1Label0.Size = new System.Drawing.Size(60, 19);
            this.ch1Label0.TabIndex = 0;
            this.ch1Label0.Text = "通道1:";
            // 
            // openButton
            // 
            this.openButton.Location = new System.Drawing.Point(6, 24);
            this.openButton.Name = "openButton";
            this.openButton.Size = new System.Drawing.Size(104, 40);
            this.openButton.TabIndex = 0;
            this.openButton.Text = "打开所有CANFD设备";
            this.openButton.UseVisualStyleBackColor = true;
            this.openButton.Click += new System.EventHandler(this.openButton_Click);
            // 
            // devBox1
            // 
            this.devBox1.Controls.Add(this.openDevButton1);
            this.devBox1.Controls.Add(this.closeDevButton1);
            this.devBox1.Controls.Add(this.ch2Status1);
            this.devBox1.Controls.Add(this.ch2Label1);
            this.devBox1.Controls.Add(this.ch1Status1);
            this.devBox1.Controls.Add(this.ch1Label1);
            this.devBox1.Location = new System.Drawing.Point(3, 130);
            this.devBox1.Name = "devBox1";
            this.devBox1.Size = new System.Drawing.Size(443, 62);
            this.devBox1.TabIndex = 1;
            this.devBox1.TabStop = false;
            this.devBox1.Text = "CANFD200U 设备 2";
            // 
            // openDevButton1
            // 
            this.openDevButton1.Location = new System.Drawing.Point(248, 21);
            this.openDevButton1.Name = "openDevButton1";
            this.openDevButton1.Size = new System.Drawing.Size(86, 28);
            this.openDevButton1.TabIndex = 8;
            this.openDevButton1.Tag = "1";
            this.openDevButton1.Text = "打开设备";
            this.openDevButton1.UseVisualStyleBackColor = true;
            this.openDevButton1.Click += new System.EventHandler(this.openDevButton_Click);
            // 
            // closeDevButton1
            // 
            this.closeDevButton1.Location = new System.Drawing.Point(337, 21);
            this.closeDevButton1.Name = "closeDevButton1";
            this.closeDevButton1.Size = new System.Drawing.Size(91, 28);
            this.closeDevButton1.TabIndex = 9;
            this.closeDevButton1.Tag = "1";
            this.closeDevButton1.Text = "关闭设备";
            this.closeDevButton1.UseVisualStyleBackColor = true;
            this.closeDevButton1.Click += new System.EventHandler(this.closeDevButton_Click);
            // 
            // ch2Status1
            // 
            this.ch2Status1.ForeColor = System.Drawing.Color.Red;
            this.ch2Status1.Location = new System.Drawing.Point(193, 28);
            this.ch2Status1.Name = "ch2Status1";
            this.ch2Status1.Size = new System.Drawing.Size(100, 19);
            this.ch2Status1.TabIndex = 5;
            this.ch2Status1.Text = "未打开";
            // 
            // ch2Label1
            // 
            this.ch2Label1.Location = new System.Drawing.Point(133, 28);
            this.ch2Label1.Name = "ch2Label1";
            this.ch2Label1.Size = new System.Drawing.Size(60, 19);
            this.ch2Label1.TabIndex = 4;
            this.ch2Label1.Text = "通道2:";
            // 
            // ch1Status1
            // 
            this.ch1Status1.ForeColor = System.Drawing.Color.Red;
            this.ch1Status1.Location = new System.Drawing.Point(80, 28);
            this.ch1Status1.Name = "ch1Status1";
            this.ch1Status1.Size = new System.Drawing.Size(100, 19);
            this.ch1Status1.TabIndex = 1;
            this.ch1Status1.Text = "未打开";
            // 
            // ch1Label1
            // 
            this.ch1Label1.Location = new System.Drawing.Point(10, 28);
            this.ch1Label1.Name = "ch1Label1";
            this.ch1Label1.Size = new System.Drawing.Size(60, 19);
            this.ch1Label1.TabIndex = 0;
            this.ch1Label1.Text = "通道1:";
            // 
            // devBox2
            // 
            this.devBox2.Controls.Add(this.openDevButton2);
            this.devBox2.Controls.Add(this.closeDevButton2);
            this.devBox2.Controls.Add(this.ch2Status2);
            this.devBox2.Controls.Add(this.ch2Label2);
            this.devBox2.Controls.Add(this.ch1Status2);
            this.devBox2.Controls.Add(this.ch1Label2);
            this.devBox2.Location = new System.Drawing.Point(3, 198);
            this.devBox2.Name = "devBox2";
            this.devBox2.Size = new System.Drawing.Size(443, 60);
            this.devBox2.TabIndex = 2;
            this.devBox2.TabStop = false;
            this.devBox2.Text = "CANFD200U 设备 3";
            // 
            // openDevButton2
            // 
            this.openDevButton2.Location = new System.Drawing.Point(248, 22);
            this.openDevButton2.Name = "openDevButton2";
            this.openDevButton2.Size = new System.Drawing.Size(86, 28);
            this.openDevButton2.TabIndex = 8;
            this.openDevButton2.Tag = "2";
            this.openDevButton2.Text = "打开设备";
            this.openDevButton2.UseVisualStyleBackColor = true;
            this.openDevButton2.Click += new System.EventHandler(this.openDevButton_Click);
            // 
            // closeDevButton2
            // 
            this.closeDevButton2.Location = new System.Drawing.Point(337, 22);
            this.closeDevButton2.Name = "closeDevButton2";
            this.closeDevButton2.Size = new System.Drawing.Size(91, 28);
            this.closeDevButton2.TabIndex = 9;
            this.closeDevButton2.Tag = "2";
            this.closeDevButton2.Text = "关闭设备";
            this.closeDevButton2.UseVisualStyleBackColor = true;
            this.closeDevButton2.Click += new System.EventHandler(this.closeDevButton_Click);
            // 
            // ch2Status2
            // 
            this.ch2Status2.ForeColor = System.Drawing.Color.Red;
            this.ch2Status2.Location = new System.Drawing.Point(193, 25);
            this.ch2Status2.Name = "ch2Status2";
            this.ch2Status2.Size = new System.Drawing.Size(100, 19);
            this.ch2Status2.TabIndex = 5;
            this.ch2Status2.Text = "未打开";
            // 
            // ch2Label2
            // 
            this.ch2Label2.Location = new System.Drawing.Point(133, 25);
            this.ch2Label2.Name = "ch2Label2";
            this.ch2Label2.Size = new System.Drawing.Size(60, 19);
            this.ch2Label2.TabIndex = 4;
            this.ch2Label2.Text = "通道2:";
            // 
            // ch1Status2
            // 
            this.ch1Status2.ForeColor = System.Drawing.Color.Red;
            this.ch1Status2.Location = new System.Drawing.Point(70, 23);
            this.ch1Status2.Name = "ch1Status2";
            this.ch1Status2.Size = new System.Drawing.Size(100, 19);
            this.ch1Status2.TabIndex = 1;
            this.ch1Status2.Text = "未打开";
            // 
            // ch1Label2
            // 
            this.ch1Label2.Location = new System.Drawing.Point(10, 23);
            this.ch1Label2.Name = "ch1Label2";
            this.ch1Label2.Size = new System.Drawing.Size(60, 19);
            this.ch1Label2.TabIndex = 0;
            this.ch1Label2.Text = "通道1:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(13, 273);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "产品协议";
            // 
            // cob_Protocol
            // 
            this.cob_Protocol.FormattingEnabled = true;
            this.cob_Protocol.Location = new System.Drawing.Point(100, 269);
            this.cob_Protocol.Name = "cob_Protocol";
            this.cob_Protocol.Size = new System.Drawing.Size(306, 23);
            this.cob_Protocol.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(50, 308);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 15);
            this.label2.TabIndex = 6;
            this.label2.Text = "can1协议";
            // 
            // cob_Can1Protocol
            // 
            this.cob_Can1Protocol.FormattingEnabled = true;
            this.cob_Can1Protocol.Location = new System.Drawing.Point(16, 326);
            this.cob_Can1Protocol.Name = "cob_Can1Protocol";
            this.cob_Can1Protocol.Size = new System.Drawing.Size(119, 23);
            this.cob_Can1Protocol.TabIndex = 7;
            // 
            // cob_Can2Protocol
            // 
            this.cob_Can2Protocol.FormattingEnabled = true;
            this.cob_Can2Protocol.Location = new System.Drawing.Point(175, 326);
            this.cob_Can2Protocol.Name = "cob_Can2Protocol";
            this.cob_Can2Protocol.Size = new System.Drawing.Size(121, 23);
            this.cob_Can2Protocol.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(196, 308);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 15);
            this.label3.TabIndex = 8;
            this.label3.Text = "can2协议";
            // 
            // cob_Can3Protocol
            // 
            this.cob_Can3Protocol.FormattingEnabled = true;
            this.cob_Can3Protocol.Location = new System.Drawing.Point(323, 326);
            this.cob_Can3Protocol.Name = "cob_Can3Protocol";
            this.cob_Can3Protocol.Size = new System.Drawing.Size(104, 23);
            this.cob_Can3Protocol.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(337, 308);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(69, 15);
            this.label4.TabIndex = 10;
            this.label4.Text = "can3协议";
            // 
            // FormCan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(472, 439);
            this.Controls.Add(this.mainPanel);
            this.Name = "FormCan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "CANFD数据采集器";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormSettings_FormClosing);
            this.mainPanel.ResumeLayout(false);
            this.deviceGroup.ResumeLayout(false);
            this.deviceGroup.PerformLayout();
            this.logGroup.ResumeLayout(false);
            this.logGroup.PerformLayout();
            this.devBox0.ResumeLayout(false);
            this.devBox1.ResumeLayout(false);
            this.devBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.GroupBox logGroup;
        private System.Windows.Forms.TextBox logTextBox;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Button openButton;
        private System.Windows.Forms.GroupBox deviceGroup;
        private System.Windows.Forms.GroupBox devBox2;
        private System.Windows.Forms.Button openDevButton2;
        private System.Windows.Forms.Button closeDevButton2;
        private System.Windows.Forms.Label ch2Status2;
        private System.Windows.Forms.Label ch2Label2;
        private System.Windows.Forms.Label ch1Status2;
        private System.Windows.Forms.Label ch1Label2;
        private System.Windows.Forms.GroupBox devBox1;
        private System.Windows.Forms.Button openDevButton1;
        private System.Windows.Forms.Button closeDevButton1;
        private System.Windows.Forms.Label ch2Status1;
        private System.Windows.Forms.Label ch2Label1;
        private System.Windows.Forms.Label ch1Status1;
        private System.Windows.Forms.Label ch1Label1;
        private System.Windows.Forms.GroupBox devBox0;
        private System.Windows.Forms.Button openDevButton0;
        private System.Windows.Forms.Button closeDevButton0;
        private System.Windows.Forms.Label ch2Status0;
        private System.Windows.Forms.Label ch2Label0;
        private System.Windows.Forms.Label ch1Status0;
        private System.Windows.Forms.Label ch1Label0;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cob_Can3Protocol;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cob_Can2Protocol;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cob_Can1Protocol;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cob_Protocol;
        private System.Windows.Forms.CheckBox ckb_MockData;
        private System.Windows.Forms.Button btnProductCommand;
        private System.Windows.Forms.Button btnImuGrid;
    }
}
