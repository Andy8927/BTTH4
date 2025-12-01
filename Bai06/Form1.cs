using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.ToolTip;

namespace Bai06
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            ToolTip toolTip = new ToolTip();
            toolTip.SetToolTip(txtNguon, "Chọn tập tin nguồn để sao chép");
            toolTip.SetToolTip(txtDich, "Chọn thư mục đích để lưu tập tin");
            toolTip.SetToolTip(btnSaoChep, "Nhấn để bắt đầu sao chép tập tin");
            toolTip.SetToolTip(btnChonNguon, "Duyệt tập tin nguồn");
            toolTip.SetToolTip(btnChonDich, "Duyệt thư mục đích");
        }

        private void btnChonNguon_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                txtNguon.Text = openFileDialog.FileName;
            }
        }

        private void btnChonDich_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDialog = new FolderBrowserDialog();
            if (folderDialog.ShowDialog() == DialogResult.OK)
            {
                txtDich.Text = folderDialog.SelectedPath;
            }
        }

        private async void btnSaoChep_Click(object sender, EventArgs e)
        {
            string source = txtNguon.Text;
            string dest = txtDich.Text;

            if (!File.Exists(source))
            {
                MessageBox.Show("Tập tin nguồn không tồn tại!");
                return;
            }

            if (!Directory.Exists(dest))
            {
                MessageBox.Show("Thư mục đích không tồn tại!");
                return;
            }

            string fileName = Path.GetFileName(source);
            string destPath = Path.Combine(dest, fileName);

            label5.Text = "Đang sao chép: " + fileName;
            progressBar1.Value = 0;

            await Task.Run(() => CopyFileWithProgress(source, destPath));
        }

        private void CopyFileWithProgress(string source, string dest)
        {
            const int bufferSize = 1024 * 1024; // 1MB
            byte[] buffer = new byte[bufferSize];
            long totalBytes = new FileInfo(source).Length;
            long copiedBytes = 0;

            using (FileStream sourceStream = new FileStream(source, FileMode.Open, FileAccess.Read))
            using (FileStream destStream = new FileStream(dest, FileMode.Create, FileAccess.Write))
            {
                int bytesRead;
                while ((bytesRead = sourceStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    destStream.Write(buffer, 0, bytesRead);
                    copiedBytes += bytesRead;

                    int percent = (int)((copiedBytes * 100) / totalBytes);
                    Invoke(new Action(() => progressBar1.Value = percent));
                }
            }

            Invoke(new Action(() =>
            {
                label5.Text = "Sao chép hoàn tất!";
                MessageBox.Show("Sao chép tập tin thành công!");
            }));
        }
    }
}