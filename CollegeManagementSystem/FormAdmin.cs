using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CollegeManagementSystem
{
    public partial class FormAdmin : Form
    {
        private DataTable dataTable;
        private DataAccess dataAccess = new DataAccess();
        private string UserType { get; set; }

        public FormAdmin()
        {
            InitializeComponent();
            this.RefreshAll();
        }

        private void PopulateDgv(string query)
        {
            try
            {
                this.dataTable = this.dataAccess.Execute(query);
                this.dgvUserDetails.DataSource = this.dataTable;
                this.dgvUserDetails.ClearSelection();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "PopulateDgv() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteUser()
        {
            try
            {
                if (this.dgvUserDetails.SelectedRows.Count != 1)
                {
                    MessageBox.Show("Please select a single row to delete.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to delete the selected user?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.No)
                {
                    return;
                }
                int result = this.dataAccess.ExecuteNonQuery($"DELETE FROM UserDetails WHERE UserId = {this.dgvUserDetails.SelectedRows[0].Cells["UserId"].Value};");

                if (result != 1)
                {
                    MessageBox.Show("User deletion failed.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                this.RefreshAll();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "DeleteUser() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateUser()
        {
            try
            {
                if (this.dgvUserDetails.SelectedRows.Count != 1)
                {
                    MessageBox.Show("Please select a single row to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.UserType = this.dgvUserDetails.SelectedRows[0].Cells["UserType"].Value.ToString();

                if (this.UserType.Contains("Teacher"))
                {
                    FormTeacherUpdate formTeacherUpdate = new FormTeacherUpdate(
                        this.dgvUserDetails.SelectedRows[0].Cells["FullName"].Value.ToString(),
                        this.dgvUserDetails.SelectedRows[0].Cells["RegistrationDate"].Value.ToString(),
                        Convert.ToInt32(this.dgvUserDetails.SelectedRows[0].Cells["UserId"].Value),
                        this.dgvUserDetails.SelectedRows[0].Cells["Subject"].Value.ToString(),
                        this.dgvUserDetails.SelectedRows[0].Cells["Password"].Value.ToString()
                    );
                    formTeacherUpdate.ShowDialog();
                    this.RefreshAll();
                }
                else if (this.UserType.Contains("Student"))
                {
                    FormStudentUpdate formStudentUpdate = new FormStudentUpdate(
                        this.dgvUserDetails.SelectedRows[0].Cells["FullName"].Value.ToString(),
                        this.dgvUserDetails.SelectedRows[0].Cells["RegistrationDate"].Value.ToString(),
                        Convert.ToInt32(this.dgvUserDetails.SelectedRows[0].Cells["UserId"].Value),
                        Convert.ToInt32(this.dgvUserDetails.SelectedRows[0].Cells["Class"].Value),
                        this.dgvUserDetails.SelectedRows[0].Cells["Password"].Value.ToString()
                    );
                    formStudentUpdate.ShowDialog();
                    this.RefreshAll();
                }
                else
                {
                    MessageBox.Show("Only Teacher and Student records can be updated.", "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "UpdateUser() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshAll()
        {
            try
            {
                this.PopulateDgv("SELECT * FROM UserDetails;");
            }
            catch (Exception e)
            {  
                MessageBox.Show(e.Message, "RefreshAll() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Logout()
        {
            FormLogin formLogin = new FormLogin();
            this.Hide();
            formLogin.Show();
        }

        private void btnAddNewTeacher_Click(object sender, EventArgs e)
        {
            FormTeacherAdd formTeacherAdd = new FormTeacherAdd();
            formTeacherAdd.ShowDialog();
        }

        private void btnAddNewStudent_Click(object sender, EventArgs e)
        {
            FormStudentAdd formStudentAdd = new FormStudentAdd();
            formStudentAdd.ShowDialog();
        }

        private void FormAdmin_FormClosed(object sender, FormClosedEventArgs e)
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

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            this.RefreshAll();
        }

        private void dgvUserDetails_DoubleClick(object sender, EventArgs e)
        {
            this.UpdateUser();
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            this.DeleteUser();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            this.PopulateDgv($"SELECT * FROM UserDetails WHERE FullName LIKE '%{this.txtSearch.Text}%' OR UserId LIKE '%{this.txtSearch.Text}%' OR  RegistrationDate LIKE '%{this.txtSearch.Text}%';");
        }
    }
}
