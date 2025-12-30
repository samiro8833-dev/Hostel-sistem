using FireSharp.Interfaces;
using Hostel_sistem.Modeles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Windows.Forms;
using FireSharp.Interfaces;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Web.UI.WebControls;

namespace Hostel_sistem
{
    public partial class Rooms : Form
    {
        IFirebaseClient Client;
        string selectedRoomKey = "";
        public Rooms()

        {
            InitializeComponent();
            Client = FirebaseService.Client;
            LoadRooms();

        }
        private void ClearFields()
        {
            RM.Clear();
            comboBox1.SelectedIndex = -1;

            radioButton1.Checked = false;
            radioButton2.Checked = false;

            selectedRoomKey = "";
        }
        private void LoadRooms()
        {
            var response = Client.Get("Rooms");

            if (response.Body != "null")
            {
                Dictionary<string, Room_model> data =
                    response.ResultAs<Dictionary<string, Room_model>>();

                dataGridView1.Rows.Clear();

                foreach (var item in data)
                {
                    dataGridView1.Rows.Add(
                        item.Value.RM,
                        item.Value.Status,
                        item.Value.Booked
                    );
                }
            }
        }

        private void Rooms_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
            LoadRooms();
        }
        private void button4_Click(object sender, EventArgs e)
        {
           Login Home = new Login();
            Home.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(RM.Text))
            {
                MessageBox.Show("Room number geli");
                return;
            }
            bool Booked;

            if (radioButton1.Checked)
                Booked = true;
            else if (radioButton2.Checked)
                Booked = false;
            else
                Booked = false;

            Room_model room = new Room_model()
            {
                RM = RM.Text,
                Status = comboBox1.Text,   // ama txtStatus.Text
                Booked = Booked
            };

            // key gaar ah
            var result = Client.Set("Rooms/" + RM.Text, room);

            MessageBox.Show("Room waa lagu daray");

            LoadRooms();   // 🔥 HALKAN AYAAN KU SOO BANDHIGEYNA DATAGRIDVIEW
            ClearFields();

           
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                RM.Text = row.Cells[0].Value.ToString();
                comboBox1.Text = row.Cells[1].Value.ToString();

                if (row.Cells[2].Value.ToString() == "True")
                    radioButton1.Checked = true;
                else
                    radioButton2.Checked = true;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            bool booked = radioButton1.Checked;

            Room_model room = new Room_model()
            {
                RM = RM.Text,
                Status = comboBox1.Text,
                Booked = booked
            };

            Client.Update("Rooms/" + RM.Text, room);

            MessageBox.Show("Room waa la update gareeyay");
            LoadRooms();
            ClearFields();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Client.Delete("Rooms/" + RM.Text);
            MessageBox.Show("Room waa la tirtiray");
            LoadRooms();
            ClearFields();
        }

        private void RM_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
    
}
