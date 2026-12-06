using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Assignment4_2
{
    public partial class StudentForm : Form
    {
        private readonly StudentManager manager =
            new StudentManager();

        public StudentForm()
        {
            InitializeComponent();

            RefreshGrid();
        }
        private void StudentForm_Load(object sender, EventArgs e)
        {

        }

        private void RefreshGrid()
        {
            dgvStudents.DataSource = null;

            dgvStudents.DataSource =
                manager.GetStudents();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string id = txtStudentId.Text.Trim();
            string name = txtStudentName.Text.Trim();

            if (string.IsNullOrWhiteSpace(id) ||
                string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please complete all fields.");
                return;
            }

            if (!double.TryParse(txtGPA.Text, out double gpa) ||
                double.IsNaN(gpa) || gpa < 0 || gpa > 4)
            {
                MessageBox.Show("GPA must be between 0 and 4.");
                return;
            }

            Student student = new Student
            {
                StudentId = id,
                StudentName = name,
                GPA = gpa
            };

            if (manager.AddStudent(student))
            {
                RefreshGrid();
                ClearFields();

                MessageBox.Show("Student added successfully.");
            }
            else
            {
                MessageBox.Show("Student ID already exists.");
            }
        }
        private void ClearFields()
        {
            txtStudentId.Clear();
            txtStudentName.Clear();
            txtGPA.Clear();

            txtStudentId.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student.");
                return;
            }

            Student student = dgvStudents.SelectedRows[0]
                .DataBoundItem as Student;

            if (student == null)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Delete {student.StudentName}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                manager.DeleteStudent(student.StudentId);

                RefreshGrid();

                MessageBox.Show("Student deleted successfully.");
            }
        }

        private void btnSaveHighest_Click(object sender, EventArgs e)
        {
            Student student = manager.GetHighestGPA();

            if (student == null)
            {
                MessageBox.Show("No students available.");
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Text Files (*.txt)|*.txt";
                dialog.FileName = "HighestGPA.txt";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        manager.SaveHighestGPA(dialog.FileName);

                        MessageBox.Show(
                            "Highest GPA saved successfully!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
