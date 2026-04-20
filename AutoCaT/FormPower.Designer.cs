namespace AutoCaT
{
    partial class FormPower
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
            this.lblStatusTitle = new System.Windows.Forms.Label();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.btnPowerOn = new System.Windows.Forms.Button();
            this.btnPowerOff = new System.Windows.Forms.Button();
            this.lblVoltage = new System.Windows.Forms.Label();
            this.txtVoltage = new System.Windows.Forms.TextBox();
            this.btnSetVoltageAll = new System.Windows.Forms.Button();
            this.lblChannel = new System.Windows.Forms.Label();
            this.txtChannel = new System.Windows.Forms.TextBox();
            this.btnSetVoltageByChannel = new System.Windows.Forms.Button();
            this.btnReadVoltage = new System.Windows.Forms.Button();
            this.txtReadVoltage = new System.Windows.Forms.TextBox();
            this.btnReadCurrent = new System.Windows.Forms.Button();
            this.txtReadCurrent = new System.Windows.Forms.TextBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblStatusTitle
            // 
            this.lblStatusTitle.AutoSize = true;
            this.lblStatusTitle.Location = new System.Drawing.Point(18, 16);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Size = new System.Drawing.Size(67, 15);
            this.lblStatusTitle.TabIndex = 0;
            this.lblStatusTitle.Text = "连接状态";
            // 
            // txtStatus
            // 
            this.txtStatus.Location = new System.Drawing.Point(99, 12);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.Size = new System.Drawing.Size(311, 25);
            this.txtStatus.TabIndex = 1;
            // 
            // btnPowerOn
            // 
            this.btnPowerOn.Location = new System.Drawing.Point(21, 52);
            this.btnPowerOn.Name = "btnPowerOn";
            this.btnPowerOn.Size = new System.Drawing.Size(185, 30);
            this.btnPowerOn.TabIndex = 2;
            this.btnPowerOn.Text = "开启电源";
            this.btnPowerOn.UseVisualStyleBackColor = true;
            this.btnPowerOn.Click += new System.EventHandler(this.btnPowerOn_Click);
            // 
            // btnPowerOff
            // 
            this.btnPowerOff.Location = new System.Drawing.Point(225, 52);
            this.btnPowerOff.Name = "btnPowerOff";
            this.btnPowerOff.Size = new System.Drawing.Size(185, 30);
            this.btnPowerOff.TabIndex = 3;
            this.btnPowerOff.Text = "关闭电源";
            this.btnPowerOff.UseVisualStyleBackColor = true;
            this.btnPowerOff.Click += new System.EventHandler(this.btnPowerOff_Click);
            // 
            // lblVoltage
            // 
            this.lblVoltage.AutoSize = true;
            this.lblVoltage.Location = new System.Drawing.Point(18, 101);
            this.lblVoltage.Name = "lblVoltage";
            this.lblVoltage.Size = new System.Drawing.Size(67, 15);
            this.lblVoltage.TabIndex = 4;
            this.lblVoltage.Text = "目标电压";
            // 
            // txtVoltage
            // 
            this.txtVoltage.Location = new System.Drawing.Point(99, 97);
            this.txtVoltage.Name = "txtVoltage";
            this.txtVoltage.Size = new System.Drawing.Size(90, 25);
            this.txtVoltage.TabIndex = 5;
            this.txtVoltage.Text = "12.0";
            // 
            // btnSetVoltageAll
            // 
            this.btnSetVoltageAll.Location = new System.Drawing.Point(204, 95);
            this.btnSetVoltageAll.Name = "btnSetVoltageAll";
            this.btnSetVoltageAll.Size = new System.Drawing.Size(206, 28);
            this.btnSetVoltageAll.TabIndex = 6;
            this.btnSetVoltageAll.Text = "设置全部通道电压";
            this.btnSetVoltageAll.UseVisualStyleBackColor = true;
            this.btnSetVoltageAll.Click += new System.EventHandler(this.btnSetVoltageAll_Click);
            // 
            // lblChannel
            // 
            this.lblChannel.AutoSize = true;
            this.lblChannel.Location = new System.Drawing.Point(18, 141);
            this.lblChannel.Name = "lblChannel";
            this.lblChannel.Size = new System.Drawing.Size(52, 15);
            this.lblChannel.TabIndex = 7;
            this.lblChannel.Text = "通道号";
            // 
            // txtChannel
            // 
            this.txtChannel.Location = new System.Drawing.Point(99, 137);
            this.txtChannel.Name = "txtChannel";
            this.txtChannel.Size = new System.Drawing.Size(90, 25);
            this.txtChannel.TabIndex = 8;
            this.txtChannel.Text = "1";
            // 
            // btnSetVoltageByChannel
            // 
            this.btnSetVoltageByChannel.Location = new System.Drawing.Point(204, 135);
            this.btnSetVoltageByChannel.Name = "btnSetVoltageByChannel";
            this.btnSetVoltageByChannel.Size = new System.Drawing.Size(206, 28);
            this.btnSetVoltageByChannel.TabIndex = 9;
            this.btnSetVoltageByChannel.Text = "设置指定通道电压";
            this.btnSetVoltageByChannel.UseVisualStyleBackColor = true;
            this.btnSetVoltageByChannel.Click += new System.EventHandler(this.btnSetVoltageByChannel_Click);
            // 
            // btnReadVoltage
            // 
            this.btnReadVoltage.Location = new System.Drawing.Point(21, 183);
            this.btnReadVoltage.Name = "btnReadVoltage";
            this.btnReadVoltage.Size = new System.Drawing.Size(168, 28);
            this.btnReadVoltage.TabIndex = 10;
            this.btnReadVoltage.Text = "读取电压";
            this.btnReadVoltage.UseVisualStyleBackColor = true;
            this.btnReadVoltage.Click += new System.EventHandler(this.btnReadVoltage_Click);
            // 
            // txtReadVoltage
            // 
            this.txtReadVoltage.Location = new System.Drawing.Point(204, 185);
            this.txtReadVoltage.Name = "txtReadVoltage";
            this.txtReadVoltage.ReadOnly = true;
            this.txtReadVoltage.Size = new System.Drawing.Size(206, 25);
            this.txtReadVoltage.TabIndex = 11;
            // 
            // btnReadCurrent
            // 
            this.btnReadCurrent.Location = new System.Drawing.Point(21, 224);
            this.btnReadCurrent.Name = "btnReadCurrent";
            this.btnReadCurrent.Size = new System.Drawing.Size(168, 28);
            this.btnReadCurrent.TabIndex = 12;
            this.btnReadCurrent.Text = "读取电流";
            this.btnReadCurrent.UseVisualStyleBackColor = true;
            this.btnReadCurrent.Click += new System.EventHandler(this.btnReadCurrent_Click);
            // 
            // txtReadCurrent
            // 
            this.txtReadCurrent.Location = new System.Drawing.Point(204, 226);
            this.txtReadCurrent.Name = "txtReadCurrent";
            this.txtReadCurrent.ReadOnly = true;
            this.txtReadCurrent.Size = new System.Drawing.Size(206, 25);
            this.txtReadCurrent.TabIndex = 13;
            // 
            // lblMessage
            // 
            this.lblMessage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMessage.Location = new System.Drawing.Point(21, 267);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(389, 55);
            this.lblMessage.TabIndex = 14;
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FormPowerControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(432, 338);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.txtReadCurrent);
            this.Controls.Add(this.btnReadCurrent);
            this.Controls.Add(this.txtReadVoltage);
            this.Controls.Add(this.btnReadVoltage);
            this.Controls.Add(this.btnSetVoltageByChannel);
            this.Controls.Add(this.txtChannel);
            this.Controls.Add(this.lblChannel);
            this.Controls.Add(this.btnSetVoltageAll);
            this.Controls.Add(this.txtVoltage);
            this.Controls.Add(this.lblVoltage);
            this.Controls.Add(this.btnPowerOff);
            this.Controls.Add(this.btnPowerOn);
            this.Controls.Add(this.txtStatus);
            this.Controls.Add(this.lblStatusTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormPowerControl";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "电源控制";
            this.Load += new System.EventHandler(this.FormPowerControl_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblStatusTitle;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.Button btnPowerOn;
        private System.Windows.Forms.Button btnPowerOff;
        private System.Windows.Forms.Label lblVoltage;
        private System.Windows.Forms.TextBox txtVoltage;
        private System.Windows.Forms.Button btnSetVoltageAll;
        private System.Windows.Forms.Label lblChannel;
        private System.Windows.Forms.TextBox txtChannel;
        private System.Windows.Forms.Button btnSetVoltageByChannel;
        private System.Windows.Forms.Button btnReadVoltage;
        private System.Windows.Forms.TextBox txtReadVoltage;
        private System.Windows.Forms.Button btnReadCurrent;
        private System.Windows.Forms.TextBox txtReadCurrent;
        private System.Windows.Forms.Label lblMessage;
    }
}
