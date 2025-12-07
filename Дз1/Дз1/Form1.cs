using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Дз1
{

    public partial class Form1 : Form
    {
        public Form1()
        {
            var btn = new Button
            {
                Text = "Новое окно поиска",
                Location = new System.Drawing.Point(20, 20),
                Size = new System.Drawing.Size(150, 30)
            };
            btn.Click += (s, e) => new SearchForm().Show(); // немодально

            this.Text = "Главное окно";
            this.Size = new System.Drawing.Size(200, 100);
            this.Controls.Add(btn);
        }
    }
    public class SearchForm : Form
{
    private TextBox txtFolder = new TextBox { Left = 100, Top = 10, Width = 250 };
    private TextBox txtMask = new TextBox { Left = 100, Top = 40, Width = 150 };
    private Button btnBrowse = new Button { Text = "Папка", Left = 10, Top = 8, Width = 80 };
    private Button btnSearch = new Button { Text = "Найти", Left = 260, Top = 40, Width = 90 };
    private ListBox listBox = new ListBox { Left = 10, Top = 80, Width = 340, Height = 200 };

    public SearchForm()
    {
        btnBrowse.Click += (s, e) =>
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                    txtFolder.Text = fbd.SelectedPath;
            }
        };

        btnSearch.Click += (s, e) =>
        {
            listBox.Items.Clear();
            string folder = txtFolder.Text;
            string mask = string.IsNullOrWhiteSpace(txtMask.Text) ? "*.*" : txtMask.Text;

            if (!Directory.Exists(folder))
            {
                MessageBox.Show("Папка не существует.");
                return;
            }

            try
            {
                foreach (string file in Directory.GetFiles(folder, mask))
                {
                    listBox.Items.Add(file);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        };

        this.Text = "Поиск файлов";
        this.Size = new System.Drawing.Size(370, 330);
        this.Controls.AddRange(new Control[] { txtFolder, txtMask, btnBrowse, btnSearch, listBox });

        // Подсказки
        txtMask.Text = "*.doc";
    }
}
}
