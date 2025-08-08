namespace The_Ultimate_Questioner_Program
{
    partial class Topic_Form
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
            this.btnArabi = new System.Windows.Forms.Button();
            this.btnEnglish = new System.Windows.Forms.Button();
            this.btnMath = new System.Windows.Forms.Button();
            this.btnLiterature = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnArabi
            // 
            this.btnArabi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnArabi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnArabi.Font = new System.Drawing.Font("B Badr", 28F);
            this.btnArabi.Location = new System.Drawing.Point(12, 12);
            this.btnArabi.Name = "btnArabi";
            this.btnArabi.Size = new System.Drawing.Size(200, 200);
            this.btnArabi.TabIndex = 0;
            this.btnArabi.Text = "العربی\r\n";
            this.btnArabi.UseVisualStyleBackColor = false;
            this.btnArabi.Click += new System.EventHandler(this.BtnArabi_Click);
            // 
            // btnEnglish
            // 
            this.btnEnglish.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnEnglish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnglish.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnglish.Location = new System.Drawing.Point(219, 12);
            this.btnEnglish.Name = "btnEnglish";
            this.btnEnglish.Size = new System.Drawing.Size(200, 200);
            this.btnEnglish.TabIndex = 1;
            this.btnEnglish.Text = "English";
            this.btnEnglish.UseVisualStyleBackColor = false;
            this.btnEnglish.Click += new System.EventHandler(this.BtnEnglish_Click);
            // 
            // btnMath
            // 
            this.btnMath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnMath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMath.Font = new System.Drawing.Font("B Badr", 28F);
            this.btnMath.Location = new System.Drawing.Point(426, 12);
            this.btnMath.Name = "btnMath";
            this.btnMath.Size = new System.Drawing.Size(200, 200);
            this.btnMath.TabIndex = 2;
            this.btnMath.Text = "شیمی";
            this.btnMath.UseVisualStyleBackColor = false;
            this.btnMath.Click += new System.EventHandler(this.BtnMath_Click);
            // 
            // btnLiterature
            // 
            this.btnLiterature.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnLiterature.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLiterature.Font = new System.Drawing.Font("B Badr", 28F);
            this.btnLiterature.Location = new System.Drawing.Point(634, 12);
            this.btnLiterature.Name = "btnLiterature";
            this.btnLiterature.Size = new System.Drawing.Size(200, 200);
            this.btnLiterature.TabIndex = 3;
            this.btnLiterature.Text = "ادبیات";
            this.btnLiterature.UseVisualStyleBackColor = false;
            this.btnLiterature.Click += new System.EventHandler(this.btnLiterature_Click);
            // 
            // Topic_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(845, 224);
            this.Controls.Add(this.btnLiterature);
            this.Controls.Add(this.btnMath);
            this.Controls.Add(this.btnEnglish);
            this.Controls.Add(this.btnArabi);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Topic_Form";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Topic_Form";
            this.Load += new System.EventHandler(this.Topic_Form_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnArabi;
        private System.Windows.Forms.Button btnEnglish;
        private System.Windows.Forms.Button btnMath;
        private System.Windows.Forms.Button btnLiterature;
    }
}