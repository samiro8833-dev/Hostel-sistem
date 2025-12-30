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
using System.Web.UI.WebControls;
using System.Windows.Forms;

namespace Hostel_sistem
{
    public partial class SALARY : Form
    {
        IFirebaseClient Client;
        public SALARY()
        {
            InitializeComponent();
            Client = FirebaseService.Client;
        }
        private void ClearFields()
        {
            EmpID.SelectedIndex = -1;
            EmpName.Clear();
            Position.Clear();
            Month.SelectedIndex = -1;
            BsSalary.Clear();

            selectedSalaryKey = "";
        }
        private void LoadSalary()
        {
            var res = Client.Get("Salary");
            if (res.Body == "null") return;

            var data = JsonConvert.DeserializeObject<Dictionary<string, Salary_model>>(res.Body);

            var list = data.Select(x => new
            {
                SalaryID = x.Key,
                x.Value.EmployeeID,
                x.Value.EmployeeName,
                x.Value.Position,
                x.Value.Month,
                x.Value.PaymentDate,
                x.Value.BasicSalary
            }).ToList();

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = list;
        }
        private void LoadEmployeesToCombo()
        {
            var res = Client.Get("Employees");
            if (res.Body == "null") return;

            var data = JsonConvert.DeserializeObject<Dictionary<string, Em_model>>(res.Body);

            var list = data.Select(x => new
            {
                Key = x.Key,
                Name = x.Value.EmID,
                Position = x.Value.Position,
                BasicSalary = x.Value.Salary

            }).ToList();

            EmpID.DataSource = list;
            EmpID.DisplayMember = "Key";
            EmpID.ValueMember = "Key";
            EmpID.SelectedIndex = -1;
        }

        private void button4_Click(object sender, EventArgs e)
        {
          Login Home = new Login();
            Home.Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void SALARY_Load(object sender, EventArgs e)
        {
            LoadEmployeesToCombo();
            LoadSalary();
        }

        private void EmpID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (EmpID.SelectedItem == null) return;

            dynamic item = EmpID.SelectedItem;

            EmpName.Text = item.Name;
            Position.Text = item.Position;
            BsSalary.Text = item.BasicSalary.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Salary_model sal = new Salary_model();

            sal.EmployeeID = EmpID.Text;
            sal.EmployeeName = EmpName.Text;
            sal.Position = Position.Text;
            sal.Month = Month.Text;
            sal.PaymentDate = PayDate.Value.ToString("yyyy-MM-dd");
            sal.BasicSalary = decimal.Parse(BsSalary.Text);

            LoadSalary();
            ClearFields();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dataGridView1.Rows[e.RowIndex];

            EmpID.Text = row.Cells["colEmployeeID"].Value.ToString();
            EmpName.Text = row.Cells["colEmployeeName"].Value.ToString();
            Position.Text = row.Cells["colPosition"].Value.ToString();
            Month.Text = row.Cells["colMonth"].Value.ToString();
            BsSalary.Text = row.Cells["colBasicSalary"].Value.ToString();
            PayDate.Text = row.Cells["colPaymentDate"].Value.ToString();
        }
        string selectedSalaryKey = "";
        private void button2_Click(object sender, EventArgs e)
        {
            if (selectedSalaryKey == "")
            {
                MessageBox.Show("Dooro Salary marka hore");
                return;
            }

            Salary_model sal = new Salary_model();

            sal.EmployeeID = EmpID.Text;
            sal.EmployeeName = EmpName.Text;
            sal.Position = Position.Text;
            sal.Month = Month.Text;
            sal.PaymentDate = PayDate.Value.ToString("yyyy-MM-dd");
            sal.BasicSalary = decimal.Parse(BsSalary.Text);

            Client.Update("Salary/" + selectedSalaryKey, sal);

            LoadSalary();
            ClearFields();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedSalaryKey == "")
            {
                MessageBox.Show("Dooro Salary marka hore");
                return;
            }

            Client.Delete("Salary/" + selectedSalaryKey);
            LoadSalary();
            ClearFields();
        }
    }
}
