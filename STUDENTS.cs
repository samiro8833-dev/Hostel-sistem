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
using System.Windows.Forms;
using System.Xml.Linq;
using FireSharp.Config;
using FireSharp.Response;
using System.Web.UI.WebControls;

namespace Hostel_sistem
{
    public partial class STUDENTS : Form
    {
        IFirebaseClient client;//interface ne waa kuwaan,botonndadana waa polymorphism
        string sellectedStudentkey = "";


        public STUDENTS()
        {
            InitializeComponent();
            client = FirebaseService.Client;//absr waa kuwaan 
            LoadStudents();
            LoadRoomsToCombo();

        }
        private void LoadRoomsToCombo()
        {
            FirebaseResponse res = client.Get("Rooms");
            if (res.Body != "null")
            {
                var rooms = res.ResultAs<Dictionary<string,Room_model>>();
                foreach (var room in rooms.Values)
                {
                    Roomtxt.Items.Add(room.RM); // RM property ka Room model
                }
            }

        }
        private void ClearFields()
        {
            STDID.Clear();
            Nametxt.Clear();
            Phonetxt.Clear();
            Gentxt.SelectedIndex = -1;
            Roomtxt.SelectedIndex = -1;

            sellectedStudentkey = "";
        }
        private void LoadStudents()
{
            dataGridView1.Columns.Add("StudentId", "Student ID");
            dataGridView1.Columns.Add("FullName", "Full Name");
            dataGridView1.Columns.Add("Gender", "Gender");
            dataGridView1.Columns.Add("RoomNo", "RoomNo");
            dataGridView1.Columns.Add("PhoneNumber", "Phone");

            FirebaseResponse res = client.Get("Students");
            if (res.Body != "null")
            {
                var students = res.ResultAs<Dictionary<string, STD_model>>();
                foreach (var s in students.Values)
                {
                    dataGridView1.Rows.Add(
                        s.StudentId,
                        s.FullName,
                        s.Gender,
                        s.RoomNo,
                        s.Phone
                    );
                }
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
    }

        private void button4_Click(object sender, EventArgs e)
        {
           Login Home = new Login();
            Home.Show();
            this.Hide();
        }

        private void STUDENTS_Load(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            STD_model student = new STD_model()
            {
                StudentId = STDID.Text,
                FullName = Nametxt.Text,
                Gender = Gentxt.Text,
                RoomNo = Roomtxt.Text,
                Phone = Phonetxt.Text
            };

            client.Set("Students/" + student.StudentId, student);
            MessageBox.Show("Student Saved Successfully");


            LoadStudents();
            ClearFields();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                STDID.Text = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                Nametxt.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                Gentxt.Text =dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
                Roomtxt.Text =dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
                Phonetxt.Text =dataGridView1.Rows[e.RowIndex].Cells[4].Value.ToString();

              STDID.Enabled = false; // Primary key
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
          STD_model student = new STD_model()
            {
                StudentId = STDID.Text,
                FullName = Nametxt.Text,
                Gender = Gentxt.Text,
                RoomNo =Roomtxt.Text,
                Phone= Phonetxt.Text
            };

            client.Update("Students/" + student.StudentId, student);
            MessageBox.Show("Student Updated Successfully");

            LoadStudents();
            ClearFields();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(sellectedStudentkey))
            {
                MessageBox.Show("Fadlan dooro student");
                return;
            }

            client.Delete("Students/" + STDID.Text);
            MessageBox.Show("Student Deleted Successfully");

            LoadStudents();
            ClearFields();
        }

        private void Roomtxt_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
