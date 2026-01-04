using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab5_NT106
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void btn_SetUp_Click(object sender, EventArgs e)
        {
            AppPassword f = new AppPassword();
            f.Show();
        }

        private void btn_Bai1_Click(object sender, EventArgs e)
        {
            Bai1.Bai1 f1 = new();
            f1.Show();
        }

        private void btn_Bai2_Click(object sender, EventArgs e)
        {
            Bai2.Bai2 f2 = new();
            f2.Show();
        }

        private void btn_Bai3_Click(object sender, EventArgs e)
        {
            Bai3.Bai3 f3 = new();
            f3.Show();
        }

        private void btn_Bai4_Click(object sender, EventArgs e)
        {
            Bai4.Bai4 f4 = new();
            f4.Show();
        }

        private void btn_Bai5_Click(object sender, EventArgs e)
        {
            Bai5.Bai5 f5 = new();
            f5.Show();
        }

        private void btn_Bai6_Click(object sender, EventArgs e)
        {
            Bai6.Bai6 f6 = new();
            f6.Show();
        }
    }
}
