namespace AutoCaT.UI.TopArea.Controls
{
    partial class UcPowerRealtime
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
            this.lblPowerStatus = new System.Windows.Forms.Label();
            this.lblVoltage = new System.Windows.Forms.Label();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.txtPowerStatus = new System.Windows.Forms.TextBox();
            this.txtVoltage = new System.Windows.Forms.TextBox();
            this.txtCurrent = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblPowerStatus
            // 
            this.lblPowerStatus.AutoSize = true;
            this.lblPowerStatus.Location = new System.Drawing.Point(8, 10);
            this.lblPowerStatus.Name = "lblPowerStatus";
            this.lblPowerStatus.Size = new System.Drawing.Size(67, 15);
            this.lblPowerStatus.TabIndex = 0;
            this.lblPowerStatus.Text = "电源状态";
            // 
            // lblVoltage
            // 
            this.lblVoltage.AutoSize = true;
            this.lblVoltage.Location = new System.Drawing.Point(8, 40);
            this.lblVoltage.Name = "lblVoltage";
            this.lblVoltage.Size = new System.Drawing.Size(37, 15);
            this.lblVoltage.TabIndex = 1;
            this.lblVoltage.Text = "电压";
            // 
            // lblCurrent
            // 
            this.lblCurrent.AutoSize = true;
            this.lblCurrent.Location = new System.Drawing.Point(8, 70);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(37, 15);
            this.lblCurrent.TabIndex = 2;
            this.lblCurrent.Text = "电流";
            // 
            // txtPowerStatus
            // 
            this.txtPowerStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPowerStatus.Location = new System.Drawing.Point(82, 7);
            this.txtPowerStatus.Name = "txtPowerStatus";
            this.txtPowerStatus.ReadOnly = true;
            this.txtPowerStatus.Size = new System.Drawing.Size(157, 25);
            this.txtPowerStatus.TabIndex = 3;
            // 
            // txtVoltage
            // 
            this.txtVoltage.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtVoltage.Location = new System.Drawing.Point(82, 37);
            this.txtVoltage.Name = "txtVoltage";
            this.txtVoltage.ReadOnly = true;
            this.txtVoltage.Size = new System.Drawing.Size(157, 25);
            this.txtVoltage.TabIndex = 4;
            // 
            // txtCurrent
            // 
            this.txtCurrent.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCurrent.Location = new System.Drawing.Point(82, 67);
            this.txtCurrent.Name = "txtCurrent";
            this.txtCurrent.ReadOnly = true;
            this.txtCurrent.Size = new System.Drawing.Size(157, 25);
            this.txtCurrent.TabIndex = 5;
            // 
            // UcPowerRealtime
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtCurrent);
            this.Controls.Add(this.txtVoltage);
            this.Controls.Add(this.txtPowerStatus);
            this.Controls.Add(this.lblCurrent);
            this.Controls.Add(this.lblVoltage);
            this.Controls.Add(this.lblPowerStatus);
            this.Name = "UcPowerRealtime";
            this.Size = new System.Drawing.Size(247, 100);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblPowerStatus;
        private System.Windows.Forms.Label lblVoltage;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.TextBox txtPowerStatus;
        private System.Windows.Forms.TextBox txtVoltage;
        private System.Windows.Forms.TextBox txtCurrent;
    }
}
