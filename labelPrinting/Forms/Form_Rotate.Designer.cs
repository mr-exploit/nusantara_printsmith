namespace labelPrinting.Forms
{
    partial class Form_Rotate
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.cbDegree = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnSaveRotate = new System.Windows.Forms.Button();
            this.btnCancelRotate = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // cbDegree
            // 
            this.cbDegree.FormattingEnabled = true;
            this.cbDegree.Location = new System.Drawing.Point(13, 58);
            this.cbDegree.Name = "cbDegree";
            this.cbDegree.Size = new System.Drawing.Size(131, 21);
            this.cbDegree.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Angle";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(150, 61);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Degree";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 18);
            this.label3.TabIndex = 3;
            this.label3.Text = "Rotate";
            // 
            // btnSaveRotate
            // 
            this.btnSaveRotate.BackColor = System.Drawing.Color.DarkGreen;
            this.btnSaveRotate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveRotate.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSaveRotate.Location = new System.Drawing.Point(129, 110);
            this.btnSaveRotate.Name = "btnSaveRotate";
            this.btnSaveRotate.Size = new System.Drawing.Size(63, 34);
            this.btnSaveRotate.TabIndex = 4;
            this.btnSaveRotate.Text = "Save";
            this.btnSaveRotate.UseVisualStyleBackColor = false;
            this.btnSaveRotate.Click += new System.EventHandler(this.btnSaveRotate_Click);
            // 
            // btnCancelRotate
            // 
            this.btnCancelRotate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelRotate.Location = new System.Drawing.Point(60, 110);
            this.btnCancelRotate.Name = "btnCancelRotate";
            this.btnCancelRotate.Size = new System.Drawing.Size(63, 34);
            this.btnCancelRotate.TabIndex = 5;
            this.btnCancelRotate.Text = "Cancel";
            this.btnCancelRotate.UseVisualStyleBackColor = true;
            this.btnCancelRotate.Click += new System.EventHandler(this.btnCancelRotate_Click);
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(163, 3);
            this.btnExit.Margin = new System.Windows.Forms.Padding(1, 3, 1, 3);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(29, 29);
            this.btnExit.TabIndex = 31;
            this.btnExit.Text = "X";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // Form_Rotate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnCancelRotate);
            this.Controls.Add(this.btnSaveRotate);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbDegree);
            this.Name = "Form_Rotate";
            this.Size = new System.Drawing.Size(208, 210);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbDegree;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnSaveRotate;
        private System.Windows.Forms.Button btnCancelRotate;
        public System.Windows.Forms.Button btnExit;
    }
}
