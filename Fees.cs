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
using FireSharp.Interfaces;
using FireSharp.Config;
using FireSharp.Response;

namespace Hostel_sistem
{
    public partial class Fees : Form
    {
        IFirebaseClient Client;
        public Fees()
        {
            InitializeComponent();
            Client = FirebaseService.Client;

        }
        List<STD_model> students = new List<STD_model>();
        private async void LoadStudentsFromFirebase()
        {
            students.Clear();

            var response = await Client.GetAsync("Students");

            if (response.Body == "null")
                return;

            var data = response.ResultAs<Dictionary<string, STD_model>>();

            foreach (var item in data)
            {
                students.Add(item.Value);
            }

            StudentID.DataSource = null;
            StudentID.DataSource = students;
            StudentID.DisplayMember = "StudentID";
        }
        private void ClearFields()
        {
            FeeID.Clear();
            StudentID.SelectedIndex = -1;
            StudentName.Clear();
            RoomNO.Clear();
            Amount.Clear();
            Month.SelectedIndex = -1;
            PayType.SelectedIndex = -1;

            selectedFeeKey = "";
        }
        private void LoadFees()
        {
            var res = Client.Get("Fees");

            if (res.Body == "null") return;

            var data = JsonConvert.DeserializeObject<Dictionary<string, Fees_model>>(res.Body);

            var list = data.Select(x => new
            {
                FeeID = x.Key,
                x.Value.StudentID,
                x.Value.StudentName,
                x.Value.RoomNO,
                x.Value.Month,
                x.Value.PaymentType,
                PaymentDate = x.Value.PaymentDate,
                x.Value.Amount
            }).ToList();

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = list;
        }
        private void LoadStudentsToCombo()
        {
            var res = Client.Get("Students");
            if (res.Body == "null") return;

            var data = res.ResultAs<Dictionary<string, STD_model>>();

            List<STD_model> list = new List<STD_model>();

            foreach (var item in data)
            {
                item.Value.StudentId = item.Key; // 🔑 push key
                list.Add(item.Value);
            }

            StudentID.DataSource = list;
            StudentID.DisplayMember = "FullName"; // waxa la arko
            StudentID.ValueMember = "StudentId";      // key
            StudentID.SelectedIndex = -1;
        }
        private void LoadStudentDetails()
        {
            if (StudentID.SelectedItem == null) return;

            STD_model student = StudentID.SelectedItem as STD_model;
            if (student == null) return;

            StudentName.Text = student.FullName;
            RoomNO.Text = student.RoomNo;
        }
        private void Fees_Load(object sender, EventArgs e)
        {
            LoadStudentsFromFirebase();
            LoadStudentsToCombo();
            LoadFees();
      
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStudentDetails();
            if (StudentID.SelectedItem == null) return;

            STD_model std = StudentID.SelectedItem as STD_model;
            if (std == null) return;

            StudentName.Text = std.FullName;
            RoomNO.Text = std.RoomNo;
        }

        private void label3_Click(object sender, EventArgs e)
        {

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

        private void StudentName_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Fees_model fee = new Fees_model();

            fee.FeeID = Guid.NewGuid().ToString();
            fee.StudentID = StudentID.Text;
            fee.StudentName = StudentName.Text;
            fee.RoomNO = RoomNO.Text;
            fee.Month = Month.Text;
            fee.PaymentType = PayType.Text;
            fee.Amount = decimal.Parse(Amount.Text);

            // ⚠️ HALKAN WAA SAX
            fee.PaymentDate = PayDate.Value.ToString("yyyy-MM-dd");

            Client.Set("Fees/" + fee.FeeID, fee);

            LoadFees();
            ClearFields();
        }
        string selectedFeeKey = "";
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

            selectedFeeKey = row.Cells["colFeeID"].Value.ToString();

            StudentID.Text = row.Cells["colStudentID"].Value.ToString();
            StudentName.Text = row.Cells["colStudentName"].Value.ToString();
            RoomNO.Text = row.Cells["colRoomNO"].Value.ToString();
            Month.Text = row.Cells["colMonth"].Value.ToString();
            PayType.Text = row.Cells["colPayType"].Value.ToString();
            Amount.Text = row.Cells["colAmount"].Value.ToString();

            // ⚠️ HALKAN
            PayDate.Text = row.Cells["colPayDate"].Value.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFeeKey))
            {
                MessageBox.Show("Dooro record marka hore");
                return;
            }

            Fees_model fee = new Fees_model();

            fee.FeeID = selectedFeeKey;
            fee.StudentID = StudentID.Text;
            fee.StudentName = StudentName.Text;
            fee.RoomNO = RoomNO.Text;
            fee.Month = Month.Text;
            fee.PaymentType = PayType.Text;
            fee.Amount = decimal.Parse(Amount.Text);
            fee.PaymentDate = PayDate.Value.ToString("yyyy-MM-dd");

            Client.Update("Fees/" + selectedFeeKey, fee);

            LoadFees();
            ClearFields();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedFeeKey == "")
            {
                MessageBox.Show("Dooro Fee marka hore");
                return;
            }

            Client.Delete("Fees/" + selectedFeeKey);

            MessageBox.Show("Fee waa la tirtiray");

            LoadFees();
            ClearFields();
        }
    }
}
