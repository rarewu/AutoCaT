namespace AutoCaT
{
    partial class FormSerial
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

        private void InitializeComponent()
        {
            this.panelSerialRows = new System.Windows.Forms.FlowLayoutPanel();
            this.btnImuGrid = new System.Windows.Forms.Button();
            this.btnRefreshPorts = new System.Windows.Forms.Button();
            this.btnOpenAll = new System.Windows.Forms.Button();
            this.btnCloseAll = new System.Windows.Forms.Button();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // panelSerialRows
            // 
            this.panelSerialRows.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.panelSerialRows.Location = new System.Drawing.Point(12, 52);
            this.panelSerialRows.Name = "panelSerialRows";
            this.panelSerialRows.Size = new System.Drawing.Size(616, 253);
            this.panelSerialRows.TabIndex = 0;
            this.panelSerialRows.WrapContents = false;
            // 
            // btnImuGrid
            // 
            this.btnImuGrid.Location = new System.Drawing.Point(12, 12);
            this.btnImuGrid.Name = "btnImuGrid";
            this.btnImuGrid.Size = new System.Drawing.Size(108, 34);
            this.btnImuGrid.TabIndex = 1;
            this.btnImuGrid.Text = "IMU Grid设置";
            this.btnImuGrid.UseVisualStyleBackColor = true;
            this.btnImuGrid.Click += new System.EventHandler(this.btnImuGrid_Click);
            // 
            // btnRefreshPorts
            // 
            this.btnRefreshPorts.Location = new System.Drawing.Point(126, 12);
            this.btnRefreshPorts.Name = "btnRefreshPorts";
            this.btnRefreshPorts.Size = new System.Drawing.Size(108, 34);
            this.btnRefreshPorts.TabIndex = 2;
            this.btnRefreshPorts.Text = "刷新串口";
            this.btnRefreshPorts.UseVisualStyleBackColor = true;
            this.btnRefreshPorts.Click += new System.EventHandler(this.btnRefreshPorts_Click);
            // 
            // btnOpenAll
            // 
            this.btnOpenAll.Location = new System.Drawing.Point(240, 12);
            this.btnOpenAll.Name = "btnOpenAll";
            this.btnOpenAll.Size = new System.Drawing.Size(108, 34);
            this.btnOpenAll.TabIndex = 3;
            this.btnOpenAll.Text = "全部打开";
            this.btnOpenAll.UseVisualStyleBackColor = true;
            this.btnOpenAll.Click += new System.EventHandler(this.btnOpenAll_Click);
            // 
            // btnCloseAll
            // 
            this.btnCloseAll.Location = new System.Drawing.Point(354, 12);
            this.btnCloseAll.Name = "btnCloseAll";
            this.btnCloseAll.Size = new System.Drawing.Size(108, 34);
            this.btnCloseAll.TabIndex = 4;
            this.btnCloseAll.Text = "全部关闭";
            this.btnCloseAll.UseVisualStyleBackColor = true;
            this.btnCloseAll.Click += new System.EventHandler(this.btnCloseAll_Click);
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(12, 341);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(616, 175);
            this.txtLog.TabIndex = 4;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(9, 323);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(61, 15);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "状态: -";
            // 
            // FormSerial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(641, 521);
            this.Controls.Add(this.panelSerialRows);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.btnCloseAll);
            this.Controls.Add(this.btnOpenAll);
            this.Controls.Add(this.btnRefreshPorts);
            this.Controls.Add(this.btnImuGrid);
            this.Name = "FormSerial";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "串口设置";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.FlowLayoutPanel panelSerialRows;
        private System.Windows.Forms.Button btnImuGrid;
        private System.Windows.Forms.Button btnRefreshPorts;
        private System.Windows.Forms.Button btnOpenAll;
        private System.Windows.Forms.Button btnCloseAll;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.Label lblStatus;
    }
}
