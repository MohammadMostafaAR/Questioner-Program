using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace The_Ultimate_Questioner_Program
{
    public partial class Menu_Form : Form
    {
        protected Tools tools = new Tools();
        public string topic = "";
        public int right_answers = 0;
        public Menu_Form()
        {
            InitializeComponent();
            tsEditText.Visible = false;
            nudFontSize.Visible = false;
            tglbtnRightToLeft.Visible = false;
            txtAnswer.Enabled = false;

        }

        private void ToolStripSplitButton1_ButtonClick(object sender, EventArgs e)
        {

        }

        private void TsmbEdit_Click(object sender, EventArgs e)
        {
            if (tsEditText.Visible == false)
            {
                tsmbEdit.Checked = true;
                tsmbEdit.CheckState = CheckState.Checked;
                nudFontSize.Visible = true;
                tglbtnRightToLeft.Visible = true;
                tsEditText.Visible = true;
            }
            else if (tsEditText.Visible == true)
            {
                tsmbEdit.Checked = false;
                tsmbEdit.CheckState = CheckState.Unchecked;
                tsEditText.Visible = false;
                tglbtnRightToLeft.Visible = false;
                nudFontSize.Visible = false;
            }
        }

        private void TscbFont_Size_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblQuestion.Font = new System.Drawing.Font(tscbTextFont.Text, (int)nudFontSize.Value);
            txtAnswer.Font = new System.Drawing.Font(tscbTextFont.Text, (int)nudFontSize.Value);
            lblStatus.Font = new System.Drawing.Font(tscbTextFont.Text, (int)nudFontSize.Value);
            //dgvScores.Font = new System.Drawing.Font(tscbTextFont.Text, (int)nudFontSize.Value);
        }

        private void Menu_Form_Load(object sender, EventArgs e)
        {
            lblQuestion.Font = new System.Drawing.Font(tscbTextFont.Text, (int)nudFontSize.Value);
            txtAnswer.Font = new System.Drawing.Font(tscbTextFont.Text, (int)nudFontSize.Value);
            lblStatus.Font = new System.Drawing.Font(tscbTextFont.Text, (int)nudFontSize.Value);
            btnSubmit.Font = new System.Drawing.Font(tscbTextFont.Text, (int)nudFontSize.Value);
            Topic_Form topic_Form = new Topic_Form();
            this.Enabled = false;
            topic_Form.ShowDialog();
            this.Enabled = true;
            //dgvScores.RowHeight = 50px;
        }

        private void Toggle_Button1_CheckedChanged(object sender, EventArgs e)
        {
            if (tglbtnRightToLeft.Checked)
            {
                txtAnswer.RightToLeft = RightToLeft.Yes;
            }
            else if (!tglbtnRightToLeft.Checked)
            {
                txtAnswer.RightToLeft = RightToLeft.No;

            }
        }
        public Arabic Arabic_question = new Arabic();
        public English English_question = new English();
        public Mathematic Math_question = new Mathematic();
        public Literature Literature_question = new Literature();
        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (btnSubmit.Text == "شروع")
            {
                tools.Get_Questions(cbLesson.Text, topic, cbType.Text);
                txtAnswer.Text = "";
                txtAnswer.Enabled = true;
                if (topic == "Arabic")
                {
                    Arabic arabic = new Arabic();
                    Arabic_question = tools.Ask_Questions(arabic, lblQuestion.Text, txtAnswer.Text);
                    lblQuestion.Text = Arabic_question.Question;
                }
                else if (topic == "English")
                {
                    English english = new English();
                    English_question = tools.Ask_Questions(english, lblQuestion.Text, txtAnswer.Text);
                    lblQuestion.Text = English_question.Question;
                }
                else if (topic == "Math")
                {
                    Mathematic mathematic = new Mathematic();
                    Math_question = tools.Ask_Questions(mathematic, lblQuestion.Text, txtAnswer.Text);
                    lblQuestion.Text = Math_question.Question;
                }
                else if (topic == "Literature")
                {
                    Literature literature = new Literature();
                    Literature_question = tools.Ask_Questions(literature, lblQuestion.Text, txtAnswer.Text);
                    lblQuestion.Text = Literature_question.Question;
                }
                btnSubmit.Text = "بررسی";
                lblStatus.ForeColor = Color.White;
                lblStatus.Text = "ترجمه عبارت بالا را بنویسید";

                cbLesson.Enabled = false;
                cbType.Enabled = false;
            }
            else if (btnSubmit.Text == "بعدی")
            {
                txtAnswer.Enabled = true;
                lblStatus.ForeColor = Color.White;
                lblStatus.Text = "ترجمه عبارت بالا را بنویسید";
                txtAnswer.Text = "";
                if (topic == "Arabic")
                {
                    Arabic arabic = new Arabic();
                    Arabic_question = tools.Ask_Questions(arabic, lblQuestion.Text, txtAnswer.Text);
                    if (Arabic_question == null)
                    {
                        MessageBox.Show("سوالات این درس تمام شد. چناجنه قصد ادامه پرسش دارید درس انتخابی را عوض کنید", "سوالات تمام شد!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        lblQuestion.Text = Arabic_question.Question;
                        btnSubmit.Text = "بررسی";
                        gbQuestion.Text = $"سوال { tools.Question_Number}";

                    }
                }
                else if (topic == "English")
                {
                    English english = new English();
                    English_question = tools.Ask_Questions(english, lblQuestion.Text, txtAnswer.Text);
                    if (English_question == null)
                    {
                        MessageBox.Show("سوالات این درس تمام شد. چناجنه قصد ادامه پرسش دارید درس انتخابی را عوض کنید", "سوالات تمام شد!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        lblQuestion.Text = English_question.Question;
                        btnSubmit.Text = "بررسی";
                        gbQuestion.Text = $"سوال { tools.Question_Number}";

                    }
                }
                else if (topic == "Math")
                {
                    Mathematic mathematic = new Mathematic();
                    Math_question = tools.Ask_Questions(mathematic, lblQuestion.Text, txtAnswer.Text);
                    if (Math_question == null)
                    {
                        MessageBox.Show("سوالات این درس تمام شد. چناجنه قصد ادامه پرسش دارید درس انتخابی را عوض کنید", "سوالات تمام شد!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        lblQuestion.Text = Math_question.Question;
                        btnSubmit.Text = "بررسی";
                        gbQuestion.Text = $"سوال { tools.Question_Number}";

                    }
                }
                else if (topic == "Literature")
                {
                    Literature literature = new Literature();
                    Literature_question = tools.Ask_Questions(literature, lblQuestion.Text, txtAnswer.Text);
                    if (Literature_question == null)
                    {
                        MessageBox.Show("سوالات این درس تمام شد. چناجنه قصد ادامه پرسش دارید درس انتخابی را عوض کنید", "سوالات تمام شد!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        lblQuestion.Text = Literature_question.Question;
                        btnSubmit.Text = "بررسی";
                        gbQuestion.Text = $"سوال { tools.Question_Number}";

                    }
                }
            }
            else if (btnSubmit.Text == "بررسی")
            {
                txtAnswer.Enabled = false;
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(dgvScores);
                row.Cells[0].Value = lblQuestion.Text;
                row.Cells[1].Value = txtAnswer.Text;
                if (topic == "Arabic")
                {
                    if (txtAnswer.Text == Arabic_question.Answer)
                    {
                        lblStatus.ForeColor = Color.Green;
                        lblStatus.Text = "درست جواب دادید!";
                        row.Cells[2].Value = true;
                    }
                    else
                    {
                        lblStatus.ForeColor = Color.Red;
                        lblStatus.Text = $"نادرست است\nجواب درست \n({Arabic_question.Answer})\n است";
                        row.Cells[2].Value = false;
                    }
                }
                else if (topic == "English")
                {
                    if (txtAnswer.Text == English_question.Answer)
                    {
                        lblStatus.ForeColor = Color.Green;
                        lblStatus.Text = "درست جواب دادید!";
                        row.Cells[2].Value = true;
                    }
                    else
                    {
                        lblStatus.ForeColor = Color.Red;
                        lblStatus.Text = $"نادرست است\nجواب درست {English_question.Answer} است";
                        row.Cells[2].Value = false;
                    }
                }
                else if (topic == "Math")
                {
                    if (txtAnswer.Text == Math_question.Answer)
                    {
                        lblStatus.ForeColor = Color.Green;
                        lblStatus.Text = "درست جواب دادید!";
                        row.Cells[2].Value = true;
                    }
                    else
                    {
                        lblStatus.ForeColor = Color.Red;
                        lblStatus.Text = $"نادرست است\nجواب درست {Math_question.Answer} است";
                        row.Cells[2].Value = false;
                    }
                }
                else if (topic == "Literature")
                {
                    if (txtAnswer.Text == Literature_question.Answer)
                    {
                        lblStatus.ForeColor = Color.Green;
                        lblStatus.Text = "درست جواب دادید!";
                        row.Cells[2].Value = true;
                    }
                    else
                    {
                        lblStatus.ForeColor = Color.Red;
                        lblStatus.Text = $"نادرست است\nجواب درست {Literature_question.Answer} است";
                        row.Cells[2].Value = false;
                    }
                }
                btnSubmit.Text = "بعدی";
                dgvScores.Rows.Add(row);
                Update_Scores();
            }


        }
        private void Update_Scores()
        {
            right_answers = GetScores();
            lblScores.Text = $"درست:{right_answers}";
            int percent = GetPercent();
            lblPercent.Text = $"{percent}%";
            if (percent <= 50)
            {
                lblPercent.ForeColor = Color.Crimson;
            }
            else if (percent <= 100)
            {
                lblPercent.ForeColor = Color.SpringGreen;
            }
            else if (percent <= 10)
            {
                lblPercent.ForeColor = Color.Brown;
            }
        }
        public int GetPercent()
        {
            if (tools.Question_Number == 0)
            {
                return 0;
            }
            else
            {
                return ((GetScores() * 100) / tools.Question_Number);

            }
        }
        public int GetScores()
        {
            List<string> list_of_scores = new List<string>();
            foreach (DataGridViewRow item in dgvScores.Rows)
            {
                if (item.Cells.Count >= 2 && //atleast two columns
                    item.Cells[1].Value != null) //value is not null
                {
                    list_of_scores.Add(item.Cells[2].Value.ToString());
                }
            }

            var final_resault = (from m in list_of_scores
                                 where m == "True"
                                 select m).ToArray();
            return final_resault.Count();
        }
        private void BtnScores_Click(object sender, EventArgs e)
        {
            Update_Scores();
        }

        private void DgvScores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Update_Scores();
        }

        private void DgvScores_RowValidated(object sender, DataGridViewCellEventArgs e)
        {
            Update_Scores();
        }

        private void BtnUpgrade_Click(object sender, EventArgs e)
        {
            Update_Scores();
        }

        private void BtnRestart_Click(object sender, EventArgs e)
        {
            Restart();
        }

        private void Restart()
        {
            cbLesson.Enabled = true;
            cbType.Enabled = true;
            lblQuestion.Text = "پرسش\nQuestion";
            txtAnswer.Text = "";
            tools.Question_Number = 0;
            right_answers = 0;
            gbQuestion.Text = "سوال";
            lblScores.Text = "درست: 0";
            btnSubmit.Text = "شروع";
            lblStatus.Text = "به امید بهترین ها برای شما";
            txtAnswer.Enabled = false;
            lblStatus.ForeColor = Color.White;
            dgvScores.Rows.Clear();
            Update_Scores();
        }

        private void CbLesson_SelectedIndexChanged(object sender, EventArgs e)
        {
            Restart();

        }

        private void BtnAddWord_Click(object sender, EventArgs e)
        {
            AddNewWordForm addNewWordForm = new AddNewWordForm();
            addNewWordForm.ShowDialog();
        }

        private void TscbTextFont_Click(object sender, EventArgs e)
        {

        }

        private void BtnWords_Click(object sender, EventArgs e)
        {
            AllTheWordsForm form = new AllTheWordsForm();
            form.Show();
        }

        private void LblStatus_Click(object sender, EventArgs e)
        {

        }
    }
}
