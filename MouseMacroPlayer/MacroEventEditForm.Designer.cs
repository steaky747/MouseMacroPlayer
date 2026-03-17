namespace MouseMacroPlayer
{
    partial class MacroEventEditForm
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbEventType = new System.Windows.Forms.ComboBox();
            this.lblX = new System.Windows.Forms.Label();
            this.numX = new System.Windows.Forms.NumericUpDown();
            this.lblY = new System.Windows.Forms.Label();
            this.numY = new System.Windows.Forms.NumericUpDown();
            this.btnPick = new System.Windows.Forms.Button();
            this.lblKeyCode = new System.Windows.Forms.Label();
            this.numKeyCode = new System.Windows.Forms.NumericUpDown();
            this.lblMouseButton = new System.Windows.Forms.Label();
            this.cmbMouseButton = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.numTimestamp = new System.Windows.Forms.NumericUpDown();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.cursorTimer = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.numX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeyCode)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimestamp)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "ÀÌº¥Æ® Å¸ÀÔ:";
            // 
            // cmbEventType
            // 
            this.cmbEventType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEventType.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cmbEventType.FormattingEnabled = true;
            this.cmbEventType.Items.AddRange(new object[] {
            "¸¶¿ì½º Å¬¸¯",
            "¸¶¿ì½º ÀÌµ¿",
            "Å° ´©¸§",
            "Å° ¶À",
            "Áö¿¬"});
            this.cmbEventType.Location = new System.Drawing.Point(120, 12);
            this.cmbEventType.Name = "cmbEventType";
            this.cmbEventType.Size = new System.Drawing.Size(200, 25);
            this.cmbEventType.TabIndex = 1;
            this.cmbEventType.SelectedIndexChanged += new System.EventHandler(this.cmbEventType_SelectedIndexChanged);
            // 
            // lblX
            // 
            this.lblX.AutoSize = true;
            this.lblX.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblX.Location = new System.Drawing.Point(12, 50);
            this.lblX.Name = "lblX";
            this.lblX.Size = new System.Drawing.Size(54, 17);
            this.lblX.TabIndex = 2;
            this.lblX.Text = "X ÁÂÇ¥:";
            // 
            // numX
            // 
            this.numX.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.numX.Location = new System.Drawing.Point(120, 48);
            this.numX.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numX.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.numX.Name = "numX";
            this.numX.Size = new System.Drawing.Size(200, 25);
            this.numX.TabIndex = 3;
            // 
            // lblY
            // 
            this.lblY.AutoSize = true;
            this.lblY.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblY.Location = new System.Drawing.Point(12, 85);
            this.lblY.Name = "lblY";
            this.lblY.Size = new System.Drawing.Size(54, 17);
            this.lblY.TabIndex = 4;
            this.lblY.Text = "Y ÁÂÇ¥:";
            // 
            // numY
            // 
            this.numY.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.numY.Location = new System.Drawing.Point(120, 83);
            this.numY.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numY.Minimum = new decimal(new int[] {
            10000,
            0,
            0,
            -2147483648});
            this.numY.Name = "numY";
            this.numY.Size = new System.Drawing.Size(200, 25);
            this.numY.TabIndex = 5;
            // 
            // btnPick
            // 
            this.btnPick.Font = new System.Drawing.Font("¸¼Àº °íµñ", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnPick.Location = new System.Drawing.Point(326, 56);
            this.btnPick.Name = "btnPick";
            this.btnPick.Size = new System.Drawing.Size(50, 44);
            this.btnPick.TabIndex = 14;
            this.btnPick.Text = "Pick";
            this.btnPick.UseVisualStyleBackColor = true;
            this.btnPick.Click += new System.EventHandler(this.btnPick_Click);
            // 
            // lblKeyCode
            // 
            this.lblKeyCode.AutoSize = true;
            this.lblKeyCode.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblKeyCode.Location = new System.Drawing.Point(12, 50);
            this.lblKeyCode.Name = "lblKeyCode";
            this.lblKeyCode.Size = new System.Drawing.Size(56, 17);
            this.lblKeyCode.TabIndex = 6;
            this.lblKeyCode.Text = "Å° ÄÚµå:";
            this.lblKeyCode.Visible = false;
            // 
            // numKeyCode
            // 
            this.numKeyCode.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.numKeyCode.Location = new System.Drawing.Point(120, 48);
            this.numKeyCode.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numKeyCode.Name = "numKeyCode";
            this.numKeyCode.Size = new System.Drawing.Size(200, 25);
            this.numKeyCode.TabIndex = 7;
            this.numKeyCode.Visible = false;
            // 
            // lblMouseButton
            // 
            this.lblMouseButton.AutoSize = true;
            this.lblMouseButton.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.lblMouseButton.Location = new System.Drawing.Point(12, 120);
            this.lblMouseButton.Name = "lblMouseButton";
            this.lblMouseButton.Size = new System.Drawing.Size(78, 17);
            this.lblMouseButton.TabIndex = 8;
            this.lblMouseButton.Text = "¸¶¿ì½º ¹öÆ°:";
            // 
            // cmbMouseButton
            // 
            this.cmbMouseButton.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMouseButton.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.cmbMouseButton.FormattingEnabled = true;
            this.cmbMouseButton.Items.AddRange(new object[] {
            "¿ÞÂÊ",
            "¿À¸¥ÂÊ",
            "°¡¿îµ¥"});
            this.cmbMouseButton.Location = new System.Drawing.Point(120, 117);
            this.cmbMouseButton.Name = "cmbMouseButton";
            this.cmbMouseButton.Size = new System.Drawing.Size(200, 25);
            this.cmbMouseButton.TabIndex = 9;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.label6.Location = new System.Drawing.Point(12, 155);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(95, 17);
            this.label6.TabIndex = 10;
            this.label6.Text = "Å¸ÀÓ½ºÅÆÇÁ(ms):";
            // 
            // numTimestamp
            // 
            this.numTimestamp.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.numTimestamp.Location = new System.Drawing.Point(120, 153);
            this.numTimestamp.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numTimestamp.Name = "numTimestamp";
            this.numTimestamp.Size = new System.Drawing.Size(200, 25);
            this.numTimestamp.TabIndex = 11;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnSave.Location = new System.Drawing.Point(120, 195);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 35);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "ÀúÀå";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("¸¼Àº °íµñ", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.btnCancel.Location = new System.Drawing.Point(230, 195);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 35);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Ãë¼Ò";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // cursorTimer
            // 
            this.cursorTimer.Interval = 50;
            this.cursorTimer.Tick += new System.EventHandler(this.cursorTimer_Tick);
            // 
            // MacroEventEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(390, 246);
            this.Controls.Add(this.btnPick);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.numTimestamp);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.cmbMouseButton);
            this.Controls.Add(this.lblMouseButton);
            this.Controls.Add(this.numKeyCode);
            this.Controls.Add(this.lblKeyCode);
            this.Controls.Add(this.numY);
            this.Controls.Add(this.lblY);
            this.Controls.Add(this.numX);
            this.Controls.Add(this.lblX);
            this.Controls.Add(this.cmbEventType);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MacroEventEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ÀÌº¥Æ® ÆíÁý";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MacroEventEditForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.numX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKeyCode)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numTimestamp)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbEventType;
        private System.Windows.Forms.Label lblX;
        private System.Windows.Forms.NumericUpDown numX;
        private System.Windows.Forms.Label lblY;
        private System.Windows.Forms.NumericUpDown numY;
        private System.Windows.Forms.Button btnPick;
        private System.Windows.Forms.Label lblKeyCode;
        private System.Windows.Forms.NumericUpDown numKeyCode;
        private System.Windows.Forms.Label lblMouseButton;
        private System.Windows.Forms.ComboBox cmbMouseButton;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numTimestamp;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Timer cursorTimer;
    }
}
