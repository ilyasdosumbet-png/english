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
    public partial class Form12 : Form
    {
        public Form12()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton44_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11();
            form11.Show();

            this.Hide();
        }

        private void Form12_Load(object sender, EventArgs e)
        {
            button3.BackColor = Color.Transparent;
            button3.ForeColor = Color.Navy;
            button1.BackColor = Color.Transparent;
            button1.ForeColor = Color.Navy;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int score = 0;

            // Вопрос 1 (правильный: b)
            if (radioButton2.Checked) { 
                score++;
                radioButton2.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton1.Checked) radioButton1.ForeColor = Color.Red;
                if (radioButton3.Checked) radioButton3.ForeColor = Color.Red;
            }

            // Вопрос 2 (правильный: c)
            if (radioButton5.Checked)
            {
                score++;
                radioButton5.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton4.Checked) radioButton4.ForeColor = Color.Red;
                if (radioButton6.Checked) radioButton6.ForeColor = Color.Red;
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

            // Вопрос 5 (правильный: a)
            if (radioButton22.Checked)
            {
                score++;
                radioButton22.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton23.Checked) radioButton23.ForeColor = Color.Red;
                if (radioButton24.Checked) radioButton24.ForeColor = Color.Red;
            }

            // Вопрос 6 (правильный: b)
            if (radioButton21.Checked)
            {
                score++;
                radioButton21.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton19.Checked) radioButton19.ForeColor = Color.Red;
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

            // Вопрос 8 (правильный: c)
            if (radioButton14.Checked)
            {
                score++;
                radioButton14.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton15.Checked) radioButton15.ForeColor = Color.Red;
                if (radioButton13.Checked) radioButton13.ForeColor = Color.Red;
            }

            // Вопрос 9 (правильный: b)
            if (radioButton36.Checked)
            {
                score++;
                radioButton36.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton34.Checked) radioButton34.ForeColor = Color.Red;
                if (radioButton35.Checked) radioButton35.ForeColor = Color.Red;
            }

            // Вопрос 10 (правильный: c)
            if (radioButton32.Checked)
            {
                score++;
                radioButton32.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton31.Checked) radioButton31.ForeColor = Color.Red;
                if (radioButton33.Checked) radioButton33.ForeColor = Color.Red;
            }

            // Вопрос 11 (правильный: b)
            if (radioButton30.Checked)
            {
                score++;
                radioButton30.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton28.Checked) radioButton28.ForeColor = Color.Red;
                if (radioButton29.Checked) radioButton29.ForeColor = Color.Red;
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

            // Вопрос 14 (правильный: a)
            if (radioButton43.Checked)
            {
                score++;
                radioButton43.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton44.Checked) radioButton44.ForeColor = Color.Red;
                if (radioButton45.Checked) radioButton45.ForeColor = Color.Red;
            }

            // Вопрос 15 (правильный: c)
            if (radioButton41.Checked)
            {
                score++;
                radioButton41.ForeColor = Color.Green;
            }
            else
            {
                if (radioButton42.Checked) radioButton42.ForeColor = Color.Red;
                if (radioButton40.Checked) radioButton40.ForeColor = Color.Red;
            }

            MessageBox.Show("Ваш результат: " + score + " из 15");
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void radioButton7_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton12_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton22_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton21_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton18_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton14_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton36_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton32_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton30_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton25_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton48_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton43_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton41_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
