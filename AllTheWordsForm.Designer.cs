namespace The_Ultimate_Questioner_Program
{
    partial class AllTheWordsForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvWords = new System.Windows.Forms.DataGridView();
            this.cbLesson = new System.Windows.Forms.ComboBox();
            this.hNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hWord = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hTranslation = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hcbLessons = new System.Windows.Forms.DataGridViewComboBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWords)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvWords
            // 
            this.dgvWords.AllowUserToAddRows = false;
            this.dgvWords.AllowUserToDeleteRows = false;
            this.dgvWords.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(45)))));
            this.dgvWords.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("B Badr", 15F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvWords.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvWords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWords.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.hNo,
            this.hWord,
            this.hTranslation,
            this.hcbLessons});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("B Badr", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvWords.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvWords.GridColor = System.Drawing.SystemColors.ActiveBorder;
            this.dgvWords.Location = new System.Drawing.Point(12, 12);
            this.dgvWords.Name = "dgvWords";
            this.dgvWords.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvWords.RowHeadersVisible = false;
            this.dgvWords.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvWords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWords.Size = new System.Drawing.Size(523, 556);
            this.dgvWords.TabIndex = 0;
            // 
            // cbLesson
            // 
            this.cbLesson.Font = new System.Drawing.Font("B Badr", 15F);
            this.cbLesson.FormattingEnabled = true;
            this.cbLesson.Items.AddRange(new object[] {
            "الدرس الاول",
            "الدرس الثانی",
            "الدرس الثالث",
            "الدرس الرابع",
            "الدرس الخامس",
            "الدرس السادس",
            "همه دروس",
            "روز های هفته"});
            this.cbLesson.Location = new System.Drawing.Point(12, 12);
            this.cbLesson.Name = "cbLesson";
            this.cbLesson.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbLesson.Size = new System.Drawing.Size(155, 44);
            this.cbLesson.TabIndex = 6;
            this.cbLesson.Text = "همه دروس";
            this.cbLesson.SelectedIndexChanged += new System.EventHandler(this.cbLesson_SelectedIndexChanged);
            // 
            // hNo
            // 
            this.hNo.DataPropertyName = "ID";
            this.hNo.HeaderText = "شماره";
            this.hNo.Name = "hNo";
            this.hNo.Width = 60;
            // 
            // hWord
            // 
            this.hWord.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hWord.DataPropertyName = "Question";
            this.hWord.HeaderText = "کلمه";
            this.hWord.Name = "hWord";
            // 
            // hTranslation
            // 
            this.hTranslation.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hTranslation.DataPropertyName = "Answer";
            this.hTranslation.HeaderText = "ترجمه";
            this.hTranslation.Name = "hTranslation";
            // 
            // hcbLessons
            // 
            this.hcbLessons.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.hcbLessons.HeaderText = "درس";
            this.hcbLessons.Name = "hcbLessons";
            // 
            // AllTheWordsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.ClientSize = new System.Drawing.Size(547, 695);
            this.Controls.Add(this.cbLesson);
            this.Controls.Add(this.dgvWords);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AllTheWordsForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AllTheWordsForm";
            this.Load += new System.EventHandler(this.AllTheWordsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWords)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvWords;
        private System.Windows.Forms.ComboBox cbLesson;
        private System.Windows.Forms.DataGridViewTextBoxColumn hNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn hWord;
        private System.Windows.Forms.DataGridViewTextBoxColumn hTranslation;
        private System.Windows.Forms.DataGridViewComboBoxColumn hcbLessons;
    }
}