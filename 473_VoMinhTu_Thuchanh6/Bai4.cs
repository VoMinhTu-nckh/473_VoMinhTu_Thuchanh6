using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace _473_VoMinhTu_Thuchanh6.Bai1
{
    public partial class Bai4 : Form
    {
        string path = Application.StartupPath + "/NhanVien.txt";
        public Bai4()
        {
            InitializeComponent();
            lstVwNV.View = View.Details;
            lstVwNV.FullRowSelect = true;
            lstVwNV.GridLines = true;
        }

        private void Bai4_Load(object sender, EventArgs e)
        {
            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);
                lstVwNV.Items.Clear();
                foreach (string line in lines)
                {
                    string[] rows = line.Split('|');
                    if (rows.Length >= 6)
                    {
                        ListViewItem item = new ListViewItem(rows[0]);
                        item.SubItems.Add(rows[1]);
                        item.SubItems.Add(rows[2]);
                        item.SubItems.Add(rows[3]);
                        item.SubItems.Add(rows[4]);
                        item.SubItems.Add(rows[5]);
                        lstVwNV.Items.Add(item);
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string[] temp = new string[lstVwNV.Items.Count];
            for (int i = 0; i < lstVwNV.Items.Count; i++)
            {
                temp[i] = lstVwNV.Items[i].SubItems[0].Text + "|" +
                          lstVwNV.Items[i].SubItems[1].Text + "|" +
                          lstVwNV.Items[i].SubItems[2].Text + "|" +
                          lstVwNV.Items[i].SubItems[3].Text + "|" +
                          lstVwNV.Items[i].SubItems[4].Text + "|" +
                          lstVwNV.Items[i].SubItems[5].Text;
            }
            File.WriteAllLines(path, temp);
            MessageBox.Show("Đã lưu dữ liệu thành công!");
        }

        private void lstVwNV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstVwNV.SelectedItems.Count > 0)
            {
                ListViewItem item = lstVwNV.SelectedItems[0];
                txtmanv.Text = item.SubItems[0].Text;
                txthoten.Text = item.SubItems[1].Text;
                dtngaysinh.Text = item.SubItems[2].Text;
                cmbtrinhdo.Text = item.SubItems[3].Text;
                cmbchucvu.Text = item.SubItems[4].Text;
                cmbphongban.Text = item.SubItems[5].Text;
            }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            txtmanv.Clear();
            txthoten.Clear();
            dtngaysinh.Value = DateTime.Now;
            cmbtrinhdo.SelectedIndex = -1;
            cmbchucvu.SelectedIndex = -1;
            cmbphongban.SelectedIndex = -1;
            txtmanv.Focus();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtmanv.Text)) return;
            ListViewItem item = new ListViewItem(txtmanv.Text);
            item.SubItems.Add(txthoten.Text);
            item.SubItems.Add(dtngaysinh.Text);
            item.SubItems.Add(cmbtrinhdo.Text);
            item.SubItems.Add(cmbchucvu.Text);
            item.SubItems.Add(cmbphongban.Text);
            lstVwNV.Items.Add(item);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lstVwNV.SelectedItems.Count > 0)
            {
                lstVwNV.Items.Remove(lstVwNV.SelectedItems[0]);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
