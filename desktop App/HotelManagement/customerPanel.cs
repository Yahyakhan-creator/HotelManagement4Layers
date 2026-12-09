using System;
using System.IO;
using System.Windows.Forms;

namespace formssss
{
    public partial class customerPanel : Form
    {
        public customerPanel()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            booking b = new booking();
            b.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter your name.");
                return;
            }

            decimal total = 0;

            if (File.Exists("bookings.txt"))
            {
                string[] lines = File.ReadAllLines("bookings.txt");
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split('|');
                    if (parts.Length >= 4 && parts[1] == name)
                        total += decimal.Parse(parts[3]);
                }
            }

            MessageBox.Show("Total Bill: Rs " + total);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter your name.");
                return;
            }

            if (!File.Exists("bookings.txt"))
            {
                MessageBox.Show("No bookings yet.");
                return;
            }

            string[] lines = File.ReadAllLines("bookings.txt");
            string msg = "Your Bookings:\n\n";
            bool found = false;

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length >= 4 && parts[1] == name)
                {
                    msg += "Room " + parts[0] + " | " + parts[2] + " days | Rs " + parts[3] + "\n";
                    found = true;
                }
            }

            if (!found) msg = "No bookings found for " + name;
            MessageBox.Show(msg);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string msg = "Available Rooms:\n\n";
            bool found = false;

            for (int i = 0; i < booking.roomNumbers.Count; i++)
            {
                if (booking.roomAvailable[i])
                {
                    msg += "Room " + booking.roomNumbers[i] + " | Rs " + booking.roomPrices[i] + " per night\n";
                    found = true;
                }
            }

            if (!found) msg = "No rooms available.";
            MessageBox.Show(msg);
        }
    }
}
