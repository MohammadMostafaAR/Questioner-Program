using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace The_Ultimate_Questioner_Program
{
    public partial class AddNewWordForm : Form
    {
        protected Tools tools = new Tools();
        public AddNewWordForm()
        {
            InitializeComponent();
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            txtWord.Text = "";
            txtAnswer.Text = "";
            cbLessons.SelectedIndex = 0;
        }

        private void AddNewWordForm_Load(object sender, EventArgs e)
        {

        }

        private void BtnAddWord_Click(object sender, EventArgs e)
        {
            int id = tools.Get_Number_of_words("Arabic");
            Arabic word = new Arabic();

            word.Question = txtWord.Text;
            word.Answer = txtAnswer.Text;
            word.Classification = cbLessons.Text;
            word.ID = id+1;

            tools.Add_Question(word);
            MessageBox.Show("Success", "The Operation was successfull!", MessageBoxButtons.OK);
            txtWord.Text = "";
            txtAnswer.Text = "";
        }
    }
}
