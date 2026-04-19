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
    public partial class Form14 : Form
    {
        public Form14()
        {
            InitializeComponent();
        }

        private void Form14_Load(object sender, EventArgs e)
        {
            button3.BackColor = Color.Transparent;
            button3.ForeColor = Color.Navy;
            button1.BackColor = Color.Transparent;
            button1.ForeColor = Color.Navy;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11();
            form11.Show();

            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int score = 0;

            // Вопрос 1 (правильный: с)
            if (radioButton3.Checked)
            {
                score++;
                radioButton3.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton1.Checked) radioButton1.ForeColor = Color.Red;
                if (radioButton2.Checked) radioButton2.ForeColor = Color.Red;
            }

            // Вопрос 2 (правильный: b)
            if (radioButton6.Checked)
            {
                score++;
                radioButton6.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton4.Checked) radioButton4.ForeColor = Color.Red;
                if (radioButton5.Checked) radioButton5.ForeColor = Color.Red;
            }

            // Вопрос 3 (правильный: a)
            if (radioButton7.Checked)
            {
                score++;
                radioButton7.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton8.Checked) radioButton8.ForeColor = Color.Red;
                if (radioButton9.Checked) radioButton9.ForeColor = Color.Red;
            }

            // Вопрос 4 (правильный: b)
            if (radioButton12.Checked)
            {
                score++;
                radioButton12.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton10.Checked) radioButton10.ForeColor = Color.Red;
                if (radioButton11.Checked) radioButton11.ForeColor = Color.Red;
            }

            // Вопрос 5 (правильный: b)
            if (radioButton24.Checked)
            {
                score++;
                radioButton24.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton22.Checked) radioButton22.ForeColor = Color.Red;
                if (radioButton23.Checked) radioButton23.ForeColor = Color.Red;
            }

            // Вопрос 6 (правильный: a)
            if (radioButton19.Checked)
            {
                score++;
                radioButton19.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton21.Checked) radioButton21.ForeColor = Color.Red;
                if (radioButton20.Checked) radioButton20.ForeColor = Color.Red;
            }

            // Вопрос 7 (правильный: b)
            if (radioButton18.Checked)
            {
                score++;
                radioButton18.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton16.Checked) radioButton16.ForeColor = Color.Red;
                if (radioButton17.Checked) radioButton17.ForeColor = Color.Red;
            }

            // Вопрос 8 (правильный: b)
            if (radioButton15.Checked)
            {
                score++;
                radioButton15.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton14.Checked) radioButton14.ForeColor = Color.Red;
                if (radioButton13.Checked) radioButton13.ForeColor = Color.Red;
            }

            // Вопрос 9 (правильный: c)
            if (radioButton35.Checked)
            {
                score++;
                radioButton35.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton34.Checked) radioButton34.ForeColor = Color.Red;
                if (radioButton36.Checked) radioButton36.ForeColor = Color.Red;
            }

            // Вопрос 10 (правильный: b)
            if (radioButton33.Checked)
            {
                score++;
                radioButton33.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton31.Checked) radioButton31.ForeColor = Color.Red;
                if (radioButton32.Checked) radioButton32.ForeColor = Color.Red;
            }

            // Вопрос 11 (правильный: c)
            if (radioButton29.Checked)
            {
                score++;
                radioButton29.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton28.Checked) radioButton28.ForeColor = Color.Red;
                if (radioButton30.Checked) radioButton30.ForeColor = Color.Red;
            }

            // Вопрос 12 (правильный: a)
            if (radioButton25.Checked)
            {
                score++;
                radioButton25.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton26.Checked) radioButton26.ForeColor = Color.Red;
                if (radioButton27.Checked) radioButton27.ForeColor = Color.Red;
            }

            // Вопрос 13 (правильный: b)
            if (radioButton48.Checked)
            {
                score++;
                radioButton48.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton47.Checked) radioButton47.ForeColor = Color.Red;
                if (radioButton46.Checked) radioButton46.ForeColor = Color.Red;
            }

            // Вопрос 14 (правильный: b)
            if (radioButton45.Checked)
            {
                score++;
                radioButton45.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton44.Checked) radioButton44.ForeColor = Color.Red;
                if (radioButton43.Checked) radioButton43.ForeColor = Color.Red;
            }

            // Вопрос 15 (правильный: b)
            if (radioButton42.Checked)
            {
                score++;
                radioButton42.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton40.Checked) radioButton40.ForeColor = Color.Red;
                if (radioButton41.Checked) radioButton41.ForeColor = Color.Red;
            }

            MessageBox.Show("Ваш результат: " + score + " из 15");
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
