using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Bai05
{
    public partial class Form3 : Form
    {
        Form1 form1;
        public int ma;
        public int num;
        public Form3(Form1 f1)
        {
            InitializeComponent();
            this.form1 = f1;
            ma = form1.listView2.SelectedItems[0].Index;
            textBox1.Text = form1.a[ma].T1;
            textBox2.Text = form1.a[ma].T2;
            textBox3.Text = form1.a[ma].T3.ToString();
            textBox4.Text = form1.a[ma].T4.ToString();
            textBox5.Text = form1.a[ma].T5;
            num = form1.a.Count;
        }

        private void Form3_Load(object sender, EventArgs e)
        {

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
            for (int i = 0; i < num; i++)
            {
                if (textBox1.Text.ToUpper() == form1.a[i].T1.ToUpper() && i != ma) chan = true;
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
                form1.listView2.SelectedItems[0].SubItems[0].Text = A1;
                form1.listView2.SelectedItems[0].SubItems[1].Text = A2;
                form1.listView2.SelectedItems[0].SubItems[2].Text = textBox3.Text;
                form1.listView2.SelectedItems[0].SubItems[3].Text = textBox4.Text;
                form1.listView2.SelectedItems[0].SubItems[4].Text = (A3*A4).ToString();
                form1.listView2.SelectedItems[0].SubItems[5].Text = A5;
                form1.a[ma].T1 = A1;
                form1.a[ma].T2 = A2;
                form1.a[ma].T3 = A3;
                form1.a[ma].T4 = A4;
                form1.a[ma].T5 = A5;
                Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (form1.listView2.SelectedItems[0] != null)
            {
                form1.listView2.SelectedItems[0].Remove();
                for (int g = ma; g < num; g++)
                {
                    if (g != num-1) form1.a[g] = form1.a[g + 1];
                }
                Close();
            }
        }
    }
}
