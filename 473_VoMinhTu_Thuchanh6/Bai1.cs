using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _473_VoMinhTu_Thuchanh6.Bai1
{
    public partial class Bai1 : Form
    {
        public Bai1()
        {
            InitializeComponent();
        }
        private Form currentchildForm;
        private void OpenChildForm(Form childForm)
        {
            if (currentchildForm != null)
            {
                currentchildForm.Close();
            }
            currentchildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            pnlForm.Controls.Add(childForm);
            pnlForm.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Bai2());
            label1.Text= btn1.Text;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Bai4());
            label1.Text = btn3.Text;
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            OpenChildForm(new Bai1());
            label1.Text = "Home";
        }
    }
}
