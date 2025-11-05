using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CollegeManagementSystem
{
    public partial class FormTeacher : Form
    {
        private DataAccess dataAccess = new DataAccess();
        private DataTable dataTable;
        private string TeacherSubject { get; set; } = "Physics";
        private string Year { get; set; }

        public FormTeacher()
        {
            InitializeComponent();
            this.RefreshAll();
            this.SetStudentId();
        }

        public FormTeacher(string teacherSubject)
        {
            InitializeComponent();
            this.TeacherSubject = teacherSubject;
            this.RefreshAll();
            this.SetStudentId();
        }

        private void LoadDgvResult(string query)
        {
            try
            {
                this.dataTable = this.dataAccess.Execute(query);
                this.dgvStudentResult.DataSource = this.dataTable;
                this.dgvStudentResult.ClearSelection();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "LoadDgvResult() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetStudentId()
        {
            try
            {
                this.dataTable = this.dataAccess.Execute("SELECT *  FROM UserDetails WHERE UserType = 'Student';");

                foreach (DataRow row in this.dataTable.Rows)
                {
                    this.cmbStudentId.Items.Add(row["UserId"]);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "SetStudentId() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetStudentNameClass()
        {
            try
            {
                this.dataTable = this.dataAccess.Execute(
                    $"SELECT *  FROM UserDetails WHERE UserId = {this.cmbStudentId.Text};");

                this.txtStudentName.Text = this.dataTable.Rows[0]["FullName"].ToString();
                this.numClass.Value = Convert.ToInt32(this.dataTable.Rows[0]["Class"]);
            }
            catch (Exception e)
            {
                //MessageBox.Show(e.Message, "SetStudentNameClass() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidToInsert()
        {
            if (string.IsNullOrEmpty(this.cmbStudentId.Text) || string.IsNullOrEmpty(this.txtStudentName.Text))
            {
                return false;
            }
            return true;
        }

        private bool CheckDuplicateInsert()
        {
            try
            {
                this.dataTable = this.dataAccess.Execute($"SELECT * FROM ResultDetails WHERE StudentId = {this.cmbStudentId.Text} AND Subject = '{this.TeacherSubject}' AND Year = '{DateTime.Now.ToString("MMMM yyyy")}';");
                if (this.dataTable.Rows.Count >= 1)
                {
                    return false;
                }

                return true;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "CheckDuplicateInsert() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return false;
        }

        private void InsertResult()
        {
            try
            {
                if (!this.IsValidToInsert())
                {
                    MessageBox.Show("Please fill all the fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!this.CheckDuplicateInsert())
                {
                    MessageBox.Show("Result for this student in this subject for the current month already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int result = this.dataAccess.ExecuteNonQuery($"INSERT INTO ResultDetails(StudentName, StudentId, Class, Subject, Attendance, McqMarks, CqMarks, Year) VALUES('{this.txtStudentName.Text}', {this.cmbStudentId.Text}, {this.numClass.Value}, '{this.TeacherSubject}', {this.numAttendance.Value}, {this.numMcq.Value}, {this.numCq.Value}, '{DateTime.Now.ToString("MMMM yyyy")}');");
                if (result != 1)
                {
                    MessageBox.Show("Insertion failed.", "InsertResult() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.RefreshAll();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "InsertResult() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetForUpdate()
        {
            try
            {
                if (this.dgvStudentResult.SelectedRows.Count != 1)
                {
                    MessageBox.Show("Please select a single row to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.cmbStudentId.Text = this.dgvStudentResult.SelectedRows[0].Cells["StudentId"].Value.ToString();
                this.txtStudentName.Text = this.dgvStudentResult.SelectedRows[0].Cells["StudentName"].Value.ToString();
                this.numClass.Value = Convert.ToInt32(this.dgvStudentResult.SelectedRows[0].Cells["Class"].Value);
                this.numAttendance.Value = Convert.ToInt32(this.dgvStudentResult.SelectedRows[0].Cells["Attendance"].Value);
                this.numMcq.Value = Convert.ToInt32(this.dgvStudentResult.SelectedRows[0].Cells["McqMarks"].Value);
                this.numCq.Value = Convert.ToInt32(this.dgvStudentResult.SelectedRows[0].Cells["CqMarks"].Value);
                this.Year = this.dgvStudentResult.SelectedRows[0].Cells["Year"].Value.ToString();

                this.btnUpdate.Visible = true;
                this.btnInsert.Visible = false;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "SetForUpdate() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.RefreshAll();
            }
        }

        private void UpdateResult()
        {
            try
            {
                if (!this.IsValidToInsert())
                {
                    MessageBox.Show("Please fill all the fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int result = this.dataAccess.ExecuteNonQuery($"UPDATE ResultDetails SET Attendance = {this.numAttendance.Value}, McqMarks = {this.numMcq.Value}, CqMarks = {this.numCq.Value} WHERE StudentId = '{this.cmbStudentId.Text}' AND Subject = '{this.TeacherSubject}' AND Year = '{this.Year}';");

                if (result != 1)
                {
                    MessageBox.Show("Update failed.", "UpdateResult() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                this.RefreshAll();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "UpdateResult() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteResult()
        {
            try
            {
                if (this.dgvStudentResult.SelectedRows.Count != 1)
                {
                    MessageBox.Show("Please select a single row to delete.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete the selected result?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.No)
                {
                    return;
                }

                int result = this.dataAccess.ExecuteNonQuery($"DELETE FROM ResultDetails WHERE StudentId = '{this.dgvStudentResult.SelectedRows[0].Cells["StudentId"].Value}' AND Subject = '{this.TeacherSubject}' AND Year = '{this.dgvStudentResult.SelectedRows[0].Cells["Year"].Value}';");
                //int result = this.dataAccess.ExecuteNonQuery($"DELETE FROM ResultDetails WHERE StudentId = {this.dgvStudentResult.SelectedRows[0].Cells[1]};");

                if (result == 0)
                {
                    MessageBox.Show("Deletion failed.", "DeleteResult() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                this.RefreshAll();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "DeleteResult() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshAll()
        {
            try
            {
                this.LoadDgvResult($"SELECT * FROM ResultDetails WHERE Subject = '{this.TeacherSubject}';");

                this.cmbStudentId.SelectedIndex = -1;
                this.txtStudentName.Clear();
                this.numClass.Value = 9;
                this.numAttendance.Value = 0;
                this.numMcq.Value = 0;
                this.numCq.Value = 0;

                this.btnUpdate.Visible = false;
                this.btnInsert.Visible = true;
            }
            catch (Exception e)
            {
                //MessageBox.Show(e.Message, "RefreshAll() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Logout()
        {
            FormLogin formLogin = new FormLogin();
            this.Hide();
            formLogin.Show();
        }
        private void FormTeacher_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Logout();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.RefreshAll();
        }

        private void FormTeacher_Load(object sender, EventArgs e)
        {
            this.RefreshAll();
        }

        private void dgvStudentResult_DoubleClick(object sender, EventArgs e)
        {
            this.SetForUpdate();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            this.InsertResult();
        }

        private void cmbStudentId_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.SetStudentNameClass();
        }

        private void btnDeleteResult_Click(object sender, EventArgs e)
        {
            this.DeleteResult();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            this.LoadDgvResult($"SELECT * FROM ResultDetails WHERE Subject = '{this.TeacherSubject}' AND (StudentName LIKE '%{this.txtSearch.Text}%' OR StudentId LIKE '%{this.txtSearch.Text}%' OR Year LIKE '%{this.txtSearch.Text}%');");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            this.UpdateResult();
        }
    }
}