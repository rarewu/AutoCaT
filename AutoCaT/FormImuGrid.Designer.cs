namespace AutoCaT
{
    partial class FormImuGrid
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
            this.lblFixtureCount = new System.Windows.Forms.Label();
            this.numFixtureCount = new System.Windows.Forms.NumericUpDown();
            this.lblMcusPerFixture = new System.Windows.Forms.Label();
            this.numMcusPerFixture = new System.Windows.Forms.NumericUpDown();
            this.lblImusPerMcu = new System.Windows.Forms.Label();
            this.numImusPerMcu = new System.Windows.Forms.NumericUpDown();
            this.lblImusPerRow = new System.Windows.Forms.Label();
            this.numImusPerRow = new System.Windows.Forms.NumericUpDown();
            this.lblMcusPerRow = new System.Windows.Forms.Label();
            this.numMcusPerRow = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numFixtureCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMcusPerFixture)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImusPerMcu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImusPerRow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMcusPerRow)).BeginInit();
            this.SuspendLayout();
            // 
            // lblFixtureCount
            // 
            this.lblFixtureCount.AutoSize = true;
            this.lblFixtureCount.Location = new System.Drawing.Point(34, 26);
            this.lblFixtureCount.Name = "lblFixtureCount";
            this.lblFixtureCount.Size = new System.Drawing.Size(106, 15);
            this.lblFixtureCount.TabIndex = 0;
            this.lblFixtureCount.Text = "CAN设备数量：";
            // 
            // numFixtureCount
            // 
            this.numFixtureCount.Location = new System.Drawing.Point(183, 25);
            this.numFixtureCount.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numFixtureCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numFixtureCount.Name = "numFixtureCount";
            this.numFixtureCount.Size = new System.Drawing.Size(137, 25);
            this.numFixtureCount.TabIndex = 1;
            this.numFixtureCount.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // lblMcusPerFixture
            // 
            this.lblMcusPerFixture.AutoSize = true;
            this.lblMcusPerFixture.Location = new System.Drawing.Point(34, 62);
            this.lblMcusPerFixture.Name = "lblMcusPerFixture";
            this.lblMcusPerFixture.Size = new System.Drawing.Size(115, 15);
            this.lblMcusPerFixture.TabIndex = 2;
            this.lblMcusPerFixture.Text = "每CAN口MCU数：";
            // 
            // numMcusPerFixture
            // 
            this.numMcusPerFixture.Location = new System.Drawing.Point(183, 60);
            this.numMcusPerFixture.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMcusPerFixture.Name = "numMcusPerFixture";
            this.numMcusPerFixture.Size = new System.Drawing.Size(137, 25);
            this.numMcusPerFixture.TabIndex = 3;
            this.numMcusPerFixture.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // lblImusPerMcu
            // 
            this.lblImusPerMcu.AutoSize = true;
            this.lblImusPerMcu.Location = new System.Drawing.Point(34, 97);
            this.lblImusPerMcu.Name = "lblImusPerMcu";
            this.lblImusPerMcu.Size = new System.Drawing.Size(108, 15);
            this.lblImusPerMcu.TabIndex = 4;
            this.lblImusPerMcu.Text = "每MCU IMU数：";
            // 
            // numImusPerMcu
            // 
            this.numImusPerMcu.Location = new System.Drawing.Point(183, 95);
            this.numImusPerMcu.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numImusPerMcu.Name = "numImusPerMcu";
            this.numImusPerMcu.Size = new System.Drawing.Size(137, 25);
            this.numImusPerMcu.TabIndex = 5;
            this.numImusPerMcu.Value = new decimal(new int[] {
            9,
            0,
            0,
            0});
            // 
            // lblImusPerRow
            // 
            this.lblImusPerRow.AutoSize = true;
            this.lblImusPerRow.Location = new System.Drawing.Point(34, 132);
            this.lblImusPerRow.Name = "lblImusPerRow";
            this.lblImusPerRow.Size = new System.Drawing.Size(91, 15);
            this.lblImusPerRow.TabIndex = 6;
            this.lblImusPerRow.Text = "每行IMU数：";
            // 
            // numImusPerRow
            // 
            this.numImusPerRow.Location = new System.Drawing.Point(183, 131);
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
            this.numImusPerRow.TabIndex = 7;
            this.numImusPerRow.Value = new decimal(new int[] {
            18,
            0,
            0,
            0});
            // 
            // lblMcusPerRow
            // 
            this.lblMcusPerRow.AutoSize = true;
            this.lblMcusPerRow.Location = new System.Drawing.Point(34, 168);
            this.lblMcusPerRow.Name = "lblMcusPerRow";
            this.lblMcusPerRow.Size = new System.Drawing.Size(91, 15);
            this.lblMcusPerRow.TabIndex = 8;
            this.lblMcusPerRow.Text = "每行MCU数：";
            // 
            // numMcusPerRow
            // 
            this.numMcusPerRow.Location = new System.Drawing.Point(183, 166);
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
            this.numMcusPerRow.TabIndex = 9;
            this.numMcusPerRow.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(80, 212);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(91, 31);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "保存";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(206, 212);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(91, 31);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // FormFixtureSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(377, 265);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.numMcusPerRow);
            this.Controls.Add(this.lblMcusPerRow);
            this.Controls.Add(this.numImusPerRow);
            this.Controls.Add(this.lblImusPerRow);
            this.Controls.Add(this.numImusPerMcu);
            this.Controls.Add(this.lblImusPerMcu);
            this.Controls.Add(this.numMcusPerFixture);
            this.Controls.Add(this.lblMcusPerFixture);
            this.Controls.Add(this.numFixtureCount);
            this.Controls.Add(this.lblFixtureCount);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormFixtureSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "CAN配置";
            ((System.ComponentModel.ISupportInitialize)(this.numFixtureCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMcusPerFixture)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImusPerMcu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numImusPerRow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMcusPerRow)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label lblFixtureCount;
        private System.Windows.Forms.NumericUpDown numFixtureCount;
        private System.Windows.Forms.Label lblMcusPerFixture;
        private System.Windows.Forms.NumericUpDown numMcusPerFixture;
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
