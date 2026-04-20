namespace AutoCaT
{
    partial class FormTurntable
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.cbx_TurntablePort = new System.Windows.Forms.ComboBox();
            this.cob_TurntableType = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.gp21 = new System.Windows.Forms.GroupBox();
            this.txbOuterVelocity = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txbInnerVelocity = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txbOuterPos = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txbInnerPos = new System.Windows.Forms.TextBox();
            this.lbl_InnerPos = new System.Windows.Forms.Label();
            this.label106 = new System.Windows.Forms.Label();
            this.btn_OutException = new System.Windows.Forms.Button();
            this.btn_InnerException = new System.Windows.Forms.Button();
            this.label105 = new System.Windows.Forms.Label();
            this.btn_OutInplace = new System.Windows.Forms.Button();
            this.btn_InnerInplace = new System.Windows.Forms.Button();
            this.sysState = new System.Windows.Forms.Button();
            this.label104 = new System.Windows.Forms.Label();
            this.label103 = new System.Windows.Forms.Label();
            this.btn_InnerMoving = new System.Windows.Forms.Button();
            this.btn_OutMoving = new System.Windows.Forms.Button();
            this.btn_OutReady = new System.Windows.Forms.Button();
            this.label12t = new System.Windows.Forms.Label();
            this.btn_InnerPwr = new System.Windows.Forms.Button();
            this.btn_InnerEnable = new System.Windows.Forms.Button();
            this.btn_OutEnable = new System.Windows.Forms.Button();
            this.label11t = new System.Windows.Forms.Label();
            this.label10t = new System.Windows.Forms.Label();
            this.label13t = new System.Windows.Forms.Label();
            this.btn_InnerLock = new System.Windows.Forms.Button();
            this.btn_OutPwr = new System.Windows.Forms.Button();
            this.btn_InnerReady = new System.Windows.Forms.Button();
            this.label14t = new System.Windows.Forms.Label();
            this.btn_OuterLock = new System.Windows.Forms.Button();
            this.label15t = new System.Windows.Forms.Label();
            this.btn_ConnectTurntable = new System.Windows.Forms.Button();
            this.uiTimer = new System.Windows.Forms.Timer(this.components);
            this.gp21.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(29, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "转台串口";
            // 
            // cbx_TurntablePort
            // 
            this.cbx_TurntablePort.FormattingEnabled = true;
            this.cbx_TurntablePort.Location = new System.Drawing.Point(105, 14);
            this.cbx_TurntablePort.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbx_TurntablePort.Name = "cbx_TurntablePort";
            this.cbx_TurntablePort.Size = new System.Drawing.Size(121, 23);
            this.cbx_TurntablePort.TabIndex = 4;
            // 
            // cob_TurntableType
            // 
            this.cob_TurntableType.FormattingEnabled = true;
            this.cob_TurntableType.Location = new System.Drawing.Point(105, 69);
            this.cob_TurntableType.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cob_TurntableType.Name = "cob_TurntableType";
            this.cob_TurntableType.Size = new System.Drawing.Size(121, 23);
            this.cob_TurntableType.TabIndex = 11;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(29, 72);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 15);
            this.label5.TabIndex = 12;
            this.label5.Text = "转台型号";
            // 
            // gp21
            // 
            this.gp21.Controls.Add(this.txbOuterVelocity);
            this.gp21.Controls.Add(this.label7);
            this.gp21.Controls.Add(this.txbInnerVelocity);
            this.gp21.Controls.Add(this.label8);
            this.gp21.Controls.Add(this.txbOuterPos);
            this.gp21.Controls.Add(this.label6);
            this.gp21.Controls.Add(this.txbInnerPos);
            this.gp21.Controls.Add(this.lbl_InnerPos);
            this.gp21.Controls.Add(this.label106);
            this.gp21.Controls.Add(this.btn_OutException);
            this.gp21.Controls.Add(this.btn_InnerException);
            this.gp21.Controls.Add(this.label105);
            this.gp21.Controls.Add(this.btn_OutInplace);
            this.gp21.Controls.Add(this.btn_InnerInplace);
            this.gp21.Controls.Add(this.sysState);
            this.gp21.Controls.Add(this.label104);
            this.gp21.Controls.Add(this.label103);
            this.gp21.Controls.Add(this.btn_InnerMoving);
            this.gp21.Controls.Add(this.btn_OutMoving);
            this.gp21.Controls.Add(this.btn_OutReady);
            this.gp21.Controls.Add(this.label12t);
            this.gp21.Controls.Add(this.btn_InnerPwr);
            this.gp21.Controls.Add(this.btn_InnerEnable);
            this.gp21.Controls.Add(this.btn_OutEnable);
            this.gp21.Controls.Add(this.label11t);
            this.gp21.Controls.Add(this.label10t);
            this.gp21.Controls.Add(this.label13t);
            this.gp21.Controls.Add(this.btn_InnerLock);
            this.gp21.Controls.Add(this.btn_OutPwr);
            this.gp21.Controls.Add(this.btn_InnerReady);
            this.gp21.Controls.Add(this.label14t);
            this.gp21.Controls.Add(this.btn_OuterLock);
            this.gp21.Controls.Add(this.label15t);
            this.gp21.Location = new System.Drawing.Point(17, 104);
            this.gp21.Margin = new System.Windows.Forms.Padding(5);
            this.gp21.Name = "gp21";
            this.gp21.Padding = new System.Windows.Forms.Padding(5);
            this.gp21.Size = new System.Drawing.Size(621, 271);
            this.gp21.TabIndex = 112;
            this.gp21.TabStop = false;
            this.gp21.Text = "转台状态栏";
            this.gp21.Enter += new System.EventHandler(this.gp21_Enter);
            // 
            // txbOuterVelocity
            // 
            this.txbOuterVelocity.Location = new System.Drawing.Point(528, 173);
            this.txbOuterVelocity.Name = "txbOuterVelocity";
            this.txbOuterVelocity.Size = new System.Drawing.Size(83, 25);
            this.txbOuterVelocity.TabIndex = 36;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(455, 176);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(67, 15);
            this.label7.TabIndex = 35;
            this.label7.Text = "外轴速度";
            // 
            // txbInnerVelocity
            // 
            this.txbInnerVelocity.Location = new System.Drawing.Point(529, 126);
            this.txbInnerVelocity.Name = "txbInnerVelocity";
            this.txbInnerVelocity.Size = new System.Drawing.Size(83, 25);
            this.txbInnerVelocity.TabIndex = 34;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(455, 128);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(67, 15);
            this.label8.TabIndex = 33;
            this.label8.Text = "内轴速度";
            // 
            // txbOuterPos
            // 
            this.txbOuterPos.Location = new System.Drawing.Point(529, 74);
            this.txbOuterPos.Name = "txbOuterPos";
            this.txbOuterPos.Size = new System.Drawing.Size(83, 25);
            this.txbOuterPos.TabIndex = 32;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(456, 77);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 15);
            this.label6.TabIndex = 31;
            this.label6.Text = "外轴位置";
            // 
            // txbInnerPos
            // 
            this.txbInnerPos.Location = new System.Drawing.Point(530, 27);
            this.txbInnerPos.Name = "txbInnerPos";
            this.txbInnerPos.Size = new System.Drawing.Size(83, 25);
            this.txbInnerPos.TabIndex = 30;
            // 
            // lbl_InnerPos
            // 
            this.lbl_InnerPos.AutoSize = true;
            this.lbl_InnerPos.Location = new System.Drawing.Point(456, 29);
            this.lbl_InnerPos.Name = "lbl_InnerPos";
            this.lbl_InnerPos.Size = new System.Drawing.Size(67, 15);
            this.lbl_InnerPos.TabIndex = 29;
            this.lbl_InnerPos.Text = "内轴位置";
            // 
            // label106
            // 
            this.label106.AutoSize = true;
            this.label106.Location = new System.Drawing.Point(213, 168);
            this.label106.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label106.Name = "label106";
            this.label106.Size = new System.Drawing.Size(47, 15);
            this.label106.TabIndex = 27;
            this.label106.Text = "Ready";
            // 
            // btn_OutException
            // 
            this.btn_OutException.Location = new System.Drawing.Point(395, 205);
            this.btn_OutException.Margin = new System.Windows.Forms.Padding(5);
            this.btn_OutException.Name = "btn_OutException";
            this.btn_OutException.Size = new System.Drawing.Size(37, 49);
            this.btn_OutException.TabIndex = 26;
            this.btn_OutException.UseVisualStyleBackColor = true;
            // 
            // btn_InnerException
            // 
            this.btn_InnerException.Location = new System.Drawing.Point(395, 102);
            this.btn_InnerException.Margin = new System.Windows.Forms.Padding(5);
            this.btn_InnerException.Name = "btn_InnerException";
            this.btn_InnerException.Size = new System.Drawing.Size(37, 49);
            this.btn_InnerException.TabIndex = 25;
            this.btn_InnerException.UseVisualStyleBackColor = true;
            // 
            // label105
            // 
            this.label105.AutoSize = true;
            this.label105.Location = new System.Drawing.Point(389, 168);
            this.label105.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label105.Name = "label105";
            this.label105.Size = new System.Drawing.Size(37, 15);
            this.label105.TabIndex = 24;
            this.label105.Text = "异常";
            // 
            // btn_OutInplace
            // 
            this.btn_OutInplace.Location = new System.Drawing.Point(336, 205);
            this.btn_OutInplace.Margin = new System.Windows.Forms.Padding(5);
            this.btn_OutInplace.Name = "btn_OutInplace";
            this.btn_OutInplace.Size = new System.Drawing.Size(37, 49);
            this.btn_OutInplace.TabIndex = 23;
            this.btn_OutInplace.UseVisualStyleBackColor = true;
            // 
            // btn_InnerInplace
            // 
            this.btn_InnerInplace.Location = new System.Drawing.Point(336, 102);
            this.btn_InnerInplace.Margin = new System.Windows.Forms.Padding(5);
            this.btn_InnerInplace.Name = "btn_InnerInplace";
            this.btn_InnerInplace.Size = new System.Drawing.Size(37, 49);
            this.btn_InnerInplace.TabIndex = 22;
            this.btn_InnerInplace.UseVisualStyleBackColor = true;
            // 
            // sysState
            // 
            this.sysState.Location = new System.Drawing.Point(43, 50);
            this.sysState.Margin = new System.Windows.Forms.Padding(5);
            this.sysState.Name = "sysState";
            this.sysState.Size = new System.Drawing.Size(389, 42);
            this.sysState.TabIndex = 21;
            this.sysState.UseVisualStyleBackColor = true;
            // 
            // label104
            // 
            this.label104.AutoSize = true;
            this.label104.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label104.Location = new System.Drawing.Point(175, 15);
            this.label104.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label104.Name = "label104";
            this.label104.Size = new System.Drawing.Size(109, 29);
            this.label104.TabIndex = 20;
            this.label104.Text = "系统状态";
            // 
            // label103
            // 
            this.label103.AutoSize = true;
            this.label103.Location = new System.Drawing.Point(275, 168);
            this.label103.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label103.Name = "label103";
            this.label103.Size = new System.Drawing.Size(37, 15);
            this.label103.TabIndex = 19;
            this.label103.Text = "运动";
            // 
            // btn_InnerMoving
            // 
            this.btn_InnerMoving.Location = new System.Drawing.Point(277, 102);
            this.btn_InnerMoving.Margin = new System.Windows.Forms.Padding(5);
            this.btn_InnerMoving.Name = "btn_InnerMoving";
            this.btn_InnerMoving.Size = new System.Drawing.Size(37, 49);
            this.btn_InnerMoving.TabIndex = 18;
            this.btn_InnerMoving.UseVisualStyleBackColor = true;
            // 
            // btn_OutMoving
            // 
            this.btn_OutMoving.Location = new System.Drawing.Point(277, 205);
            this.btn_OutMoving.Margin = new System.Windows.Forms.Padding(5);
            this.btn_OutMoving.Name = "btn_OutMoving";
            this.btn_OutMoving.Size = new System.Drawing.Size(37, 49);
            this.btn_OutMoving.TabIndex = 17;
            this.btn_OutMoving.UseVisualStyleBackColor = true;
            // 
            // btn_OutReady
            // 
            this.btn_OutReady.Location = new System.Drawing.Point(219, 205);
            this.btn_OutReady.Margin = new System.Windows.Forms.Padding(5);
            this.btn_OutReady.Name = "btn_OutReady";
            this.btn_OutReady.Size = new System.Drawing.Size(37, 49);
            this.btn_OutReady.TabIndex = 16;
            this.btn_OutReady.UseVisualStyleBackColor = true;
            // 
            // label12t
            // 
            this.label12t.AutoSize = true;
            this.label12t.Location = new System.Drawing.Point(97, 168);
            this.label12t.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label12t.Name = "label12t";
            this.label12t.Size = new System.Drawing.Size(37, 15);
            this.label12t.TabIndex = 1;
            this.label12t.Text = "上电";
            // 
            // btn_InnerPwr
            // 
            this.btn_InnerPwr.Location = new System.Drawing.Point(101, 102);
            this.btn_InnerPwr.Margin = new System.Windows.Forms.Padding(5);
            this.btn_InnerPwr.Name = "btn_InnerPwr";
            this.btn_InnerPwr.Size = new System.Drawing.Size(37, 49);
            this.btn_InnerPwr.TabIndex = 10;
            this.btn_InnerPwr.UseVisualStyleBackColor = true;
            // 
            // btn_InnerEnable
            // 
            this.btn_InnerEnable.Location = new System.Drawing.Point(160, 102);
            this.btn_InnerEnable.Margin = new System.Windows.Forms.Padding(5);
            this.btn_InnerEnable.Name = "btn_InnerEnable";
            this.btn_InnerEnable.Size = new System.Drawing.Size(37, 49);
            this.btn_InnerEnable.TabIndex = 11;
            this.btn_InnerEnable.UseVisualStyleBackColor = true;
            // 
            // btn_OutEnable
            // 
            this.btn_OutEnable.Location = new System.Drawing.Point(160, 205);
            this.btn_OutEnable.Margin = new System.Windows.Forms.Padding(5);
            this.btn_OutEnable.Name = "btn_OutEnable";
            this.btn_OutEnable.Size = new System.Drawing.Size(37, 49);
            this.btn_OutEnable.TabIndex = 15;
            this.btn_OutEnable.UseVisualStyleBackColor = true;
            // 
            // label11t
            // 
            this.label11t.AutoSize = true;
            this.label11t.Location = new System.Drawing.Point(49, 168);
            this.label11t.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label11t.Name = "label11t";
            this.label11t.Size = new System.Drawing.Size(22, 15);
            this.label11t.TabIndex = 0;
            this.label11t.Text = "锁";
            // 
            // label10t
            // 
            this.label10t.AutoSize = true;
            this.label10t.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10t.Location = new System.Drawing.Point(7, 101);
            this.label10t.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label10t.Name = "label10t";
            this.label10t.Size = new System.Drawing.Size(32, 50);
            this.label10t.TabIndex = 0;
            this.label10t.Text = "内\r\n框";
            // 
            // label13t
            // 
            this.label13t.AutoSize = true;
            this.label13t.Location = new System.Drawing.Point(160, 168);
            this.label13t.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label13t.Name = "label13t";
            this.label13t.Size = new System.Drawing.Size(37, 15);
            this.label13t.TabIndex = 2;
            this.label13t.Text = "使能";
            // 
            // btn_InnerLock
            // 
            this.btn_InnerLock.Location = new System.Drawing.Point(43, 102);
            this.btn_InnerLock.Margin = new System.Windows.Forms.Padding(5);
            this.btn_InnerLock.Name = "btn_InnerLock";
            this.btn_InnerLock.Size = new System.Drawing.Size(37, 49);
            this.btn_InnerLock.TabIndex = 9;
            this.btn_InnerLock.UseVisualStyleBackColor = true;
            // 
            // btn_OutPwr
            // 
            this.btn_OutPwr.Location = new System.Drawing.Point(101, 205);
            this.btn_OutPwr.Margin = new System.Windows.Forms.Padding(5);
            this.btn_OutPwr.Name = "btn_OutPwr";
            this.btn_OutPwr.Size = new System.Drawing.Size(37, 49);
            this.btn_OutPwr.TabIndex = 14;
            this.btn_OutPwr.UseVisualStyleBackColor = true;
            // 
            // btn_InnerReady
            // 
            this.btn_InnerReady.Location = new System.Drawing.Point(219, 102);
            this.btn_InnerReady.Margin = new System.Windows.Forms.Padding(5);
            this.btn_InnerReady.Name = "btn_InnerReady";
            this.btn_InnerReady.Size = new System.Drawing.Size(37, 49);
            this.btn_InnerReady.TabIndex = 12;
            this.btn_InnerReady.UseVisualStyleBackColor = true;
            // 
            // label14t
            // 
            this.label14t.AutoSize = true;
            this.label14t.Location = new System.Drawing.Point(327, 168);
            this.label14t.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label14t.Name = "label14t";
            this.label14t.Size = new System.Drawing.Size(37, 15);
            this.label14t.TabIndex = 3;
            this.label14t.Text = "到位";
            // 
            // btn_OuterLock
            // 
            this.btn_OuterLock.Location = new System.Drawing.Point(43, 205);
            this.btn_OuterLock.Margin = new System.Windows.Forms.Padding(5);
            this.btn_OuterLock.Name = "btn_OuterLock";
            this.btn_OuterLock.Size = new System.Drawing.Size(37, 49);
            this.btn_OuterLock.TabIndex = 13;
            this.btn_OuterLock.UseVisualStyleBackColor = true;
            // 
            // label15t
            // 
            this.label15t.AutoSize = true;
            this.label15t.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15t.Location = new System.Drawing.Point(7, 204);
            this.label15t.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label15t.Name = "label15t";
            this.label15t.Size = new System.Drawing.Size(32, 50);
            this.label15t.TabIndex = 4;
            this.label15t.Text = "外\r\n框";
            // 
            // btn_ConnectTurntable
            // 
            this.btn_ConnectTurntable.Location = new System.Drawing.Point(449, 11);
            this.btn_ConnectTurntable.Name = "btn_ConnectTurntable";
            this.btn_ConnectTurntable.Size = new System.Drawing.Size(189, 76);
            this.btn_ConnectTurntable.TabIndex = 114;
            this.btn_ConnectTurntable.Text = "连接转台";
            this.btn_ConnectTurntable.UseVisualStyleBackColor = true;
            this.btn_ConnectTurntable.Click += new System.EventHandler(this.btn_ConnectTurntable_Click);
            // 
            // uiTimer
            // 
            this.uiTimer.Interval = 200;
            this.uiTimer.Tick += new System.EventHandler(this.uiTimer_Tick);
            // 
            // FormTurntable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(663, 385);
            this.Controls.Add(this.btn_ConnectTurntable);
            this.Controls.Add(this.gp21);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cob_TurntableType);
            this.Controls.Add(this.cbx_TurntablePort);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "FormTurntable";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "转台设置";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormTurntable_FormClosing);
            this.Load += new System.EventHandler(this.FormTurntable_Load);
            this.gp21.ResumeLayout(false);
            this.gp21.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbx_TurntablePort;
        private System.Windows.Forms.ComboBox cob_TurntableType;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox gp21;
        private System.Windows.Forms.Label label106;
        private System.Windows.Forms.Button btn_OutException;
        private System.Windows.Forms.Button btn_InnerException;
        private System.Windows.Forms.Label label105;
        private System.Windows.Forms.Button btn_OutInplace;
        private System.Windows.Forms.Button btn_InnerInplace;
        private System.Windows.Forms.Button sysState;
        private System.Windows.Forms.Label label104;
        private System.Windows.Forms.Label label103;
        private System.Windows.Forms.Button btn_InnerMoving;
        private System.Windows.Forms.Button btn_OutMoving;
        private System.Windows.Forms.Button btn_OutReady;
        private System.Windows.Forms.Label label12t;
        private System.Windows.Forms.Button btn_InnerPwr;
        private System.Windows.Forms.Button btn_InnerEnable;
        private System.Windows.Forms.Button btn_OutEnable;
        private System.Windows.Forms.Label label11t;
        private System.Windows.Forms.Label label10t;
        private System.Windows.Forms.Label label13t;
        private System.Windows.Forms.Button btn_InnerLock;
        private System.Windows.Forms.Button btn_OutPwr;
        private System.Windows.Forms.Button btn_InnerReady;
        private System.Windows.Forms.Label label14t;
        private System.Windows.Forms.Button btn_OuterLock;
        private System.Windows.Forms.Label label15t;
        private System.Windows.Forms.Button btn_ConnectTurntable;
        private System.Windows.Forms.Timer uiTimer;
        private System.Windows.Forms.Label lbl_InnerPos;
        private System.Windows.Forms.TextBox txbOuterVelocity;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txbInnerVelocity;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txbOuterPos;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txbInnerPos;
    }
}