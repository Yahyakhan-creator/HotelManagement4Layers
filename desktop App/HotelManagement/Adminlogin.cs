namespace formssss
{
    public partial class adminlogin : Form
    {
        public adminlogin()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
        }

        private void butoonn_Click(object sender, EventArgs e)
        {
            if (textBox2.Text == "yahya" && textBox3.Text == "1234")
            {
                Error.Text = "Login successful!";
                Error.ForeColor = Color.Green;

                adminMenu f2 = new adminMenu();
                f2.Show();
            }
            else
            {
                Error.Text = "Wrong username or password!";
                Error.ForeColor = Color.Red;
            }
        }
    }
}
