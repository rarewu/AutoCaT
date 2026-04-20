namespace AutoCaT.UI.TopArea.Controls
{
    partial class UcProcessInfo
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
            this.lblProcessName = new System.Windows.Forms.Label();
            this.lblOperator = new System.Windows.Forms.Label();
            this.lblCaptureStatus = new System.Windows.Forms.Label();
            this.txtProcessName = new System.Windows.Forms.TextBox();
            this.txtOperator = new System.Windows.Forms.TextBox();
            this.txtCaptureStatus = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblProcessName
            // 
            this.lblProcessName.AutoSize = true;
            this.lblProcessName.Location = new System.Drawing.Point(8, 10);
            this.lblProcessName.Name = "lblProcessName";
            this.lblProcessName.Size = new System.Drawing.Size(67, 15);
            this.lblProcessName.TabIndex = 0;
            this.lblProcessName.Text = "工序名称";
            // 
            // lblOperator
            // 
            this.lblOperator.AutoSize = true;
            this.lblOperator.Location = new System.Drawing.Point(8, 40);
            this.lblOperator.Name = "lblOperator";
            this.lblOperator.Size = new System.Drawing.Size(52, 15);
            this.lblOperator.TabIndex = 1;
            this.lblOperator.Text = "操作员";
            // 
            // lblCaptureStatus
            // 
            this.lblCaptureStatus.AutoSize = true;
            this.lblCaptureStatus.Location = new System.Drawing.Point(8, 70);
            this.lblCaptureStatus.Name = "lblCaptureStatus";
            this.lblCaptureStatus.Size = new System.Drawing.Size(52, 15);
            this.lblCaptureStatus.TabIndex = 2;
            this.lblCaptureStatus.Text = "采集态";
            // 
            // txtProcessName
            // 
            this.txtProcessName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProcessName.Location = new System.Drawing.Point(82, 7);
            this.txtProcessName.Name = "txtProcessName";
            this.txtProcessName.ReadOnly = true;
            this.txtProcessName.Size = new System.Drawing.Size(157, 25);
            this.txtProcessName.TabIndex = 3;
            // 
            // txtOperator
            // 
            this.txtOperator.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtOperator.Location = new System.Drawing.Point(82, 37);
            this.txtOperator.Name = "txtOperator";
            this.txtOperator.ReadOnly = true;
            this.txtOperator.Size = new System.Drawing.Size(157, 25);
            this.txtOperator.TabIndex = 4;
            // 
            // txtCaptureStatus
            // 
            this.txtCaptureStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCaptureStatus.Location = new System.Drawing.Point(82, 67);
            this.txtCaptureStatus.Name = "txtCaptureStatus";
            this.txtCaptureStatus.ReadOnly = true;
            this.txtCaptureStatus.Size = new System.Drawing.Size(157, 25);
            this.txtCaptureStatus.TabIndex = 5;
            // 
            // UcProcessInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtCaptureStatus);
            this.Controls.Add(this.txtOperator);
            this.Controls.Add(this.txtProcessName);
            this.Controls.Add(this.lblCaptureStatus);
            this.Controls.Add(this.lblOperator);
            this.Controls.Add(this.lblProcessName);
            this.Name = "UcProcessInfo";
            this.Size = new System.Drawing.Size(247, 100);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblProcessName;
        private System.Windows.Forms.Label lblOperator;
        private System.Windows.Forms.Label lblCaptureStatus;
        private System.Windows.Forms.TextBox txtProcessName;
        private System.Windows.Forms.TextBox txtOperator;
        private System.Windows.Forms.TextBox txtCaptureStatus;
    }
}
