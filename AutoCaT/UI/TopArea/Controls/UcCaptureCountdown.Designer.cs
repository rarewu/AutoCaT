namespace AutoCaT.UI.TopArea.Controls
{
    partial class UcCaptureCountdown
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
            this.lblCaptureStatus = new System.Windows.Forms.Label();
            this.lblCountdown = new System.Windows.Forms.Label();
            this.lblRealtimeCount = new System.Windows.Forms.Label();
            this.txtCaptureStatus = new System.Windows.Forms.TextBox();
            this.txtCountdown = new System.Windows.Forms.TextBox();
            this.txtRealtimeCount = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblCaptureStatus
            // 
            this.lblCaptureStatus.AutoSize = true;
            this.lblCaptureStatus.Location = new System.Drawing.Point(8, 10);
            this.lblCaptureStatus.Name = "lblCaptureStatus";
            this.lblCaptureStatus.Size = new System.Drawing.Size(67, 15);
            this.lblCaptureStatus.TabIndex = 0;
            this.lblCaptureStatus.Text = "采集状态";
            // 
            // lblCountdown
            // 
            this.lblCountdown.AutoSize = true;
            this.lblCountdown.Location = new System.Drawing.Point(8, 46);
            this.lblCountdown.Name = "lblCountdown";
            this.lblCountdown.Size = new System.Drawing.Size(52, 15);
            this.lblCountdown.TabIndex = 1;
            this.lblCountdown.Text = "倒计时";
            // 
            // lblRealtimeCount
            // 
            this.lblRealtimeCount.AutoSize = true;
            this.lblRealtimeCount.Location = new System.Drawing.Point(8, 88);
            this.lblRealtimeCount.Name = "lblRealtimeCount";
            this.lblRealtimeCount.Size = new System.Drawing.Size(67, 15);
            this.lblRealtimeCount.TabIndex = 2;
            this.lblRealtimeCount.Text = "实时条数";
            // 
            // txtCaptureStatus
            // 
            this.txtCaptureStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCaptureStatus.Location = new System.Drawing.Point(82, 7);
            this.txtCaptureStatus.Name = "txtCaptureStatus";
            this.txtCaptureStatus.ReadOnly = true;
            this.txtCaptureStatus.Size = new System.Drawing.Size(200, 25);
            this.txtCaptureStatus.TabIndex = 3;
            // 
            // txtCountdown
            // 
            this.txtCountdown.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCountdown.Font = new System.Drawing.Font("Microsoft YaHei UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtCountdown.Location = new System.Drawing.Point(82, 35);
            this.txtCountdown.Name = "txtCountdown";
            this.txtCountdown.ReadOnly = true;
            this.txtCountdown.Size = new System.Drawing.Size(200, 42);
            this.txtCountdown.TabIndex = 4;
            this.txtCountdown.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtRealtimeCount
            // 
            this.txtRealtimeCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRealtimeCount.Location = new System.Drawing.Point(82, 84);
            this.txtRealtimeCount.Name = "txtRealtimeCount";
            this.txtRealtimeCount.ReadOnly = true;
            this.txtRealtimeCount.Size = new System.Drawing.Size(200, 25);
            this.txtRealtimeCount.TabIndex = 5;
            // 
            // UcCaptureCountdown
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtRealtimeCount);
            this.Controls.Add(this.txtCountdown);
            this.Controls.Add(this.txtCaptureStatus);
            this.Controls.Add(this.lblRealtimeCount);
            this.Controls.Add(this.lblCountdown);
            this.Controls.Add(this.lblCaptureStatus);
            this.Name = "UcCaptureCountdown";
            this.Size = new System.Drawing.Size(290, 118);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblCaptureStatus;
        private System.Windows.Forms.Label lblCountdown;
        private System.Windows.Forms.Label lblRealtimeCount;
        private System.Windows.Forms.TextBox txtCaptureStatus;
        private System.Windows.Forms.TextBox txtCountdown;
        private System.Windows.Forms.TextBox txtRealtimeCount;
    }
}
