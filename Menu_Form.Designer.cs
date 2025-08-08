namespace The_Ultimate_Questioner_Program
{
    partial class Menu_Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu_Form));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.gbQuestion = new System.Windows.Forms.GroupBox();
            this.cbType = new System.Windows.Forms.ComboBox();
            this.lblPercent = new System.Windows.Forms.Label();
            this.cbLesson = new System.Windows.Forms.ComboBox();
            this.btnRestart = new System.Windows.Forms.Button();
            this.btnScores = new System.Windows.Forms.Button();
            this.txtAnswer = new System.Windows.Forms.TextBox();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.tsMainMenu = new System.Windows.Forms.ToolStrip();
            this.toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
            this.tsmbEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsEditText = new System.Windows.Forms.ToolStrip();
            this.tslblTextFont = new System.Windows.Forms.ToolStripLabel();
            this.tscbTextFont = new System.Windows.Forms.ToolStripComboBox();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.nudFontSize = new System.Windows.Forms.NumericUpDown();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.dgvScores = new System.Windows.Forms.DataGridView();
            this.asked_question = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.your_answer = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.correctness = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.lblScores = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnAddWord = new System.Windows.Forms.Button();
            this.btnWords = new System.Windows.Forms.Button();
            this.tglbtnRightToLeft = new The_Ultimate_Questioner_Program.Custom_Controls.Toggle_Button();
            this.gbQuestion.SuspendLayout();
            this.tsMainMenu.SuspendLayout();
            this.tsEditText.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFontSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScores)).BeginInit();
            this.SuspendLayout();
            // 
            // gbQuestion
            // 
            this.gbQuestion.Controls.Add(this.cbType);
            this.gbQuestion.Controls.Add(this.lblPercent);
            this.gbQuestion.Controls.Add(this.cbLesson);
            this.gbQuestion.Controls.Add(this.btnRestart);
            this.gbQuestion.Controls.Add(this.btnScores);
            this.gbQuestion.Controls.Add(this.txtAnswer);
            this.gbQuestion.Controls.Add(this.lblQuestion);
            this.gbQuestion.Font = new System.Drawing.Font("B Badr", 18F);
            this.gbQuestion.ForeColor = System.Drawing.Color.Aqua;
            this.gbQuestion.Location = new System.Drawing.Point(291, 56);
            this.gbQuestion.Name = "gbQuestion";
            this.gbQuestion.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gbQuestion.Size = new System.Drawing.Size(1064, 877);
            this.gbQuestion.TabIndex = 0;
            this.gbQuestion.TabStop = false;
            this.gbQuestion.Text = "سوال";
            // 
            // cbType
            // 
            this.cbType.FormattingEnabled = true;
            this.cbType.Items.AddRange(new object[] {
            "همه",
            "معني",
            "ارتباط معنایی",
            "تعداد"});
            this.cbType.Location = new System.Drawing.Point(211, 27);
            this.cbType.Name = "cbType";
            this.cbType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbType.Size = new System.Drawing.Size(202, 52);
            this.cbType.TabIndex = 8;
            this.cbType.Text = "همه";
            // 
            // lblPercent
            // 
            this.lblPercent.AutoSize = true;
            this.lblPercent.ForeColor = System.Drawing.Color.SpringGreen;
            this.lblPercent.Location = new System.Drawing.Point(516, 30);
            this.lblPercent.Name = "lblPercent";
            this.lblPercent.Size = new System.Drawing.Size(63, 44);
            this.lblPercent.TabIndex = 7;
            this.lblPercent.Text = "100%";
            // 
            // cbLesson
            // 
            this.cbLesson.FormattingEnabled = true;
            this.cbLesson.Items.AddRange(new object[] {
            "الدرس الاول",
            "الدرس الثانی",
            "الدرس الثالث",
            "الدرس الرابع",
            "الدرس الخامس",
            "الدرس السادس",
            "الدرس السابع",
            "الدرس الثامن",
            "همه دروس",
            "روز های هفته"});
            this.cbLesson.Location = new System.Drawing.Point(6, 27);
            this.cbLesson.Name = "cbLesson";
            this.cbLesson.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbLesson.Size = new System.Drawing.Size(202, 52);
            this.cbLesson.TabIndex = 6;
            this.cbLesson.Text = "همه دروس";
            this.cbLesson.SelectedIndexChanged += new System.EventHandler(this.CbLesson_SelectedIndexChanged);
            // 
            // btnRestart
            // 
            this.btnRestart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestart.Font = new System.Drawing.Font("B Badr", 18F);
            this.btnRestart.ForeColor = System.Drawing.Color.GreenYellow;
            this.btnRestart.Location = new System.Drawing.Point(6, 820);
            this.btnRestart.Name = "btnRestart";
            this.btnRestart.Size = new System.Drawing.Size(128, 51);
            this.btnRestart.TabIndex = 5;
            this.btnRestart.Text = "از اول";
            this.btnRestart.UseVisualStyleBackColor = true;
            this.btnRestart.Click += new System.EventHandler(this.BtnRestart_Click);
            // 
            // btnScores
            // 
            this.btnScores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScores.Font = new System.Drawing.Font("B Badr", 18F);
            this.btnScores.ForeColor = System.Drawing.Color.DodgerBlue;
            this.btnScores.Location = new System.Drawing.Point(1102, 820);
            this.btnScores.Name = "btnScores";
            this.btnScores.Size = new System.Drawing.Size(127, 51);
            this.btnScores.TabIndex = 4;
            this.btnScores.Text = "نتایج";
            this.btnScores.UseVisualStyleBackColor = true;
            this.btnScores.Click += new System.EventHandler(this.BtnScores_Click);
            // 
            // txtAnswer
            // 
            this.txtAnswer.Location = new System.Drawing.Point(140, 820);
            this.txtAnswer.Name = "txtAnswer";
            this.txtAnswer.Size = new System.Drawing.Size(956, 51);
            this.txtAnswer.TabIndex = 1;
            // 
            // lblQuestion
            // 
            this.lblQuestion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.lblQuestion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblQuestion.Font = new System.Drawing.Font("B Badr", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblQuestion.Location = new System.Drawing.Point(6, 82);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(1052, 735);
            this.lblQuestion.TabIndex = 0;
            this.lblQuestion.Text = "پرسش\r\nQuestion\r\n";
            this.lblQuestion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tsMainMenu
            // 
            this.tsMainMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            this.tsMainMenu.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsMainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripDropDownButton1});
            this.tsMainMenu.Location = new System.Drawing.Point(0, 0);
            this.tsMainMenu.Name = "tsMainMenu";
            this.tsMainMenu.Size = new System.Drawing.Size(1840, 25);
            this.tsMainMenu.TabIndex = 1;
            this.tsMainMenu.Text = "toolStrip1";
            // 
            // toolStripDropDownButton1
            // 
            this.toolStripDropDownButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmbEdit});
            this.toolStripDropDownButton1.ForeColor = System.Drawing.Color.LightSeaGreen;
            this.toolStripDropDownButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripDropDownButton1.Image")));
            this.toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            this.toolStripDropDownButton1.Size = new System.Drawing.Size(51, 22);
            this.toolStripDropDownButton1.Text = "Menu";
            this.toolStripDropDownButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.Overlay;
            // 
            // tsmbEdit
            // 
            this.tsmbEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.tsmbEdit.ForeColor = System.Drawing.Color.MediumTurquoise;
            this.tsmbEdit.Name = "tsmbEdit";
            this.tsmbEdit.Size = new System.Drawing.Size(94, 22);
            this.tsmbEdit.Text = "Edit";
            this.tsmbEdit.Click += new System.EventHandler(this.TsmbEdit_Click);
            // 
            // tsEditText
            // 
            this.tsEditText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.tsEditText.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tsEditText.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tslblTextFont,
            this.tscbTextFont,
            this.toolStripLabel2,
            this.toolStripLabel1});
            this.tsEditText.Location = new System.Drawing.Point(0, 25);
            this.tsEditText.Name = "tsEditText";
            this.tsEditText.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tsEditText.Size = new System.Drawing.Size(1840, 25);
            this.tsEditText.TabIndex = 2;
            // 
            // tslblTextFont
            // 
            this.tslblTextFont.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(125)))), ((int)(((byte)(125)))));
            this.tslblTextFont.Margin = new System.Windows.Forms.Padding(10, 1, 0, 2);
            this.tslblTextFont.Name = "tslblTextFont";
            this.tslblTextFont.Size = new System.Drawing.Size(40, 22);
            this.tslblTextFont.Text = "Font : ";
            // 
            // tscbTextFont
            // 
            this.tscbTextFont.AutoSize = false;
            this.tscbTextFont.BackColor = System.Drawing.Color.White;
            this.tscbTextFont.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.tscbTextFont.Items.AddRange(new object[] {
            "B Badr",
            "Arial",
            "Calibri Light",
            "B Nazanin",
            "Marcellus SC"});
            this.tscbTextFont.Margin = new System.Windows.Forms.Padding(1, 0, 20, 0);
            this.tscbTextFont.Name = "tscbTextFont";
            this.tscbTextFont.Size = new System.Drawing.Size(100, 23);
            this.tscbTextFont.Text = "B Badr";
            this.tscbTextFont.SelectedIndexChanged += new System.EventHandler(this.TscbFont_Size_SelectedIndexChanged);
            this.tscbTextFont.Click += new System.EventHandler(this.TscbTextFont_Click);
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(125)))), ((int)(((byte)(125)))));
            this.toolStripLabel2.Margin = new System.Windows.Forms.Padding(0, 1, 75, 2);
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(63, 22);
            this.toolStripLabel2.Text = "Font Size : ";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(125)))), ((int)(((byte)(125)))), ((int)(((byte)(125)))));
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(79, 22);
            this.toolStripLabel1.Text = "Text Direction";
            // 
            // nudFontSize
            // 
            this.nudFontSize.Location = new System.Drawing.Point(232, 27);
            this.nudFontSize.Margin = new System.Windows.Forms.Padding(20, 3, 3, 3);
            this.nudFontSize.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.nudFontSize.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudFontSize.Name = "nudFontSize";
            this.nudFontSize.Size = new System.Drawing.Size(59, 20);
            this.nudFontSize.TabIndex = 1;
            this.nudFontSize.Value = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.nudFontSize.ValueChanged += new System.EventHandler(this.TscbFont_Size_SelectedIndexChanged);
            // 
            // btnSubmit
            // 
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.Font = new System.Drawing.Font("B Badr", 18F);
            this.btnSubmit.ForeColor = System.Drawing.Color.Maroon;
            this.btnSubmit.Location = new System.Drawing.Point(291, 948);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(1064, 81);
            this.btnSubmit.TabIndex = 3;
            this.btnSubmit.Text = "شروع";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.BtnSubmit_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblStatus.Font = new System.Drawing.Font("B Badr", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(12, 68);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(273, 865);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "به امید بهترین ها برای شما";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStatus.Click += new System.EventHandler(this.LblStatus_Click);
            // 
            // dgvScores
            // 
            this.dgvScores.AllowUserToAddRows = false;
            this.dgvScores.AllowUserToDeleteRows = false;
            this.dgvScores.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvScores.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(20)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvScores.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvScores.ColumnHeadersHeight = 50;
            this.dgvScores.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.asked_question,
            this.your_answer,
            this.correctness});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Arial Narrow", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvScores.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvScores.Location = new System.Drawing.Point(1361, 74);
            this.dgvScores.Name = "dgvScores";
            this.dgvScores.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(5);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvScores.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvScores.RowHeadersVisible = false;
            this.dgvScores.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgvScores.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.dgvScores.RowTemplate.Height = 200;
            this.dgvScores.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvScores.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.dgvScores.Size = new System.Drawing.Size(476, 859);
            this.dgvScores.TabIndex = 5;
            this.dgvScores.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvScores_CellContentClick);
            this.dgvScores.RowValidated += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvScores_RowValidated);
            // 
            // asked_question
            // 
            this.asked_question.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.asked_question.HeaderText = "سوال";
            this.asked_question.Name = "asked_question";
            this.asked_question.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // your_answer
            // 
            this.your_answer.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.your_answer.HeaderText = "جواب";
            this.your_answer.Name = "your_answer";
            this.your_answer.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            // 
            // correctness
            // 
            this.correctness.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.correctness.HeaderText = "صحت";
            this.correctness.Name = "correctness";
            this.correctness.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.correctness.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // lblScores
            // 
            this.lblScores.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblScores.Font = new System.Drawing.Font("B Badr", 18F);
            this.lblScores.ForeColor = System.Drawing.Color.Khaki;
            this.lblScores.Location = new System.Drawing.Point(1361, 950);
            this.lblScores.Name = "lblScores";
            this.lblScores.Size = new System.Drawing.Size(356, 82);
            this.lblScores.TabIndex = 6;
            this.lblScores.Text = "درست: 0";
            this.lblScores.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnUpdate
            // 
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.Font = new System.Drawing.Font("B Badr", 14F);
            this.btnUpdate.ForeColor = System.Drawing.Color.DodgerBlue;
            this.btnUpdate.Location = new System.Drawing.Point(1723, 950);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(114, 40);
            this.btnUpdate.TabIndex = 7;
            this.btnUpdate.Text = "بروزرسانی";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.BtnUpgrade_Click);
            // 
            // btnAddWord
            // 
            this.btnAddWord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddWord.Font = new System.Drawing.Font("B Badr", 14F);
            this.btnAddWord.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.btnAddWord.Location = new System.Drawing.Point(1723, 992);
            this.btnAddWord.Name = "btnAddWord";
            this.btnAddWord.Size = new System.Drawing.Size(114, 40);
            this.btnAddWord.TabIndex = 8;
            this.btnAddWord.Text = "اضافه کردن";
            this.btnAddWord.UseVisualStyleBackColor = true;
            this.btnAddWord.Click += new System.EventHandler(this.BtnAddWord_Click);
            // 
            // btnWords
            // 
            this.btnWords.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWords.Font = new System.Drawing.Font("B Badr", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnWords.ForeColor = System.Drawing.Color.Green;
            this.btnWords.Location = new System.Drawing.Point(12, 948);
            this.btnWords.Name = "btnWords";
            this.btnWords.Padding = new System.Windows.Forms.Padding(0, 5, 0, 0);
            this.btnWords.Size = new System.Drawing.Size(75, 81);
            this.btnWords.TabIndex = 9;
            this.btnWords.Text = "کلمات";
            this.btnWords.UseVisualStyleBackColor = true;
            this.btnWords.Click += new System.EventHandler(this.BtnWords_Click);
            // 
            // tglbtnRightToLeft
            // 
            this.tglbtnRightToLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.tglbtnRightToLeft.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.tglbtnRightToLeft.Location = new System.Drawing.Point(386, 25);
            this.tglbtnRightToLeft.MinimumSize = new System.Drawing.Size(45, 22);
            this.tglbtnRightToLeft.Name = "tglbtnRightToLeft";
            this.tglbtnRightToLeft.Size = new System.Drawing.Size(45, 23);
            this.tglbtnRightToLeft.TabIndex = 2;
            this.tglbtnRightToLeft.Text = "toggle_Button1";
            this.tglbtnRightToLeft.UseVisualStyleBackColor = false;
            this.tglbtnRightToLeft.CheckedChanged += new System.EventHandler(this.Toggle_Button1_CheckedChanged);
            // 
            // Menu_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(25)))), ((int)(((byte)(25)))));
            this.ClientSize = new System.Drawing.Size(1840, 1041);
            this.Controls.Add(this.btnWords);
            this.Controls.Add(this.btnAddWord);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.lblScores);
            this.Controls.Add(this.dgvScores);
            this.Controls.Add(this.tglbtnRightToLeft);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.nudFontSize);
            this.Controls.Add(this.tsEditText);
            this.Controls.Add(this.tsMainMenu);
            this.Controls.Add(this.gbQuestion);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "Menu_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Menu_Form";
            this.Load += new System.EventHandler(this.Menu_Form_Load);
            this.gbQuestion.ResumeLayout(false);
            this.gbQuestion.PerformLayout();
            this.tsMainMenu.ResumeLayout(false);
            this.tsMainMenu.PerformLayout();
            this.tsEditText.ResumeLayout(false);
            this.tsEditText.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFontSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvScores)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbQuestion;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.ToolStrip tsMainMenu;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
        private System.Windows.Forms.ToolStripMenuItem tsmbEdit;
        private System.Windows.Forms.ToolStrip tsEditText;
        private System.Windows.Forms.ToolStripComboBox tscbTextFont;
        private System.Windows.Forms.ToolStripLabel tslblTextFont;
        private System.Windows.Forms.NumericUpDown nudFontSize;
        private System.Windows.Forms.TextBox txtAnswer;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label lblStatus;
        private Custom_Controls.Toggle_Button tglbtnRightToLeft;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.Button btnScores;
        private System.Windows.Forms.DataGridView dgvScores;
        private System.Windows.Forms.Label lblScores;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.ComboBox cbLesson;
        private System.Windows.Forms.Label lblPercent;
        private System.Windows.Forms.Button btnAddWord;
        private System.Windows.Forms.Button btnWords;
        private System.Windows.Forms.ComboBox cbType;
        private System.Windows.Forms.DataGridViewTextBoxColumn asked_question;
        private System.Windows.Forms.DataGridViewTextBoxColumn your_answer;
        private System.Windows.Forms.DataGridViewCheckBoxColumn correctness;
    }
}