using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PR_18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void оПрограммеToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 newF = new Form2();
            newF.Show();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btn_Close1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void очиститьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox_Date2.Clear();
            textBox_Date1.Clear();
            textBox_Resualt1.Clear();
            
        }

        private void textBox_Date2_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBox_Date2, "Введите число!");


        }

        private void textBox_Date1_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBox_Date1, "Введите число!");
        }

        private void textBox_Resualt1_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(textBox_Resualt1, "Результат:)");
        }

        private void btn_Math1_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btn_Math1, "Выполнить расчет");
        }

        private void btn_Close1_MouseHover(object sender, EventArgs e)
        {
            toolTip1.SetToolTip(btn_Close1, " Выход из программы:(");
        }
        private void handleError(Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }
        private void btn_Math1_Click(object sender, EventArgs e)
        {
            try
            {
                double  numerator1, subDenominator, firstPart, num2, den2, secondPart;
                double x = double.Parse(textBox_Date1.Text);
                double b = double.Parse(textBox_Date2.Text);
                numerator1 = b - 1;
                subDenominator = (1 - b * x) / (Math.Pow(x, 3) + 1);
                firstPart = (numerator1 / subDenominator) / (Math.Pow(x, 3) - b);


                num2 = Math.Pow(x, 2) - 17 * b * x + 7;
                den2 = 3 * Math.Sqrt(2 * Math.Pow(x, b) + 5) - x;

                secondPart = 3 * Math.Log(Math.Abs(num2 / den2));


                double y = firstPart + secondPart;
                double Y = y;
                Y = Math.Round(Y, 3, MidpointRounding.AwayFromZero);

                textBox_Resualt1.Text = Y.ToString();
            }
            catch (FormatException ex)
            {
                handleError(ex);
                textBox_Date1.Clear();
                textBox_Date2.Clear();
                textBox_Resualt1.Clear();
            }
        }

        //private void вычеслитьToolStripMenuItem_Click(object sender, EventArgs e)
        //{
        //    btn_Math1_Click(sender, e);
        //}

        private void программаРасчетыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            btn_Math1_Click(sender, e);
        }
    }
}
