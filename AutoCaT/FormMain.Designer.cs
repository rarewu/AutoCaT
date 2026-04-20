namespace AutoCaT
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPageStatus = new System.Windows.Forms.TabPage();
            this.flowLayoutPanelStatus = new System.Windows.Forms.FlowLayoutPanel();
            this.tabPageRealTime = new System.Windows.Forms.TabPage();
            this.dgvRealTimeData = new System.Windows.Forms.DataGridView();
            this.tabPageAlarm = new System.Windows.Forms.TabPage();
            this.tabPageDataProcess = new System.Windows.Forms.TabPage();
            this.dgvStatusInfo = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_SearchPath = new System.Windows.Forms.Button();
            this.txb_DataPath = new System.Windows.Forms.TextBox();
            this.lbl_DataPath = new System.Windows.Forms.Label();
            this.btnCapture = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.btnClearData = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.LoginToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.用户登录ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.设置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.canfd设置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.串口设置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.工装设置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.转台设置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.电源设置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.工序配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.顶部区域配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.产品命令ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabLayoutMain = new System.Windows.Forms.TableLayoutPanel();
            this.gp_TimerInfo = new System.Windows.Forms.GroupBox();
            this.gp_RealTimeInfo = new System.Windows.Forms.GroupBox();
            this.gp_DeviceInfo = new System.Windows.Forms.GroupBox();
            this.gp_ProcessInfo = new System.Windows.Forms.GroupBox();
            this.gp_ProductInfo = new System.Windows.Forms.GroupBox();
            this.tabControl1.SuspendLayout();
            this.tabPageStatus.SuspendLayout();
            this.tabPageRealTime.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealTimeData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatusInfo)).BeginInit();
            this.panel2.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.tabLayoutMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabLayoutMain.SetColumnSpan(this.tabControl1, 5);
            this.tabControl1.Controls.Add(this.tabPageStatus);
            this.tabControl1.Controls.Add(this.tabPageRealTime);
            this.tabControl1.Controls.Add(this.tabPageAlarm);
            this.tabControl1.Controls.Add(this.tabPageDataProcess);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(4, 153);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabControl1.Name = "tabControl1";
            this.tabLayoutMain.SetRowSpan(this.tabControl1, 2);
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1227, 402);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPageStatus
            // 
            this.tabPageStatus.Controls.Add(this.flowLayoutPanelStatus);
            this.tabPageStatus.Location = new System.Drawing.Point(4, 25);
            this.tabPageStatus.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPageStatus.Name = "tabPageStatus";
            this.tabPageStatus.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPageStatus.Size = new System.Drawing.Size(1219, 373);
            this.tabPageStatus.TabIndex = 0;
            this.tabPageStatus.Text = "状态信息";
            this.tabPageStatus.UseVisualStyleBackColor = true;
            // 
            // flowLayoutPanelStatus
            // 
            this.flowLayoutPanelStatus.AutoScroll = true;
            this.flowLayoutPanelStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanelStatus.Location = new System.Drawing.Point(4, 3);
            this.flowLayoutPanelStatus.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.flowLayoutPanelStatus.Name = "flowLayoutPanelStatus";
            this.flowLayoutPanelStatus.Size = new System.Drawing.Size(1211, 367);
            this.flowLayoutPanelStatus.TabIndex = 0;
            // 
            // tabPageRealTime
            // 
            this.tabPageRealTime.Controls.Add(this.dgvRealTimeData);
            this.tabPageRealTime.Location = new System.Drawing.Point(4, 25);
            this.tabPageRealTime.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPageRealTime.Name = "tabPageRealTime";
            this.tabPageRealTime.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.tabPageRealTime.Size = new System.Drawing.Size(1219, 373);
            this.tabPageRealTime.TabIndex = 1;
            this.tabPageRealTime.Text = "实时数据";
            this.tabPageRealTime.UseVisualStyleBackColor = true;
            // 
            // dgvRealTimeData
            // 
            this.dgvRealTimeData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRealTimeData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRealTimeData.Location = new System.Drawing.Point(4, 3);
            this.dgvRealTimeData.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.dgvRealTimeData.Name = "dgvRealTimeData";
            this.dgvRealTimeData.RowHeadersWidth = 51;
            this.dgvRealTimeData.Size = new System.Drawing.Size(1211, 367);
            this.dgvRealTimeData.TabIndex = 0;
            // 
            // tabPageAlarm
            // 
            this.tabPageAlarm.Location = new System.Drawing.Point(4, 25);
            this.tabPageAlarm.Name = "tabPageAlarm";
            this.tabPageAlarm.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageAlarm.Size = new System.Drawing.Size(1219, 373);
            this.tabPageAlarm.TabIndex = 2;
            this.tabPageAlarm.Text = "报警信息";
            this.tabPageAlarm.UseVisualStyleBackColor = true;
            // 
            // tabPageDataProcess
            // 
            this.tabPageDataProcess.Location = new System.Drawing.Point(4, 25);
            this.tabPageDataProcess.Name = "tabPageDataProcess";
            this.tabPageDataProcess.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageDataProcess.Size = new System.Drawing.Size(1219, 373);
            this.tabPageDataProcess.TabIndex = 3;
            this.tabPageDataProcess.Text = "数据处理";
            this.tabPageDataProcess.UseVisualStyleBackColor = true;
            // 
            // dgvStatusInfo
            // 
            this.dgvStatusInfo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStatusInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStatusInfo.Location = new System.Drawing.Point(3, 3);
            this.dgvStatusInfo.Name = "dgvStatusInfo";
            this.dgvStatusInfo.RowHeadersWidth = 51;
            this.dgvStatusInfo.Size = new System.Drawing.Size(1186, 618);
            this.dgvStatusInfo.TabIndex = 0;
            // 
            // panel2
            // 
            this.tabLayoutMain.SetColumnSpan(this.panel2, 5);
            this.panel2.Controls.Add(this.btn_SearchPath);
            this.panel2.Controls.Add(this.txb_DataPath);
            this.panel2.Controls.Add(this.lbl_DataPath);
            this.panel2.Controls.Add(this.btnCapture);
            this.panel2.Controls.Add(this.btnReport);
            this.panel2.Controls.Add(this.btnCalculate);
            this.panel2.Controls.Add(this.btnClearData);
            this.panel2.Location = new System.Drawing.Point(4, 561);
            this.panel2.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1227, 44);
            this.panel2.TabIndex = 2;
            // 
            // btn_SearchPath
            // 
            this.btn_SearchPath.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btn_SearchPath.Location = new System.Drawing.Point(725, 8);
            this.btn_SearchPath.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btn_SearchPath.Name = "btn_SearchPath";
            this.btn_SearchPath.Size = new System.Drawing.Size(100, 27);
            this.btn_SearchPath.TabIndex = 13;
            this.btn_SearchPath.Text = "选择路径";
            this.btn_SearchPath.UseVisualStyleBackColor = true;
            // 
            // txb_DataPath
            // 
            this.txb_DataPath.Location = new System.Drawing.Point(89, 7);
            this.txb_DataPath.Name = "txb_DataPath";
            this.txb_DataPath.Size = new System.Drawing.Size(620, 25);
            this.txb_DataPath.TabIndex = 12;
            this.txb_DataPath.Text = "D:\\SourceFile\\AutoTester\\Data";
            // 
            // lbl_DataPath
            // 
            this.lbl_DataPath.AutoSize = true;
            this.lbl_DataPath.Location = new System.Drawing.Point(8, 13);
            this.lbl_DataPath.Name = "lbl_DataPath";
            this.lbl_DataPath.Size = new System.Drawing.Size(75, 15);
            this.lbl_DataPath.TabIndex = 11;
            this.lbl_DataPath.Text = "数据路径:";
            // 
            // btnCapture
            // 
            this.btnCapture.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnCapture.Location = new System.Drawing.Point(887, 7);
            this.btnCapture.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(100, 27);
            this.btnCapture.TabIndex = 8;
            this.btnCapture.Text = "数据采集";
            this.btnCapture.UseVisualStyleBackColor = true;
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);
            // 
            // btnReport
            // 
            this.btnReport.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnReport.Location = new System.Drawing.Point(1113, 7);
            this.btnReport.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(100, 27);
            this.btnReport.TabIndex = 7;
            this.btnReport.Text = "报告输出";
            this.btnReport.UseVisualStyleBackColor = true;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Anchor = System.Windows.Forms.AnchorStyles.Right;
            this.btnCalculate.Location = new System.Drawing.Point(995, 7);
            this.btnCalculate.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(100, 27);
            this.btnCalculate.TabIndex = 6;
            this.btnCalculate.Text = "计算";
            this.btnCalculate.UseVisualStyleBackColor = true;
            // 
            // btnClearData
            // 
            this.btnClearData.Location = new System.Drawing.Point(1583, 9);
            this.btnClearData.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.btnClearData.Name = "btnClearData";
            this.btnClearData.Size = new System.Drawing.Size(100, 27);
            this.btnClearData.TabIndex = 10;
            this.btnClearData.Text = "清空数据";
            this.btnClearData.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.LoginToolStripMenuItem,
            this.设置ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1235, 30);
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // LoginToolStripMenuItem
            // 
            this.LoginToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.用户登录ToolStripMenuItem});
            this.LoginToolStripMenuItem.Name = "LoginToolStripMenuItem";
            this.LoginToolStripMenuItem.Size = new System.Drawing.Size(53, 26);
            this.LoginToolStripMenuItem.Text = "登录";
            // 
            // 用户登录ToolStripMenuItem
            // 
            this.用户登录ToolStripMenuItem.Name = "用户登录ToolStripMenuItem";
            this.用户登录ToolStripMenuItem.Size = new System.Drawing.Size(152, 26);
            this.用户登录ToolStripMenuItem.Text = "用户登录";
            this.用户登录ToolStripMenuItem.Click += new System.EventHandler(this.用户登录ToolStripMenuItem_Click);
            // 
            // 设置ToolStripMenuItem
            // 
            this.设置ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.canfd设置ToolStripMenuItem,
            this.串口设置ToolStripMenuItem,
            this.工装设置ToolStripMenuItem,
            this.转台设置ToolStripMenuItem,
            this.电源设置ToolStripMenuItem,
            this.工序配置ToolStripMenuItem,
            this.顶部区域配置ToolStripMenuItem,
            this.产品命令ToolStripMenuItem});
            this.设置ToolStripMenuItem.Name = "设置ToolStripMenuItem";
            this.设置ToolStripMenuItem.Size = new System.Drawing.Size(53, 26);
            this.设置ToolStripMenuItem.Text = "设置";
            // 
            // canfd设置ToolStripMenuItem
            // 
            this.canfd设置ToolStripMenuItem.Name = "canfd设置ToolStripMenuItem";
            this.canfd设置ToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.canfd设置ToolStripMenuItem.Text = "Can设置";
            this.canfd设置ToolStripMenuItem.Click += new System.EventHandler(this.canfd设置ToolStripMenuItem_Click);
            // 
            // 串口设置ToolStripMenuItem
            // 
            this.串口设置ToolStripMenuItem.Name = "串口设置ToolStripMenuItem";
            this.串口设置ToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.串口设置ToolStripMenuItem.Text = "串口设置";
            this.串口设置ToolStripMenuItem.Visible = false;
            this.串口设置ToolStripMenuItem.Click += new System.EventHandler(this.串口设置ToolStripMenuItem_Click);
            // 
            // 工装设置ToolStripMenuItem
            // 
            this.工装设置ToolStripMenuItem.Name = "工装设置ToolStripMenuItem";
            this.工装设置ToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.工装设置ToolStripMenuItem.Text = "IMU Grid";
            this.工装设置ToolStripMenuItem.Visible = false;
            this.工装设置ToolStripMenuItem.Click += new System.EventHandler(this.工装设置ToolStripMenuItem_Click);
            // 
            // 转台设置ToolStripMenuItem
            // 
            this.转台设置ToolStripMenuItem.Name = "转台设置ToolStripMenuItem";
            this.转台设置ToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.转台设置ToolStripMenuItem.Text = "转台设置";
            this.转台设置ToolStripMenuItem.Click += new System.EventHandler(this.转台设置ToolStripMenuItem_Click);
            // 
            // 电源设置ToolStripMenuItem
            // 
            this.电源设置ToolStripMenuItem.Name = "电源设置ToolStripMenuItem";
            this.电源设置ToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.电源设置ToolStripMenuItem.Text = "电源设置";
            this.电源设置ToolStripMenuItem.Click += new System.EventHandler(this.电源设置ToolStripMenuItem_Click);
            // 
            // 工序配置ToolStripMenuItem
            // 
            this.工序配置ToolStripMenuItem.Name = "工序配置ToolStripMenuItem";
            this.工序配置ToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.工序配置ToolStripMenuItem.Text = "工序配置";
            this.工序配置ToolStripMenuItem.Click += new System.EventHandler(this.工序配置ToolStripMenuItem_Click);
            // 
            // 顶部区域配置ToolStripMenuItem
            // 
            this.顶部区域配置ToolStripMenuItem.Name = "顶部区域配置ToolStripMenuItem";
            this.顶部区域配置ToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.顶部区域配置ToolStripMenuItem.Text = "顶部区域配置";
            this.顶部区域配置ToolStripMenuItem.Click += new System.EventHandler(this.顶部区域配置ToolStripMenuItem_Click);
            // 
            // 产品命令ToolStripMenuItem
            // 
            this.产品命令ToolStripMenuItem.Name = "产品命令ToolStripMenuItem";
            this.产品命令ToolStripMenuItem.Size = new System.Drawing.Size(182, 26);
            this.产品命令ToolStripMenuItem.Text = "产品命令";
            this.产品命令ToolStripMenuItem.Click += new System.EventHandler(this.产品命令ToolStripMenuItem_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.statusStrip1.Location = new System.Drawing.Point(0, 638);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1235, 26);
            this.statusStrip1.TabIndex = 6;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(43, 20);
            this.toolStripStatusLabel1.Text = "用户:";
            // 
            // tabLayoutMain
            // 
            this.tabLayoutMain.ColumnCount = 5;
            this.tabLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tabLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tabLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tabLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tabLayoutMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tabLayoutMain.Controls.Add(this.gp_TimerInfo, 2, 0);
            this.tabLayoutMain.Controls.Add(this.gp_RealTimeInfo, 4, 0);
            this.tabLayoutMain.Controls.Add(this.gp_DeviceInfo, 3, 0);
            this.tabLayoutMain.Controls.Add(this.panel2, 0, 3);
            this.tabLayoutMain.Controls.Add(this.tabControl1, 0, 1);
            this.tabLayoutMain.Controls.Add(this.gp_ProcessInfo, 0, 0);
            this.tabLayoutMain.Controls.Add(this.gp_ProductInfo, 1, 0);
            this.tabLayoutMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabLayoutMain.Location = new System.Drawing.Point(0, 30);
            this.tabLayoutMain.Name = "tabLayoutMain";
            this.tabLayoutMain.RowCount = 4;
            this.tabLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 150F));
            this.tabLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tabLayoutMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tabLayoutMain.Size = new System.Drawing.Size(1235, 608);
            this.tabLayoutMain.TabIndex = 7;
            // 
            // gp_TimerInfo
            // 
            this.gp_TimerInfo.Location = new System.Drawing.Point(497, 3);
            this.gp_TimerInfo.Name = "gp_TimerInfo";
            this.gp_TimerInfo.Size = new System.Drawing.Size(241, 144);
            this.gp_TimerInfo.TabIndex = 10;
            this.gp_TimerInfo.TabStop = false;
            this.gp_TimerInfo.Text = "实时状态";
            // 
            // gp_RealTimeInfo
            // 
            this.gp_RealTimeInfo.Location = new System.Drawing.Point(991, 3);
            this.gp_RealTimeInfo.Name = "gp_RealTimeInfo";
            this.gp_RealTimeInfo.Size = new System.Drawing.Size(241, 144);
            this.gp_RealTimeInfo.TabIndex = 11;
            this.gp_RealTimeInfo.TabStop = false;
            this.gp_RealTimeInfo.Text = "实时监视";
            // 
            // gp_DeviceInfo
            // 
            this.gp_DeviceInfo.Location = new System.Drawing.Point(744, 3);
            this.gp_DeviceInfo.Name = "gp_DeviceInfo";
            this.gp_DeviceInfo.Size = new System.Drawing.Size(241, 144);
            this.gp_DeviceInfo.TabIndex = 11;
            this.gp_DeviceInfo.TabStop = false;
            this.gp_DeviceInfo.Text = "设备信息";
            // 
            // gp_ProcessInfo
            // 
            this.gp_ProcessInfo.Location = new System.Drawing.Point(3, 3);
            this.gp_ProcessInfo.Name = "gp_ProcessInfo";
            this.gp_ProcessInfo.Size = new System.Drawing.Size(241, 144);
            this.gp_ProcessInfo.TabIndex = 8;
            this.gp_ProcessInfo.TabStop = false;
            this.gp_ProcessInfo.Text = "工序信息";
            // 
            // gp_ProductInfo
            // 
            this.gp_ProductInfo.Location = new System.Drawing.Point(250, 3);
            this.gp_ProductInfo.Name = "gp_ProductInfo";
            this.gp_ProductInfo.Size = new System.Drawing.Size(241, 144);
            this.gp_ProductInfo.TabIndex = 9;
            this.gp_ProductInfo.TabStop = false;
            this.gp_ProductInfo.Text = "产品信息";
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1235, 664);
            this.Controls.Add(this.tabLayoutMain);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IMU标定测试系统";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPageStatus.ResumeLayout(false);
            this.tabPageRealTime.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRealTimeData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatusInfo)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.tabLayoutMain.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPageStatus;
        private System.Windows.Forms.TabPage tabPageRealTime;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelStatus;
        private System.Windows.Forms.DataGridView dgvStatusInfo;
        private System.Windows.Forms.DataGridView dgvRealTimeData;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnCapture;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClearData;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem LoginToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 设置ToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.TableLayoutPanel tabLayoutMain;
        private System.Windows.Forms.TabPage tabPageAlarm;
        private System.Windows.Forms.TabPage tabPageDataProcess;
        private System.Windows.Forms.ToolStripMenuItem 用户登录ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem canfd设置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 串口设置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 工装设置ToolStripMenuItem;
        private System.Windows.Forms.Label lbl_DataPath;
        private System.Windows.Forms.GroupBox gp_RealTimeInfo;
        private System.Windows.Forms.GroupBox gp_ProcessInfo;
        private System.Windows.Forms.GroupBox gp_ProductInfo;
        private System.Windows.Forms.GroupBox gp_TimerInfo;
        private System.Windows.Forms.GroupBox gp_DeviceInfo;
        private System.Windows.Forms.TextBox txb_DataPath;
        private System.Windows.Forms.Button btn_SearchPath;
        private System.Windows.Forms.ToolStripMenuItem 转台设置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 电源设置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 工序配置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 顶部区域配置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 产品命令ToolStripMenuItem;
    }
}