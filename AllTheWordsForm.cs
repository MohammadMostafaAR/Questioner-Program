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
    public partial class AllTheWordsForm : Form
    {
        public Tools tool = new Tools();
        public AllTheWordsForm()
        {
            InitializeComponent();
            cbLesson.SelectedText = "همه دروس";
        }

        private void AllTheWordsForm_Load(object sender, EventArgs e)
        {
            Fill_table(tool);
        }

        private void Fill_table(Tools tool)
        {
            dgvWords.DataSource = tool.Get_Questions(cbLesson.SelectedText);
        }

        private void cbLesson_SelectedIndexChanged(object sender, EventArgs e)
        {
            Fill_table(tool);
        }
    }
}
