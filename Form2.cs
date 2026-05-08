using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.DataFormats;

namespace Bai05
{
    public partial class Form2 : Form
    {
        Form1 form1;
        public Form2(Form1 f1)
        {
            InitializeComponent();
            this.form1 = f1;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int ui1;
            long ui2;
            bool chan = false;
            int num = form1.a.Count;
            for (int i = 0; i < num; i++)
            {
                if (textBox1.Text.ToUpper() == form1.a[i].T1.ToUpper()) chan = true;
            }
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Vui lòng nhập lại mã hàng.", "Nhập sai!");
            }
            else if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Vui lòng nhập lại Tên SV.", "Nhập sai!");
            }
            else if (string.IsNullOrWhiteSpace(textBox3.Text) ||
                !int.TryParse(textBox3.Text, out ui1))
            {
                MessageBox.Show("Vui lòng nhập lại số lượng hàng.", "Nhập sai!");
            }
            else if (string.IsNullOrWhiteSpace(textBox4.Text) ||
                !long.TryParse(textBox4.Text, out ui2))
            {
                MessageBox.Show("Vui lòng nhập lại giá hàng.", "Nhập sai!");
            }
            else if (chan)
            {
                MessageBox.Show("Vui lòng nhập lại mã hàng.", "Bị trùng!");
            }
            else
            {
                string A1 = textBox1.Text.ToUpper();
                string A2 = textBox2.Text;
                int A3 = int.Parse(textBox3.Text);
                long A4 = long.Parse(textBox4.Text);
                string A5 = textBox5.Text;
                long AT = A3 * A4;
                form1.a.Add(new TUOP { T1 = A1, T2 = A2, T3 = A3, T4 = A4, Tong = AT, T5 = A5 });
                form1.listView2.Items.Add(new ListViewItem(new[] { A1, A2, textBox3.Text, textBox4.Text, AT.ToString(), A5 }));
                Close();
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
