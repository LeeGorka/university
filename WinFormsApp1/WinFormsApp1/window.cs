namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        string[] textList = { "Пришел", "Ушел", "" };

        public Form1()
        {
            InitializeComponent();
        }

        private void LeftButtonEnter(object sender, EventArgs e)
        {
            timer.Stop();
            button1.Text = textList[0];
            button1.BackColor = Color.LightGray;
        }

        private void LeftButtonLeave(object sender, EventArgs e)
        {
            timer.Start();
            button1.Text = textList[1];
            button1.BackColor = Color.Silver;
        }

        private void RightButtonEnter(object sender, EventArgs e)
        {
            timer.Stop();
            button2.Text = textList[0];
            button2.BackColor = Color.LightGray;
        }

        private void RightButtonLeave(object sender, EventArgs e)
        {
            timer.Start();
            button2.Text = textList[1];
            button2.BackColor = Color.Silver;

        }

        private void RightButtonClick(object sender, EventArgs e)
        {
            Form2 newForm = new Form2();
            newForm.ShowDialog();
        }

        private void LeftButtonClick(object sender, EventArgs e)
        {
            Form2 newForm = new Form2();
            newForm.ShowDialog();
        }

        private void timer_Tick(object sender, EventArgs e)
        {
            button1.Text = button2.Text = textList[2];
        }
    }
}
