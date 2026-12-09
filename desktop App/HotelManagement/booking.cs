using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace formssss
{
    public partial class booking : Form
    {
        public static List<int> roomNumbers = new List<int> { 101, 102, 103 };
        public static List<decimal> roomPrices = new List<decimal> { 100m, 150m, 200m };
        public static List<bool> roomAvailable = new List<bool> { true, true, true };

        public static List<string> bookingGuest = new List<string>();
        public static List<int> bookingRoom = new List<int>();
        public static List<int> bookingDays = new List<int>();
        public static List<decimal> bookingPrice = new List<decimal>();

        public booking()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int roomNo = int.Parse(text1.Text);
            int idx = roomNumbers.IndexOf(roomNo);

            if (idx < 0)
            {
                MessageBox.Show("Room not found.");
                return;
            }

            if (!roomAvailable[idx])
            {
                MessageBox.Show("Room already booked.");
                return;
            }

            string name = text3.Text;
            int days = int.Parse(text2.Text);
            decimal price = roomPrices[idx] * days;

            roomAvailable[idx] = false;

            bookingGuest.Add(name);
            bookingRoom.Add(roomNo);
            bookingDays.Add(days);
            bookingPrice.Add(price);

            File.AppendAllText("bookings.txt", roomNo + "|" + name + "|" + days + "|" + price + "\n");

            MessageBox.Show("Room booked!\nGuest: " + name + "\nTotal: Rs " + price);
        }
    }
}
