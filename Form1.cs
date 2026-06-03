using System;
using System.Windows.Forms;

namespace FormCalc
{
    public partial class Form1 : Form
    {

        float num, ans;
        int count;

        public Form1()
        {
            InitializeComponent();
        }

        public void enable(Button on)
        {
            textBox1.Enabled = true;
            b0.Enabled = true;
            b1.Enabled = true;
            b2.Enabled = true;
            b3.Enabled = true;
            b4.Enabled = true;
            b5.Enabled = true;
            b6.Enabled = true;
            b7.Enabled = true;
            b8.Enabled = true;
            b9.Enabled = true;
            add.Enabled = true;
            sub.Enabled = true;
            mul.Enabled = true;
            div.Enabled = true;
            point.Enabled = true;
            backspace.Enabled = true;
            clear.Enabled = true;
            result.Enabled = true;
            off.Show();
        }

        public void disable()
        {
            textBox1.Enabled = false;
            b0.Enabled = false;
            b1.Enabled = false;
            b2.Enabled = false;
            b3.Enabled = false;
            b4.Enabled = false;
            b5.Enabled = false;
            b6.Enabled = false;
            b7.Enabled = false;
            b8.Enabled = false;
            b9.Enabled = false;
            add.Enabled = false;
            sub.Enabled = false;
            mul.Enabled = false;
            div.Enabled = false;
            point.Enabled = false;
            backspace.Enabled = false;
            clear.Enabled = false;
            result.Enabled = false;
            off.Hide();
        }
        private void b1_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "1";
        }

        private void b2_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "2";
        }

        private void b3_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "3";
        }

        private void b4_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "4";
        }

        private void b5_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "5";
        }

        private void b6_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "6";
        }

        private void b7_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "7";
        }

        private void b8_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "8";
        }

        private void b9_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "9";
        }

        private void b0_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "0";
        }
        private void add_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                num = float.Parse(textBox1.Text);
                textBox1.Clear();
                count = 1;
            }
        }

        private void sub_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                num = float.Parse(textBox1.Text);
                textBox1.Clear();
                count = 2;
            }
        }

        private void mul_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                num = float.Parse(textBox1.Text);
                textBox1.Clear();
                count = 3;
            }
        }

        private void div_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                num = float.Parse(textBox1.Text);
                textBox1.Clear();
                count = 4;
            }
        }
        private void button15_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.Contains(","))
            {
                textBox1.Text = textBox1.Text + ",";
            }
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                textBox1.Text = textBox1.Text.Substring(0, textBox1.Text.Length - 1);
            }
        }
        private void button17_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }
        private void off_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void result_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                compute();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        public void compute()
        {
            float secondNum = float.Parse(textBox1.Text);

            switch (count)
            {
                case 1:
                    ans = num + secondNum;
                    textBox1.Text = ans.ToString();
                    break;
                case 2:
                    ans = num - secondNum;
                    textBox1.Text = ans.ToString();
                    break;
                case 3:
                    ans = num * secondNum;
                    textBox1.Text = ans.ToString();
                    break;
                case 4:
                    if (secondNum != 0)
                    {
                        ans = num / secondNum;
                        textBox1.Text = ans.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка: деление на ноль!");
                    }
                    break;
            }
        }
    }
}