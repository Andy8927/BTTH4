using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai05
{
    public partial class Form1 : Form
    {
        public class SinhVien
        {
            public string MaSo { get; set; }
            public string Ten { get; set; }
            public string Khoa { get; set; }
            public double DiemTB { get; set; }
        }
        private List<SinhVien> danhSachSinhVien = new List<SinhVien>();
        public Form1()
        {
            InitializeComponent();

            dataGridView1.Columns.Add("STT", "STT");
            dataGridView1.Columns.Add("MSSV", "Mã Số SV");
            dataGridView1.Columns.Add("TenSV", "Tên Sinh Viên");
            dataGridView1.Columns.Add("Khoa", "Khoa");
            dataGridView1.Columns.Add("DiemTB", "Điểm TB");

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Event for search box
            toolStripTextBox2.TextChanged += toolStripTextBox2_TextChanged;
        }

        private void toolStripTextBox2_TextChanged(object sender, EventArgs e)
        {
            string ten = toolStripTextBox2.Text.ToLower();
            var ketQua = danhSachSinhVien
                .Where(sv => sv.Ten.ToLower().Contains(ten))
                .ToList();
            CapNhatDataGridView(ketQua);
        }

        private void thêmMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var formThem = new Form2();
            if (formThem.ShowDialog() == DialogResult.OK)
            {
                danhSachSinhVien.Add(formThem.SinhVienMoi);
                CapNhatDataGridView(danhSachSinhVien);
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            var formThem = new Form2();
            if (formThem.ShowDialog() == DialogResult.OK)
            {
                danhSachSinhVien.Add(formThem.SinhVienMoi);
                CapNhatDataGridView(danhSachSinhVien);
            }
        }
        private void CapNhatDataGridView(List<SinhVien> danhSach)
        {
            dataGridView1.Rows.Clear();
            int stt = 1;
            foreach (var sv in danhSach)
            {
                dataGridView1.Rows.Add(stt++, sv.MaSo, sv.Ten, sv.Khoa, sv.DiemTB);
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
