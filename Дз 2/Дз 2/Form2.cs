using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Дз_2
{
    public partial class Form2 : Form
    {
        

        public Form2()
        {
            InitializeComponent();
            foreach (string item in Form1.Components)
            {
                listBox1.Items.Add(item);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBox1.Text) && !string.IsNullOrWhiteSpace(textBox2.Text))
            {
                string item = textBox1.Text.Trim() + "|" + textBox2.Text.Trim();
                Form1.Components.Add(item);
                listBox1.Items.Add(item);
                textBox1.Clear();
                textBox2.Clear();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null && !string.IsNullOrWhiteSpace(textBox1.Text) && !string.IsNullOrWhiteSpace(textBox2.Text))
            {
                int i = listBox1.SelectedIndex;
                string Item = textBox1.Text.Trim() + "|" + textBox2.Text.Trim();

                Form1.Components[i] = Item;
                listBox1.Items[i] = Item;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                int i = listBox1.SelectedIndex;

                Form1.Components.RemoveAt(i);
                listBox1.Items.RemoveAt(i);
            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                string[] parts = listBox1.SelectedItem.ToString().Split('|');

                textBox1.Text = parts[0];
                textBox2.Text = parts.Length > 1 ? parts[1] : "";
            }
        }
    }
}
