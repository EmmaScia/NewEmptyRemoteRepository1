using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace U7Lab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void ZodiacSign_Click(object sender, EventArgs e)
        {

        }

        private void doneButton_Click(object sender, EventArgs e)
        {
            int month = datePicker.Value.Month;
            string zodiac;
            switch (month)
            {
                case 1:
                    zodiac = "Capricorn";
                    break;
                case 2:
                    zodiac = "Aquarius";
                    break;
                case 3:
                    zodiac = "Pisces";
                    break;
                case 4:
                    zodiac = "Aries";
                    break;
                case 5:
                    zodiac = "Taurus";
                    break;
                case 6:
                    zodiac = "Gemini";
                    break;
                case 7:
                    zodiac = "Cancer";
                    break;
                case 8:
                    zodiac = "Leo";
                    break;
                case 9:
                    zodiac = "Virgo";
                    break;
                case 10:
                    zodiac = "Libra";
                    break;
                case 11:
                    zodiac = "Scorpio";
                    break;
                case 12:
                    zodiac = "Sagatarius";
                    break;
                default:
                    zodiac = "No Zodiac";
                    break;
            }

            ZodiacSign.Text = zodiac;
            
        }
    }
}
