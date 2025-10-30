using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Apteka
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void лекарстваToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 form2 = new Form3();
            form2.Show();
        }

        private void поставщикToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 form2 = new Form4();
            form2.Show();
        }

        private void складToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 form2 = new Form5();
            form2.Show();
        }

        private void продажиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form6 form2 = new Form6();
            form2.Show();
        }
    }
}
