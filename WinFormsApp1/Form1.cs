namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int num = 12;
            num = Convert.ToInt32(num);
            textBox1.Text = num.ToString();
        }
    }
}
