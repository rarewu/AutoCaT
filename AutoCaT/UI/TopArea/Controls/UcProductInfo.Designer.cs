namespace AutoCaT.UI.TopArea.Controls
{
    partial class UcProductInfo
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
            this.lblProductModel = new System.Windows.Forms.Label();
            this.lblProductStatus = new System.Windows.Forms.Label();
            this.lblRealtimeCount = new System.Windows.Forms.Label();
            this.txtProductModel = new System.Windows.Forms.TextBox();
            this.txtProductStatus = new System.Windows.Forms.TextBox();
            this.txtRealtimeCount = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // lblProductModel
            // 
            this.lblProductModel.AutoSize = true;
            this.lblProductModel.Location = new System.Drawing.Point(8, 10);
            this.lblProductModel.Name = "lblProductModel";
            this.lblProductModel.Size = new System.Drawing.Size(37, 15);
            this.lblProductModel.TabIndex = 0;
            this.lblProductModel.Text = "型号";
            // 
            // lblProductStatus
            // 
            this.lblProductStatus.AutoSize = true;
            this.lblProductStatus.Location = new System.Drawing.Point(8, 40);
            this.lblProductStatus.Name = "lblProductStatus";
            this.lblProductStatus.Size = new System.Drawing.Size(67, 15);
            this.lblProductStatus.TabIndex = 1;
            this.lblProductStatus.Text = "产品状态";
            // 
            // lblRealtimeCount
            // 
            this.lblRealtimeCount.AutoSize = true;
            this.lblRealtimeCount.Location = new System.Drawing.Point(8, 70);
            this.lblRealtimeCount.Name = "lblRealtimeCount";
            this.lblRealtimeCount.Size = new System.Drawing.Size(67, 15);
            this.lblRealtimeCount.TabIndex = 2;
            this.lblRealtimeCount.Text = "实时条数";
            // 
            // txtProductModel
            // 
            this.txtProductModel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProductModel.Location = new System.Drawing.Point(82, 7);
            this.txtProductModel.Name = "txtProductModel";
            this.txtProductModel.ReadOnly = true;
            this.txtProductModel.Size = new System.Drawing.Size(157, 25);
            this.txtProductModel.TabIndex = 3;
            // 
            // txtProductStatus
            // 
            this.txtProductStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtProductStatus.Location = new System.Drawing.Point(82, 37);
            this.txtProductStatus.Name = "txtProductStatus";
            this.txtProductStatus.ReadOnly = true;
            this.txtProductStatus.Size = new System.Drawing.Size(157, 25);
            this.txtProductStatus.TabIndex = 4;
            // 
            // txtRealtimeCount
            // 
            this.txtRealtimeCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRealtimeCount.Location = new System.Drawing.Point(82, 67);
            this.txtRealtimeCount.Name = "txtRealtimeCount";
            this.txtRealtimeCount.ReadOnly = true;
            this.txtRealtimeCount.Size = new System.Drawing.Size(157, 25);
            this.txtRealtimeCount.TabIndex = 5;
            // 
            // UcProductInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtRealtimeCount);
            this.Controls.Add(this.txtProductStatus);
            this.Controls.Add(this.txtProductModel);
            this.Controls.Add(this.lblRealtimeCount);
            this.Controls.Add(this.lblProductStatus);
            this.Controls.Add(this.lblProductModel);
            this.Name = "UcProductInfo";
            this.Size = new System.Drawing.Size(247, 100);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblProductModel;
        private System.Windows.Forms.Label lblProductStatus;
        private System.Windows.Forms.Label lblRealtimeCount;
        private System.Windows.Forms.TextBox txtProductModel;
        private System.Windows.Forms.TextBox txtProductStatus;
        private System.Windows.Forms.TextBox txtRealtimeCount;
    }
}
