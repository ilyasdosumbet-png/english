using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace english
{
    public partial class Form3 : Form
    {
        string IIN;
        string PASSWORD;
        public Form3()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {
            IIN = textBox1.Text;
            PASSWORD = textBox2.Text;
            if (textBox1.Text == IIN && textBox2.Text == PASSWORD)
            {
                Form4 form4 = new Form4();
                form4.Show();

                this.Hide();
                return;
            }
            else if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            

            else if (textBox1.Text.Length != 12 || !textBox1.Text.All(char.IsDigit))
            {
                MessageBox.Show("ИИН должен содержать ровно 12 цифр!");
                return;
            }


            else if (textBox2.Text.Length < 8 || textBox2.Text.Length > 12)
            {
                MessageBox.Show("Пароль должен быть от 8 до 12 символов!");
                return;
            }
            else
            {
                MessageBox.Show("Пароль или иин не верный");
                return;
            }
            
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            label4.BackColor = Color.Transparent;
        }
    }
}
