using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Дз_2
{
    public partial class Form1 : Form
    {
        public static List<string> Components = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null) { return; }

            string item = comboBox1.SelectedItem.ToString();
            int qty = (int)numericUpDown1.Value;

            listBox1.Items.Add($"{item} x{qty}");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Form2().ShowDialog();
            UpdateItems();
        }

        private void UpdateItems()
        {
            comboBox1.Items.Clear();
            foreach (string comp in Components)
            {
                comboBox1.Items.Add(comp);
            }
        }
    }
}
