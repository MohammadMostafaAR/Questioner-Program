namespace The_Ultimate_Questioner_Program
{
    partial class AddNewWordForm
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
            this.btnAddWord = new System.Windows.Forms.Button();
            this.txtWord = new System.Windows.Forms.TextBox();
            this.txtAnswer = new System.Windows.Forms.TextBox();
            this.cbLessons = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAddWord
            // 
            this.btnAddWord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddWord.Font = new System.Drawing.Font("B Badr", 14F);
            this.btnAddWord.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.btnAddWord.Location = new System.Drawing.Point(445, 211);
            this.btnAddWord.Margin = new System.Windows.Forms.Padding(8, 9, 8, 9);
            this.btnAddWord.Name = "btnAddWord";
            this.btnAddWord.Size = new System.Drawing.Size(122, 42);
            this.btnAddWord.TabIndex = 9;
            this.btnAddWord.Text = "اضافه کردن";
            this.btnAddWord.UseVisualStyleBackColor = true;
            this.btnAddWord.Click += new System.EventHandler(this.BtnAddWord_Click);
            // 
            // txtWord
            // 
            this.txtWord.Location = new System.Drawing.Point(267, 18);
            this.txtWord.Margin = new System.Windows.Forms.Padding(8, 9, 8, 9);
            this.txtWord.Name = "txtWord";
            this.txtWord.Size = new System.Drawing.Size(300, 46);
            this.txtWord.TabIndex = 10;
            // 
            // txtAnswer
            // 
            this.txtAnswer.Location = new System.Drawing.Point(267, 82);
            this.txtAnswer.Margin = new System.Windows.Forms.Padding(8, 9, 8, 9);
            this.txtAnswer.Name = "txtAnswer";
            this.txtAnswer.Size = new System.Drawing.Size(300, 46);
            this.txtAnswer.TabIndex = 11;
            // 
            // cbLessons
            // 
            this.cbLessons.FormattingEnabled = true;
            this.cbLessons.Items.AddRange(new object[] {
            "الدرس الاول",
            "الدرس الثانی",
            "الدرس الثالث",
            "الدرس الرابع",
            "الدرس الخامس",
            "الدرس السادس",
            "الدرس السابع",
            "همه دروس",
            "روز های هفته"});
            this.cbLessons.Location = new System.Drawing.Point(267, 146);
            this.cbLessons.Margin = new System.Windows.Forms.Padding(8, 9, 8, 9);
            this.cbLessons.Name = "cbLessons";
            this.cbLessons.Size = new System.Drawing.Size(300, 47);
            this.cbLessons.TabIndex = 12;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("B Badr", 18F);
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(200, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 44);
            this.label1.TabIndex = 13;
            this.label1.Text = "کلمه :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("B Badr", 18F);
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(188, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 44);
            this.label2.TabIndex = 14;
            this.label2.Text = "جواب :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("B Badr", 18F);
            this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label3.Location = new System.Drawing.Point(194, 146);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 44);
            this.label3.TabIndex = 15;
            this.label3.Text = "درس :";
            // 
            // btnReset
            // 
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("B Badr", 14F);
            this.btnReset.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnReset.Location = new System.Drawing.Point(12, 211);
            this.btnReset.Margin = new System.Windows.Forms.Padding(8, 9, 8, 9);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(122, 42);
            this.btnReset.TabIndex = 17;
            this.btnReset.Text = "پاک کن";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pictureBox1.Image = global::The_Ultimate_Questioner_Program.Properties.Resources.Properties_256x256;
            this.pictureBox1.Location = new System.Drawing.Point(12, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(170, 181);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // AddNewWordForm
            // 
            this.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 39F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(584, 269);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbLessons);
            this.Controls.Add(this.txtAnswer);
            this.Controls.Add(this.txtWord);
            this.Controls.Add(this.btnAddWord);
            this.Font = new System.Drawing.Font("B Badr", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(8, 9, 8, 9);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddNewWordForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "اضافه کردن کلمه جدید";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.AddNewWordForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnAddWord;
        private System.Windows.Forms.TextBox txtWord;
        private System.Windows.Forms.TextBox txtAnswer;
        private System.Windows.Forms.ComboBox cbLessons;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnReset;
    }
}