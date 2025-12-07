using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form2 : Form
    {
        
        private Action<string> onSaveCallback;

        private void button1_Click(object sender, EventArgs e)
        {
            onSaveCallback?.Invoke(textBox1.Text);
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        public Form2(string initialText, Action<string> saveCallback)
        {
            InitializeComponent();
            onSaveCallback = saveCallback;
            textBox1.Text = initialText;
        }
    }
}
