using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FireSharp.Interfaces;
using FireSharp.Response;


namespace Hostel_sistem
{
    public partial class Login : Form
    {
        IFirebaseClient client;
        public Login()
        {
            InitializeComponent();
            client = FirebaseService.Client;
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var res = client.Get("Users/" + UserName.Text);
           MyUser User  = res.ResultAs<MyUser>();

            if (User != null && User.Password == Password.Text)
            {
                Hostel hostelDashboard = new Hostel();
                hostelDashboard.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new Registration().Show();
            this.Hide();
        }
    }
}
