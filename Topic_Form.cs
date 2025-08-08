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
    public partial class Topic_Form : Form
    {
        public Topic_Form()
        {
            InitializeComponent();
        }

        private void BtnArabi_Click(object sender, EventArgs e)
        {
            var main = Application.OpenForms.OfType<Menu_Form>().First();
            main.topic = "Arabic";
            Close();
        }

        private void BtnEnglish_Click(object sender, EventArgs e)
        {
            var main = Application.OpenForms.OfType<Menu_Form>().First();
            main.topic = "English";
            Close();
        }

        private void BtnMath_Click(object sender, EventArgs e)
        {
            var main = Application.OpenForms.OfType<Menu_Form>().First();
            main.topic = "Math";
            Close();

        }

        private void Topic_Form_Load(object sender, EventArgs e)
        {

        }

        private void btnLiterature_Click(object sender, EventArgs e)
        {
            var main = Application.OpenForms.OfType<Menu_Form>().First();
            main.topic = "Literature";
            Close();
        }
    }
}
