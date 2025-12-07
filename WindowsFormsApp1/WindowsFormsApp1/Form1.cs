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

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private string currentFilePath = null;

        private void button1_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        textBox1.Text = File.ReadAllText(dialog.FileName);
                        currentFilePath = dialog.FileName;
                        button2.Enabled = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}");
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var editForm = new Form2(textBox1.Text, (newText) =>
            {
                
                if (!string.IsNullOrEmpty(currentFilePath))
                {
                    try
                    {
                        File.WriteAllText(currentFilePath, newText);
                        textBox1.Text = newText;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Не удалось сохранить файл: {ex.Message}");
                    }
                }
            });
            editForm.Show();
        }

        public Form1()
        {
            InitializeComponent();
        }
    }
}
