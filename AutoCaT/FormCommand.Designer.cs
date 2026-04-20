namespace AutoCaT
{
    partial class FormCommand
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
            this.btn_SwitchFrame = new System.Windows.Forms.Button();
            this.btn_SaveConfig = new System.Windows.Forms.Button();
            this.btn_ReadSn = new System.Windows.Forms.Button();
            this.cob_Protocol = new System.Windows.Forms.ComboBox();
            this.cob_Transport = new System.Windows.Forms.ComboBox();
            this.txt_Log = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.labelTransport = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn_SwitchFrame
            // 
            this.btn_SwitchFrame.Location = new System.Drawing.Point(150, 24);
            this.btn_SwitchFrame.Name = "btn_SwitchFrame";
            this.btn_SwitchFrame.Size = new System.Drawing.Size(120, 32);
            this.btn_SwitchFrame.TabIndex = 8;
            this.btn_SwitchFrame.Text = "批量切帧";
            this.btn_SwitchFrame.UseVisualStyleBackColor = true;
            this.btn_SwitchFrame.Click += new System.EventHandler(this.btnSwitchFrame_Click);
            // 
            // btn_SaveConfig
            // 
            this.btn_SaveConfig.Location = new System.Drawing.Point(301, 24);
            this.btn_SaveConfig.Name = "btn_SaveConfig";
            this.btn_SaveConfig.Size = new System.Drawing.Size(120, 32);
            this.btn_SaveConfig.TabIndex = 7;
            this.btn_SaveConfig.Text = "批量保存配置";
            this.btn_SaveConfig.UseVisualStyleBackColor = true;
            this.btn_SaveConfig.Click += new System.EventHandler(this.btnSaveConfig_Click);
            // 
            // btn_ReadSn
            // 
            this.btn_ReadSn.Location = new System.Drawing.Point(6, 24);
            this.btn_ReadSn.Name = "btn_ReadSn";
            this.btn_ReadSn.Size = new System.Drawing.Size(120, 32);
            this.btn_ReadSn.TabIndex = 6;
            this.btn_ReadSn.Text = "批量读SN";
            this.btn_ReadSn.UseVisualStyleBackColor = true;
            this.btn_ReadSn.Click += new System.EventHandler(this.btnReadSn_Click);
            // 
            // cob_Protocol
            // 
            this.cob_Protocol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cob_Protocol.FormattingEnabled = true;
            this.cob_Protocol.Location = new System.Drawing.Point(34, 33);
            this.cob_Protocol.Name = "cob_Protocol";
            this.cob_Protocol.Size = new System.Drawing.Size(120, 23);
            this.cob_Protocol.TabIndex = 1;
            // 
            // cob_Transport
            // 
            this.cob_Transport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cob_Transport.FormattingEnabled = true;
            this.cob_Transport.Location = new System.Drawing.Point(34, 90);
            this.cob_Transport.Name = "cob_Transport";
            this.cob_Transport.Size = new System.Drawing.Size(120, 23);
            this.cob_Transport.TabIndex = 2;
            // 
            // txt_Log
            // 
            this.txt_Log.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_Log.Location = new System.Drawing.Point(19, 246);
            this.txt_Log.Multiline = true;
            this.txt_Log.Name = "txt_Log";
            this.txt_Log.ReadOnly = true;
            this.txt_Log.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txt_Log.Size = new System.Drawing.Size(449, 185);
            this.txt_Log.TabIndex = 9;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cob_Protocol);
            this.groupBox1.Controls.Add(this.cob_Transport);
            this.groupBox1.Controls.Add(this.labelTransport);
            this.groupBox1.Location = new System.Drawing.Point(19, 17);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(205, 129);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "产品协议";
            // 
            // labelTransport
            // 
            this.labelTransport.AutoSize = true;
            this.labelTransport.Location = new System.Drawing.Point(31, 70);
            this.labelTransport.Name = "labelTransport";
            this.labelTransport.Size = new System.Drawing.Size(67, 15);
            this.labelTransport.TabIndex = 3;
            this.labelTransport.Text = "通信方式";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btn_ReadSn);
            this.groupBox2.Controls.Add(this.btn_SaveConfig);
            this.groupBox2.Controls.Add(this.btn_SwitchFrame);
            this.groupBox2.Location = new System.Drawing.Point(19, 152);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(449, 129);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "产品命令";
            // 
            // FormCommand
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(478, 450);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.txt_Log);
            this.Name = "FormCommand";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "产品批量命令";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn_SwitchFrame;
        private System.Windows.Forms.Button btn_SaveConfig;
        private System.Windows.Forms.Button btn_ReadSn;
        private System.Windows.Forms.ComboBox cob_Protocol;
        private System.Windows.Forms.TextBox txt_Log;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox cob_Transport;
        private System.Windows.Forms.Label labelTransport;
    }
}
