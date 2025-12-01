using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai04
{
    public partial class Form1 : Form
    {
        private FontStyle curstyle = FontStyle.Regular;
        private string currentFilePath = "";
        public Form1()
        {
            InitializeComponent();

            foreach(FontFamily ff in FontFamily.Families)
            {
                comboBox1.Items.Add(ff.Name);
            }

            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };

            foreach(int s in sizes)
            {
                comboBox2.Items.Add(s.ToString());
            }

            comboBox1.SelectedItem = "Tahoma";
            comboBox2.SelectedItem = "14";

            richTextBox1.Font = new Font("Tahoma", 14);
        }

        private void địnhDạngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDialog = new FontDialog();
            fontDialog.Font = richTextBox1.Font;
            if (fontDialog.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.Font = fontDialog.Font;
            }
        }

        private void ChangeFont(FontStyle style)
        {
            Font currentFont = richTextBox1.SelectionFont;
            FontStyle newStyle = currentFont.Style ^ style;
            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
        }

        private void tạoVănBảnMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            comboBox1.Text = "Tahoma";
            comboBox2.Text = "14";
            richTextBox1.Font = new Font("Tahoma", 14);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null && comboBox2.SelectedItem != null)
            {
                string fontName = comboBox1.SelectedItem.ToString();
                float fontSize = float.Parse(comboBox2.SelectedItem.ToString());
                richTextBox1.Font = new Font(fontName, fontSize, curstyle);
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null && comboBox2.SelectedItem != null)
            {
                string fontName = comboBox1.SelectedItem.ToString();
                float fontSize = float.Parse(comboBox2.SelectedItem.ToString());
                richTextBox1.Font = new Font(fontName, fontSize, curstyle);
            }
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Rich Text Format|*.rtf|Text File|*.txt";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (openFileDialog.FileName.EndsWith(".rtf"))
                    richTextBox1.LoadFile(openFileDialog.FileName);
                else
                    richTextBox1.Text = File.ReadAllText(openFileDialog.FileName);
            }
        }

        private void lưuNộiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Rich Text Format|*.rtf";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SaveFile(saveFileDialog.FileName);
                    currentFilePath = saveFileDialog.FileName;
                    MessageBox.Show("Lưu văn bản thành công!");
                }
            }
            else
            {
                richTextBox1.SaveFile(currentFilePath);
                MessageBox.Show("Lưu văn bản thành công!");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ChangeFont(FontStyle.Bold);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ChangeFont(FontStyle.Italic);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ChangeFont(FontStyle.Underline);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            comboBox1.Text = "Tahoma";
            comboBox2.Text = "14";
            richTextBox1.Font = new Font("Tahoma", 14);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Rich Text Format|*.rtf";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    richTextBox1.SaveFile(saveFileDialog.FileName);
                    currentFilePath = saveFileDialog.FileName;
                    MessageBox.Show("Lưu văn bản thành công!");
                }
            }
            else
            {
                richTextBox1.SaveFile(currentFilePath);
                MessageBox.Show("Lưu văn bản thành công!");
            }
        }

        private void thoátToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
