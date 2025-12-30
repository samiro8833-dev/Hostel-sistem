using FireSharp.Interfaces;
using Hostel_sistem.Modeles;
using Newtonsoft.Json;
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
    public partial class EMPLOYEE : Form
    {
        IFirebaseClient client;
        public EMPLOYEE()
        {
            InitializeComponent();
            client=FirebaseService.Client;

        }
        private void ClearFields()
        {
            EmID.Clear();
            EmName.Clear();
            EmGen.SelectedIndex=-1;
            EmPosition.SelectedIndex=-1;
            EmSallary.Clear();
            EmPhone.Clear();

            selectedEmKey = "";
        }
        private void LoadEmployees()
        {
            var data = client.Get("Employees");

            if (data.Body == "null")
            {
                dataGridView1.Rows.Clear();
                return;
            }

            var empList = JsonConvert.DeserializeObject<Dictionary<string, Em_model>>(data.Body);
            dataGridView1.Rows.Clear();

            foreach (var item in empList)
            {
                dataGridView1.Rows.Add(
                    item.Value.EmID,
                    item.Value.FullName,
                    item.Value.Gender,
                    item.Value.Position,
                    item.Value.Salary,
                    item.Value.Phone
                );
            }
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

        private void EMPLOYEE_Load(object sender, EventArgs e)
        {
            LoadEmployees();
        }
        string selectedEmKey = "";
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                EmID.Text = row.Cells["colEmID"].Value.ToString();
                EmName.Text = row.Cells["colEmName"].Value.ToString();
                EmGen.Text = row.Cells["colGender"].Value.ToString();
                EmPosition.Text = row.Cells["colPosition"].Value.ToString();
                EmSallary.Text = row.Cells["colSalary"].Value.ToString();
                EmPhone.Text = row.Cells["colPhone"].Value.ToString();

                selectedEmKey = EmID.Text;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Em_model emp = new Em_model()
            {
                EmID = EmID.Text,
                FullName = EmName.Text,
                Gender = EmGen.Text,
                Position = EmPosition.Text,
                Salary = EmSallary.Text,
                Phone = EmPhone.Text
            };

            client.Set("Employees/" + EmID.Text, emp);

            MessageBox.Show("Employee waa la keydiyey");

            LoadEmployees();
            ClearFields();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedEmKey == "")
            {
                MessageBox.Show("Dooro Employee marka hore");
                return;
            }

            Em_model emp = new Em_model()
            {
                EmID = EmID.Text,
                FullName = EmName.Text,
                Gender = EmGen.Text,
                Position = EmPosition.Text,
                Salary = EmSallary.Text,
                Phone = EmPhone.Text
            };

            client.Set("Employees/" + selectedEmKey, emp);

            MessageBox.Show("Employee waa la update gareeyey");

            LoadEmployees();
            ClearFields();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedEmKey == "")
            {
                MessageBox.Show("Dooro Employee marka hore");
                return;
            }

            client.Delete("Employees/" + selectedEmKey);

            MessageBox.Show("Employee waa la tirtiray");

            LoadEmployees();
            ClearFields();
        }
    }
}
