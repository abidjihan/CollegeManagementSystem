using System;
using System.Collections;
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
    public partial class FormStudentAdd : Form
    {
        private DataTable dataTable;
        private DataAccess dataAccess = new DataAccess();
        private string Query { get; set; }

        public FormStudentAdd()
        {
            InitializeComponent();
        }

        private bool IsValidToAdd()
        {
            if (string.IsNullOrEmpty(this.txtFullName.Text) || string.IsNullOrEmpty(this.txtPassword.Text) || this.numUserId.Value <= 0)
            {
                return false;
            }

            return true;
        }

        private void AddStudent()
        {
            try
            {
                if (!this.IsValidToAdd())
                {
                    MessageBox.Show("Please fill all the required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.Query = $"INSERT INTO UserDetails(FullName, UserId, UserType, RegistrationDate, Class, Password) VALUES('{this.txtFullName.Text}', {this.numUserId.Value}, 'Student', '{this.dtpRegDate.Text}', {this.numClass.Value}, '{this.txtPassword.Text}');";

                int result = this.dataAccess.ExecuteNonQuery(Query);

                if (result != 1)
                {
                    MessageBox.Show("User addition failed.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                //this.RefreshAll();
                this.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "AddStudent() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowPassword()
        {
            if (this.cbShowPass.Checked)
            {
                this.txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                this.txtPassword.UseSystemPasswordChar = true;
            }
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            this.AddStudent();
        }

        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            this.ShowPassword();
        }

        private void FormStudentAdd_Load(object sender, EventArgs e)
        {

        }
    }
}
