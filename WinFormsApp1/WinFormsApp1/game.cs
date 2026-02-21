using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        bool paus = true;
        bool move = true;
        System.Windows.Forms.Timer stopCheckTimer;
        public Form2()
        {
            InitializeComponent();

            stopCheckTimer = new System.Windows.Forms.Timer();
            stopCheckTimer.Interval = 1;
            stopCheckTimer.Tick += StopCheckTimer_Tick;
            this.MouseMove += MousMoveDetecting;
        }
        private void EnterAction()
        {
            paus = false;

            string text = textBox1.Text;
            int number;
            if (int.TryParse(text, out number))
            {
                timer.Enabled = true;
                timer.Interval = number;
                textBox1.Clear();
            }
            else
            {
                timer.Enabled = false;
                textBox1.Clear();
                MessageBox.Show("Введите целое число");
            }
        }
        private void MousClickTheButton(object sender, EventArgs e)
        {
            EnterAction();
        }
        private void EnterPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                EnterAction();
            }
        }

        private void timer_Tick(object sender, EventArgs e)
        {

            if (paus == true || move == false) return;
            var random = new Random();

            pictureBox1.Top = random.Next(0, (this.ClientSize.Height - pictureBox1.Height));
            pictureBox1.Left = random.Next(0, (this.ClientSize.Width - pictureBox1.Width));
        }

        private void ClickThePicture(object sender, EventArgs e)
        {
            paus = true;
        }

        private void MousMoveDetecting(object sender, MouseEventArgs e)
        {
            if (!move)
            {
                move = true;
            }

            stopCheckTimer.Stop();
            stopCheckTimer.Start();

        }
        private void StopCheckTimer_Tick(object sender, EventArgs e)
        {
            move = false;
            stopCheckTimer.Stop();
        }
    }
}
