namespace AutoCaT
{
    partial class FormImuGridSerial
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
            this.lblMcusPerPort = new System.Windows.Forms.Label();
            this.numMcusPerPort = new System.Windows.Forms.NumericUpDown();
            this.lblImusPerMcu = new System.Windows.Forms.Label();
            this.numImusPerMcu = new System.Windows.Forms.NumericUpDown();
            this.lblImusPerRow = new System.Windows.Forms.Label();
            this.numImusPerRow = new System.Windows.Forms.NumericUpDown();
            this.lblMcusPerRow = new System.Windows.Forms.Label();
            this.numMcusPerRow = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numMcusPerPort)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImusPerMcu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImusPerRow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMcusPerRow)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMcusPerPort
            // 
            this.lblMcusPerPort.AutoSize = true;
            this.lblMcusPerPort.Location = new System.Drawing.Point(34, 26);
            this.lblMcusPerPort.Name = "lblMcusPerPort";
            this.lblMcusPerPort.Size = new System.Drawing.Size(106, 15);
            this.lblMcusPerPort.TabIndex = 0;
            this.lblMcusPerPort.Text = "每串口MCU数：";
            // 
            // numMcusPerPort
            // 
            this.numMcusPerPort.Location = new System.Drawing.Point(183, 25);
            this.numMcusPerPort.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.numMcusPerPort.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMcusPerPort.Name = "numMcusPerPort";
            this.numMcusPerPort.Size = new System.Drawing.Size(137, 25);
            this.numMcusPerPort.TabIndex = 1;
            this.numMcusPerPort.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // lblImusPerMcu
            // 
            this.lblImusPerMcu.AutoSize = true;
            this.lblImusPerMcu.Location = new System.Drawing.Point(34, 62);
            this.lblImusPerMcu.Name = "lblImusPerMcu";
            this.lblImusPerMcu.Size = new System.Drawing.Size(108, 15);
            this.lblImusPerMcu.TabIndex = 2;
            this.lblImusPerMcu.Text = "每MCU IMU数：";
            // 
            // numImusPerMcu
            // 
            this.numImusPerMcu.Location = new System.Drawing.Point(183, 60);
            this.numImusPerMcu.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numImusPerMcu.Name = "numImusPerMcu";
            this.numImusPerMcu.Size = new System.Drawing.Size(137, 25);
            this.numImusPerMcu.TabIndex = 3;
            this.numImusPerMcu.Value = new decimal(new int[] {
            9,
            0,
            0,
            0});
            // 
            // lblImusPerRow
            // 
            this.lblImusPerRow.AutoSize = true;
            this.lblImusPerRow.Location = new System.Drawing.Point(34, 97);
            this.lblImusPerRow.Name = "lblImusPerRow";
            this.lblImusPerRow.Size = new System.Drawing.Size(91, 15);
            this.lblImusPerRow.TabIndex = 4;
            this.lblImusPerRow.Text = "每行IMU数：";
            // 
            // numImusPerRow
            // 
            this.numImusPerRow.Location = new System.Drawing.Point(183, 95);
            this.numImusPerRow.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numImusPerRow.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numImusPerRow.Name = "numImusPerRow";
            this.numImusPerRow.Size = new System.Drawing.Size(137, 25);
            this.numImusPerRow.TabIndex = 5;
            this.numImusPerRow.Value = new decimal(new int[] {
            18,
            0,
            0,
            0});
            // 
            // lblMcusPerRow
            // 
            this.lblMcusPerRow.AutoSize = true;
            this.lblMcusPerRow.Location = new System.Drawing.Point(34, 132);
            this.lblMcusPerRow.Name = "lblMcusPerRow";
            this.lblMcusPerRow.Size = new System.Drawing.Size(91, 15);
            this.lblMcusPerRow.TabIndex = 6;
            this.lblMcusPerRow.Text = "每行MCU数：";
            // 
            // numMcusPerRow
            // 
            this.numMcusPerRow.Location = new System.Drawing.Point(183, 130);
            this.numMcusPerRow.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numMcusPerRow.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMcusPerRow.Name = "numMcusPerRow";
            this.numMcusPerRow.Size = new System.Drawing.Size(137, 25);
            this.numMcusPerRow.TabIndex = 7;
            this.numMcusPerRow.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(80, 176);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(91, 31);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "保存";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(206, 176);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(91, 31);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FormImuGridSerial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(377, 230);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.numMcusPerRow);
            this.Controls.Add(this.lblMcusPerRow);
            this.Controls.Add(this.numImusPerRow);
            this.Controls.Add(this.lblImusPerRow);
            this.Controls.Add(this.numImusPerMcu);
            this.Controls.Add(this.lblImusPerMcu);
            this.Controls.Add(this.numMcusPerPort);
            this.Controls.Add(this.lblMcusPerPort);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormImuGridSerial";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "串口 IMU 网格";
            ((System.ComponentModel.ISupportInitialize)(this.numMcusPerPort)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImusPerMcu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImusPerRow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMcusPerRow)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblMcusPerPort;
        private System.Windows.Forms.NumericUpDown numMcusPerPort;
        private System.Windows.Forms.Label lblImusPerMcu;
        private System.Windows.Forms.NumericUpDown numImusPerMcu;
        private System.Windows.Forms.Label lblImusPerRow;
        private System.Windows.Forms.NumericUpDown numImusPerRow;
        private System.Windows.Forms.Label lblMcusPerRow;
        private System.Windows.Forms.NumericUpDown numMcusPerRow;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
