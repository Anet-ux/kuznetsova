using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB11_PRIYATKIN.Model
{
    public partial class CaptchForm : Form
    {
        private string Captcha;
        private static readonly Random random = new Random();

        public CaptchForm()
        {
            InitializeComponent();
        }
        private void CreateCaptch()
        {
            timer1.Stop();
            string combination = "0123456789АБВГДЕЁЖЗИЙКЛМН" + "ОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя";
            Captcha = null;
            Random r = new Random();
            for (int i = 0; i < 5; i++)
                Captcha += combination[r.Next(combination.Length)];
            label1.Text = Captcha;
            timer1.Start();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void CaptchForm_Load(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            CreateCaptch();
        }

        private void textBoxCaptch_TextChanged(object sender, EventArgs e)
        {
                if (textBoxCaptch.Text.Equals(Captcha, StringComparison.OrdinalIgnoreCase))
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
        }

    }
}
