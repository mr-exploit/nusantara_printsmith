namespace labelPrinting.Forms
{
    partial class NewLabels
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
            this.GBGeneralUnit = new System.Windows.Forms.GroupBox();
            this.cbUnit = new System.Windows.Forms.ComboBox();
            this.Unit = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.NUDRight = new System.Windows.Forms.NumericUpDown();
            this.lblRight = new System.Windows.Forms.Label();
            this.NUDLeft = new System.Windows.Forms.NumericUpDown();
            this.lblLeft = new System.Windows.Forms.Label();
            this.NUDBottom = new System.Windows.Forms.NumericUpDown();
            this.lblBottom = new System.Windows.Forms.Label();
            this.NUDTOP = new System.Windows.Forms.NumericUpDown();
            this.lblTop = new System.Windows.Forms.Label();
            this.gbLabel = new System.Windows.Forms.GroupBox();
            this.NUDHeight = new System.Windows.Forms.NumericUpDown();
            this.lblHeight = new System.Windows.Forms.Label();
            this.NUDWidth = new System.Windows.Forms.NumericUpDown();
            this.lblWidth = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnDefault = new System.Windows.Forms.Button();
            this.previewLabel = new System.Windows.Forms.Panel();
            this.lblPreviewInfo = new System.Windows.Forms.Label();
            this.gbPreview = new System.Windows.Forms.GroupBox();
            this.GBGeneralUnit.SuspendLayout();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUDRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDBottom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDTOP)).BeginInit();
            this.gbLabel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUDHeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDWidth)).BeginInit();
            this.gbPreview.SuspendLayout();
            this.SuspendLayout();
            // 
            // GBGeneralUnit
            // 
            this.GBGeneralUnit.Controls.Add(this.cbUnit);
            this.GBGeneralUnit.Controls.Add(this.Unit);
            this.GBGeneralUnit.Location = new System.Drawing.Point(12, 12);
            this.GBGeneralUnit.Name = "GBGeneralUnit";
            this.GBGeneralUnit.Size = new System.Drawing.Size(427, 60);
            this.GBGeneralUnit.TabIndex = 0;
            this.GBGeneralUnit.TabStop = false;
            this.GBGeneralUnit.Text = "General Unit";
            // 
            // cbUnit
            // 
            this.cbUnit.FormattingEnabled = true;
            this.cbUnit.Location = new System.Drawing.Point(51, 22);
            this.cbUnit.Name = "cbUnit";
            this.cbUnit.Size = new System.Drawing.Size(302, 21);
            this.cbUnit.TabIndex = 1;
            this.cbUnit.SelectedIndexChanged += new System.EventHandler(this.cbUnit_SelectedIndexChanged);
            // 
            // Unit
            // 
            this.Unit.AutoSize = true;
            this.Unit.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Unit.Location = new System.Drawing.Point(6, 23);
            this.Unit.Name = "Unit";
            this.Unit.Size = new System.Drawing.Size(39, 16);
            this.Unit.TabIndex = 0;
            this.Unit.Text = "Unit : ";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.gbLabel);
            this.panel1.Location = new System.Drawing.Point(12, 78);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(438, 348);
            this.panel1.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.NUDRight);
            this.groupBox1.Controls.Add(this.lblRight);
            this.groupBox1.Controls.Add(this.NUDLeft);
            this.groupBox1.Controls.Add(this.lblLeft);
            this.groupBox1.Controls.Add(this.NUDBottom);
            this.groupBox1.Controls.Add(this.lblBottom);
            this.groupBox1.Controls.Add(this.NUDTOP);
            this.groupBox1.Controls.Add(this.lblTop);
            this.groupBox1.Location = new System.Drawing.Point(3, 89);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(424, 110);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Label Margin";
            // 
            // NUDRight
            // 
            this.NUDRight.DecimalPlaces = 2;
            this.NUDRight.Location = new System.Drawing.Point(267, 69);
            this.NUDRight.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.NUDRight.Name = "NUDRight";
            this.NUDRight.Size = new System.Drawing.Size(120, 20);
            this.NUDRight.TabIndex = 8;
            // 
            // lblRight
            // 
            this.lblRight.AutoSize = true;
            this.lblRight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRight.Location = new System.Drawing.Point(206, 69);
            this.lblRight.Name = "lblRight";
            this.lblRight.Size = new System.Drawing.Size(47, 16);
            this.lblRight.TabIndex = 7;
            this.lblRight.Text = "Right : ";
            // 
            // NUDLeft
            // 
            this.NUDLeft.DecimalPlaces = 2;
            this.NUDLeft.Location = new System.Drawing.Point(62, 69);
            this.NUDLeft.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.NUDLeft.Name = "NUDLeft";
            this.NUDLeft.Size = new System.Drawing.Size(120, 20);
            this.NUDLeft.TabIndex = 6;
            // 
            // lblLeft
            // 
            this.lblLeft.AutoSize = true;
            this.lblLeft.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLeft.Location = new System.Drawing.Point(6, 69);
            this.lblLeft.Name = "lblLeft";
            this.lblLeft.Size = new System.Drawing.Size(37, 16);
            this.lblLeft.TabIndex = 5;
            this.lblLeft.Text = "Left : ";
            // 
            // NUDBottom
            // 
            this.NUDBottom.DecimalPlaces = 2;
            this.NUDBottom.Location = new System.Drawing.Point(267, 27);
            this.NUDBottom.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.NUDBottom.Name = "NUDBottom";
            this.NUDBottom.Size = new System.Drawing.Size(120, 20);
            this.NUDBottom.TabIndex = 4;
            // 
            // lblBottom
            // 
            this.lblBottom.AutoSize = true;
            this.lblBottom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBottom.Location = new System.Drawing.Point(206, 27);
            this.lblBottom.Name = "lblBottom";
            this.lblBottom.Size = new System.Drawing.Size(58, 16);
            this.lblBottom.TabIndex = 3;
            this.lblBottom.Text = "Bottom : ";
            // 
            // NUDTOP
            // 
            this.NUDTOP.DecimalPlaces = 2;
            this.NUDTOP.Location = new System.Drawing.Point(62, 27);
            this.NUDTOP.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.NUDTOP.Name = "NUDTOP";
            this.NUDTOP.Size = new System.Drawing.Size(120, 20);
            this.NUDTOP.TabIndex = 2;
            // 
            // lblTop
            // 
            this.lblTop.AutoSize = true;
            this.lblTop.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTop.Location = new System.Drawing.Point(6, 27);
            this.lblTop.Name = "lblTop";
            this.lblTop.Size = new System.Drawing.Size(41, 16);
            this.lblTop.TabIndex = 0;
            this.lblTop.Text = "Top : ";
            // 
            // gbLabel
            // 
            this.gbLabel.Controls.Add(this.NUDHeight);
            this.gbLabel.Controls.Add(this.lblHeight);
            this.gbLabel.Controls.Add(this.NUDWidth);
            this.gbLabel.Controls.Add(this.lblWidth);
            this.gbLabel.Location = new System.Drawing.Point(3, 13);
            this.gbLabel.Name = "gbLabel";
            this.gbLabel.Size = new System.Drawing.Size(424, 60);
            this.gbLabel.TabIndex = 2;
            this.gbLabel.TabStop = false;
            this.gbLabel.Text = "Label Layout";
            // 
            // NUDHeight
            // 
            this.NUDHeight.DecimalPlaces = 2;
            this.NUDHeight.Location = new System.Drawing.Point(267, 27);
            this.NUDHeight.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.NUDHeight.Name = "NUDHeight";
            this.NUDHeight.Size = new System.Drawing.Size(120, 20);
            this.NUDHeight.TabIndex = 4;
            // 
            // lblHeight
            // 
            this.lblHeight.AutoSize = true;
            this.lblHeight.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeight.Location = new System.Drawing.Point(206, 27);
            this.lblHeight.Name = "lblHeight";
            this.lblHeight.Size = new System.Drawing.Size(55, 16);
            this.lblHeight.TabIndex = 3;
            this.lblHeight.Text = "Height : ";
            // 
            // NUDWidth
            // 
            this.NUDWidth.DecimalPlaces = 2;
            this.NUDWidth.Location = new System.Drawing.Point(62, 27);
            this.NUDWidth.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.NUDWidth.Name = "NUDWidth";
            this.NUDWidth.Size = new System.Drawing.Size(120, 20);
            this.NUDWidth.TabIndex = 2;
            // 
            // lblWidth
            // 
            this.lblWidth.AutoSize = true;
            this.lblWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWidth.Location = new System.Drawing.Point(6, 27);
            this.lblWidth.Name = "lblWidth";
            this.lblWidth.Size = new System.Drawing.Size(50, 16);
            this.lblWidth.TabIndex = 0;
            this.lblWidth.Text = "Width : ";
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(282, 448);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(375, 448);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(75, 23);
            this.btnOk.TabIndex = 3;
            this.btnOk.Text = "Ok";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnDefault
            // 
            this.btnDefault.Location = new System.Drawing.Point(12, 448);
            this.btnDefault.Name = "btnDefault";
            this.btnDefault.Size = new System.Drawing.Size(75, 23);
            this.btnDefault.TabIndex = 4;
            this.btnDefault.Text = "Set Default";
            this.btnDefault.UseVisualStyleBackColor = true;
            this.btnDefault.Click += new System.EventHandler(this.btnDefault_Click);
            // 
            // previewLabel
            // 
            this.previewLabel.Location = new System.Drawing.Point(465, 78);
            this.previewLabel.Name = "previewLabel";
            this.previewLabel.Size = new System.Drawing.Size(305, 348);
            this.previewLabel.TabIndex = 5;
            // 
            // lblPreviewInfo
            // 
            this.lblPreviewInfo.AutoSize = true;
            this.lblPreviewInfo.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPreviewInfo.Location = new System.Drawing.Point(6, 30);
            this.lblPreviewInfo.Name = "lblPreviewInfo";
            this.lblPreviewInfo.Size = new System.Drawing.Size(65, 18);
            this.lblPreviewInfo.TabIndex = 7;
            this.lblPreviewInfo.Text = "Preview";
            // 
            // gbPreview
            // 
            this.gbPreview.Controls.Add(this.lblPreviewInfo);
            this.gbPreview.Location = new System.Drawing.Point(456, 27);
            this.gbPreview.Name = "gbPreview";
            this.gbPreview.Size = new System.Drawing.Size(320, 421);
            this.gbPreview.TabIndex = 8;
            this.gbPreview.TabStop = false;
            this.gbPreview.Text = "Preview Label";
            // 
            // NewLabels
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(788, 483);
            this.Controls.Add(this.previewLabel);
            this.Controls.Add(this.btnDefault);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.GBGeneralUnit);
            this.Controls.Add(this.gbPreview);
            this.Name = "NewLabels";
            this.Text = "New Labels";
            this.GBGeneralUnit.ResumeLayout(false);
            this.GBGeneralUnit.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUDRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDBottom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDTOP)).EndInit();
            this.gbLabel.ResumeLayout(false);
            this.gbLabel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.NUDHeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.NUDWidth)).EndInit();
            this.gbPreview.ResumeLayout(false);
            this.gbPreview.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox GBGeneralUnit;
        private System.Windows.Forms.ComboBox cbUnit;
        private System.Windows.Forms.Label Unit;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox gbLabel;
        private System.Windows.Forms.NumericUpDown NUDWidth;
        private System.Windows.Forms.Label lblWidth;
        private System.Windows.Forms.NumericUpDown NUDHeight;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.NumericUpDown NUDRight;
        private System.Windows.Forms.Label lblRight;
        private System.Windows.Forms.NumericUpDown NUDLeft;
        private System.Windows.Forms.Label lblLeft;
        private System.Windows.Forms.NumericUpDown NUDBottom;
        private System.Windows.Forms.Label lblBottom;
        private System.Windows.Forms.NumericUpDown NUDTOP;
        private System.Windows.Forms.Label lblTop;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.Button btnDefault;
        private System.Windows.Forms.Panel previewLabel;
        private System.Windows.Forms.Label lblPreviewInfo;
        private System.Windows.Forms.GroupBox gbPreview;
    }
}