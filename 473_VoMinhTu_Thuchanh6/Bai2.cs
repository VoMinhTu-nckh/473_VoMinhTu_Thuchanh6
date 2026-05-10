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
using OfficeOpenXml;
namespace _473_VoMinhTu_Thuchanh6.Bai1
{
    public partial class Bai2 : Form
    {
        public Bai2()
        {
            InitializeComponent();
            ExcelPackage.License.SetNonCommercialPersonal("SinhVien");
        }
        private void InitColumns()
        {
            dgvData.DataSource = null;
            dgvData.Rows.Clear();
            dgvData.Columns.Clear();
            dgvData.Columns.Add("MaNV", "Mã Nhân Viên");
            dgvData.Columns.Add("TenNV", "Tên Nhân Viên");
            dgvData.Columns.Add("GioiTinh", "Giới Tính");
            dgvData.Columns.Add("NgaySinh", "Ngày Sinh");
            dgvData.Columns.Add("DiaChi", "Địa Chỉ");
            dgvData.Columns.Add("DienThoai", "Số Điện Thoại");
        }
        private void Bai2_Load(object sender, EventArgs e)
        {
            InitColumns();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (radNam.Checked)
            {
                 dgvData.Rows.Add(txtMa.Text, txtTen.Text, "Nam", dtpNgaysinh.Value.ToShortDateString(), txtDiachi.Text, txtSdt.Text);
            }
            else if(radNu.Checked)
            {
                 dgvData.Rows.Add(txtMa.Text, txtTen.Text, "Nữ", dtpNgaysinh.Value.ToShortDateString(), txtDiachi.Text, txtSdt.Text);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvData.SelectedRows[0];
                row.Cells["MaNV"].Value = txtMa.Text;
                row.Cells["TenNV"].Value = txtTen.Text;
                row.Cells["GioiTinh"].Value = radNam.Checked ? "Nam" : "Nữ";
                row.Cells["NgaySinh"].Value = dtpNgaysinh.Value.ToShortDateString();
                row.Cells["DiaChi"].Value = txtDiachi.Text;
                row.Cells["DienThoai"].Value = txtSdt.Text;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count > 0)
            {
                dgvData.Rows.RemoveAt(dgvData.SelectedRows[0].Index);
            }
        }
        private void ExportExcel(string path)
        {
            using (ExcelPackage pck = new ExcelPackage())
            {
                ExcelWorksheet ws = pck.Workbook.Worksheets.Add("Sheet1");
                for (int i = 0; i < dgvData.Columns.Count; i++)
                {
                    ws.Cells[1, i + 1].Value = dgvData.Columns[i].HeaderText;
                }
                for (int i = 0; i < dgvData.Rows.Count; i++)
                {
                    if (dgvData.Rows[i].IsNewRow) continue;
                    for (int j = 0; j < dgvData.Columns.Count; j++)
                    {
                        ws.Cells[i + 2, j + 1].Value = dgvData.Rows[i].Cells[j].Value?.ToString();
                    }
                }
                ws.Cells.AutoFitColumns();
                using (FileStream fs = new FileStream(path, FileMode.Create))
                {
                    pck.SaveAs(fs);
                }
            }
        }
        private void ImportExcel(string path)
        {
            using (ExcelPackage excelPackage = new ExcelPackage(new FileInfo(path)))
            {
                ExcelWorksheet ws = excelPackage.Workbook.Worksheets[0];
                InitColumns();
                for (int i = ws.Dimension.Start.Row + 1; i <= ws.Dimension.End.Row; i++)
                {
                    List<string> listRow = new List<string>();
                    for (int j = ws.Dimension.Start.Column; j <= ws.Dimension.End.Column; j++)
                    {
                        listRow.Add(ws.Cells[i, j].Value?.ToString() ?? "");
                    }
                    dgvData.Rows.Add(listRow.ToArray());
                }
            }
        }
        private void btnExport_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog= new SaveFileDialog();
            saveFileDialog.Title = "Export Excel";
            saveFileDialog.Title = "Export Excel";
            saveFileDialog.Filter = "Excel Files|*.xlsx";
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExportExcel(saveFileDialog.FileName);
                    MessageBox.Show("Export thành công!");
                }
                catch (Exception ex) { 
                    MessageBox.Show("xuất file không thành công, lỗi: "+ex.Message);
                }

            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Import Excel";
            openFileDialog.Filter = "Excel Files|*.xlsx";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ImportExcel(openFileDialog.FileName);
                    MessageBox.Show("Import thành công!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Nhập file không thành công, lỗi: " + ex.Message);
                }

            }
        }
    }
}
