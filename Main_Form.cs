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
    public partial class Main_Form : Form
    {
        public Main_Form()
        {
            InitializeComponent();
        }

        private void TsbClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            Menu_Form menu = new Menu_Form();
            Hide();
            menu.ShowDialog();
            Show();
        }
    }
}
