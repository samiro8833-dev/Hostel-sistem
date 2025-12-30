using FireSharp.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hostel_sistem
{
    public partial class Hostel : Form
    {
        IFirebaseClient Client;
        public Hostel()
        {
            InitializeComponent();
            Client = FirebaseService.Client;
        }

        private void Hostel_Load(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            SALARY Mysalary = new SALARY();
            Mysalary.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Rooms Myroom = new Rooms();
            Myroom.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            STUDENTS Mystudent = new STUDENTS();
            Mystudent.Show();
            this.Hide();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            EMPLOYEE Myemployee = new EMPLOYEE();
            Myemployee.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Fees Myfees = new Fees();
            Myfees.Show();
            this.Hide();

        }
    }
}
