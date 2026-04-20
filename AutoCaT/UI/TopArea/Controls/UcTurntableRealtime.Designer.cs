namespace AutoCaT.UI.TopArea.Controls
{
    partial class UcTurntableRealtime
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
            this.lblTurntableConnected = new System.Windows.Forms.Label();
            this.lblOuterFrameSpeed = new System.Windows.Forms.Label();
            this.lblOuterFramePosition = new System.Windows.Forms.Label();
            this.lblInnerFrameSpeed = new System.Windows.Forms.Label();
            this.lblInnerFramePosition = new System.Windows.Forms.Label();
            this.txtTurntableConnected = new System.Windows.Forms.TextBox();
            this.txtOuterFrameSpeed = new System.Windows.Forms.TextBox();
            this.txtOuterFramePosition = new System.Windows.Forms.TextBox();
            this.txtInnerFrameSpeed = new System.Windows.Forms.TextBox();
            this.txtInnerFramePosition = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblTurntableConnected
            // 
            this.lblTurntableConnected.AutoSize = true;
            this.lblTurntableConnected.Location = new System.Drawing.Point(8, 10);
            this.lblTurntableConnected.Name = "lblTurntableConnected";
            this.lblTurntableConnected.Size = new System.Drawing.Size(67, 15);
            this.lblTurntableConnected.TabIndex = 0;
            this.lblTurntableConnected.Text = "转台连接";
            // 
            // lblOuterFrameSpeed
            // 
            this.lblOuterFrameSpeed.AutoSize = true;
            this.lblOuterFrameSpeed.Location = new System.Drawing.Point(8, 42);
            this.lblOuterFrameSpeed.Name = "lblOuterFrameSpeed";
            this.lblOuterFrameSpeed.Size = new System.Drawing.Size(67, 15);
            this.lblOuterFrameSpeed.TabIndex = 1;
            this.lblOuterFrameSpeed.Text = "外框速度";
            // 
            // lblOuterFramePosition
            // 
            this.lblOuterFramePosition.AutoSize = true;
            this.lblOuterFramePosition.Location = new System.Drawing.Point(128, 42);
            this.lblOuterFramePosition.Name = "lblOuterFramePosition";
            this.lblOuterFramePosition.Size = new System.Drawing.Size(67, 15);
            this.lblOuterFramePosition.TabIndex = 2;
            this.lblOuterFramePosition.Text = "外框位置";
            // 
            // lblInnerFrameSpeed
            // 
            this.lblInnerFrameSpeed.AutoSize = true;
            this.lblInnerFrameSpeed.Location = new System.Drawing.Point(8, 72);
            this.lblInnerFrameSpeed.Name = "lblInnerFrameSpeed";
            this.lblInnerFrameSpeed.Size = new System.Drawing.Size(67, 15);
            this.lblInnerFrameSpeed.TabIndex = 3;
            this.lblInnerFrameSpeed.Text = "内框速度";
            // 
            // lblInnerFramePosition
            // 
            this.lblInnerFramePosition.AutoSize = true;
            this.lblInnerFramePosition.Location = new System.Drawing.Point(128, 72);
            this.lblInnerFramePosition.Name = "lblInnerFramePosition";
            this.lblInnerFramePosition.Size = new System.Drawing.Size(67, 15);
            this.lblInnerFramePosition.TabIndex = 4;
            this.lblInnerFramePosition.Text = "内框位置";
            // 
            // txtTurntableConnected
            // 
            this.txtTurntableConnected.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTurntableConnected.Location = new System.Drawing.Point(82, 7);
            this.txtTurntableConnected.Name = "txtTurntableConnected";
            this.txtTurntableConnected.ReadOnly = true;
            this.txtTurntableConnected.Size = new System.Drawing.Size(157, 25);
            this.txtTurntableConnected.TabIndex = 5;
            // 
            // txtOuterFrameSpeed
            // 
            this.txtOuterFrameSpeed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtOuterFrameSpeed.Location = new System.Drawing.Point(82, 39);
            this.txtOuterFrameSpeed.Name = "txtOuterFrameSpeed";
            this.txtOuterFrameSpeed.ReadOnly = true;
            this.txtOuterFrameSpeed.Size = new System.Drawing.Size(40, 25);
            this.txtOuterFrameSpeed.TabIndex = 6;
            // 
            // txtOuterFramePosition
            // 
            this.txtOuterFramePosition.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtOuterFramePosition.Location = new System.Drawing.Point(202, 39);
            this.txtOuterFramePosition.Name = "txtOuterFramePosition";
            this.txtOuterFramePosition.ReadOnly = true;
            this.txtOuterFramePosition.Size = new System.Drawing.Size(37, 25);
            this.txtOuterFramePosition.TabIndex = 7;
            // 
            // txtInnerFrameSpeed
            // 
            this.txtInnerFrameSpeed.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtInnerFrameSpeed.Location = new System.Drawing.Point(82, 69);
            this.txtInnerFrameSpeed.Name = "txtInnerFrameSpeed";
            this.txtInnerFrameSpeed.ReadOnly = true;
            this.txtInnerFrameSpeed.Size = new System.Drawing.Size(40, 25);
            this.txtInnerFrameSpeed.TabIndex = 8;
            // 
            // txtInnerFramePosition
            // 
            this.txtInnerFramePosition.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.txtInnerFramePosition.Location = new System.Drawing.Point(202, 69);
            this.txtInnerFramePosition.Name = "txtInnerFramePosition";
            this.txtInnerFramePosition.ReadOnly = true;
            this.txtInnerFramePosition.Size = new System.Drawing.Size(37, 25);
            this.txtInnerFramePosition.TabIndex = 9;
            // 
            // UcTurntableRealtime
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtInnerFramePosition);
            this.Controls.Add(this.txtInnerFrameSpeed);
            this.Controls.Add(this.txtOuterFramePosition);
            this.Controls.Add(this.txtOuterFrameSpeed);
            this.Controls.Add(this.txtTurntableConnected);
            this.Controls.Add(this.lblInnerFramePosition);
            this.Controls.Add(this.lblInnerFrameSpeed);
            this.Controls.Add(this.lblOuterFramePosition);
            this.Controls.Add(this.lblOuterFrameSpeed);
            this.Controls.Add(this.lblTurntableConnected);
            this.Name = "UcTurntableRealtime";
            this.Size = new System.Drawing.Size(247, 100);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblTurntableConnected;
        private System.Windows.Forms.Label lblOuterFrameSpeed;
        private System.Windows.Forms.Label lblOuterFramePosition;
        private System.Windows.Forms.Label lblInnerFrameSpeed;
        private System.Windows.Forms.Label lblInnerFramePosition;
        private System.Windows.Forms.TextBox txtTurntableConnected;
        private System.Windows.Forms.TextBox txtOuterFrameSpeed;
        private System.Windows.Forms.TextBox txtOuterFramePosition;
        private System.Windows.Forms.TextBox txtInnerFrameSpeed;
        private System.Windows.Forms.TextBox txtInnerFramePosition;
    }
}
