using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace english
{

    public partial class Form1 : Form
    {
        string iin;
        string password;
        string IIN;
        string PASSWORD;
        public Form1()
        {
            InitializeComponent();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            label4.BackColor = Color.Transparent;
            label5.BackColor = Color.Transparent;

            
        }

        

        private void label4_Click(object sender, EventArgs e)
        {
            iin = textBox1.Text;
            password = textBox2.Text;

            
            if (string.IsNullOrWhiteSpace(iin) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            
            if (iin.Length != 12 || !iin.All(char.IsDigit))
            {
                MessageBox.Show("ИИН должен содержать ровно 12 цифр!");
                return;
            }

            
            if (password.Length < 8 || password.Length > 12)
            {
                MessageBox.Show("Пароль должен быть от 8 до 12 символов!");
                return;
            }


            
            IIN = iin;
            PASSWORD = password;

            
            Form2 form2 = new Form2();
            form2.Show();

            this.Hide(); 
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            if (IIN == null || PASSWORD == null)
            {
                MessageBox.Show("Сначала зарегистрируйтесь!");
                return;
            }
            else
            {
                Form3 form3 = new Form3();
                form3.Show();

                this.Hide();
            }

            
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
