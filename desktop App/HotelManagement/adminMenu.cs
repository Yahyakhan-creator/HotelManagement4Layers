using System;
using System.IO;
using System.Windows.Forms;

namespace formssss
{
    public partial class adminMenu : Form
    {
        public adminMenu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            booking f3 = new booking();
            f3.Show();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!File.Exists("bookings.txt"))
            {
                MessageBox.Show("No bookings yet.");
                return;
            }

            string[] lines = File.ReadAllLines("bookings.txt");
            string msg = "Bookings:\n\n";

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length >= 4)
                    msg += "Room " + parts[0] + " | " + parts[1] + " | " + parts[2] + " days | Rs " + parts[3] + "\n";
            }

            if (msg == "Bookings:\n\n")
                msg = "No bookings yet.";

            MessageBox.Show(msg);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            decimal total = 0;

            if (File.Exists("bookings.txt"))
            {
                string[] lines = File.ReadAllLines("bookings.txt");
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split('|');
                    if (parts.Length >= 4)
                        total += decimal.Parse(parts[3]);
                }
            }

            MessageBox.Show("Total Revenue: Rs " + total);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox("Enter room number to delete:", "Delete Booking", "101");
            if (string.IsNullOrWhiteSpace(input)) return;

            int roomNo = int.Parse(input);

            if (!File.Exists("bookings.txt"))
            {
                MessageBox.Show("No bookings found.");
                return;
            }

            string[] lines = File.ReadAllLines("bookings.txt");
            bool found = false;
            string newContent = "";

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length >= 4 && int.Parse(parts[0]) == roomNo)
                {
                    found = true;
                }
                else
                {
                    newContent += line + "\n";
                }
            }

            if (!found)
            {
                MessageBox.Show("Booking not found for Room " + roomNo);
                return;
            }

            File.WriteAllText("bookings.txt", newContent);

            int idx = booking.roomNumbers.IndexOf(roomNo);
            if (idx >= 0)
                booking.roomAvailable[idx] = true;

            MessageBox.Show("Booking deleted for Room " + roomNo);
        }
    }
}
