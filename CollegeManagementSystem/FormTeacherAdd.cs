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
    public partial class FormTeacherAdd : Form
    {
        private DataTable dataTable;
        private DataAccess dataAccess = new DataAccess();
        private string Query { get; set; }

        public FormTeacherAdd()
        {
            InitializeComponent();
        }

        private bool IsValidToAdd()
        {
            if (string.IsNullOrEmpty(this.txtFullName.Text) || string.IsNullOrEmpty(this.txtPassword.Text) 
                || string.IsNullOrEmpty(this.cmbSubject.Text) || this.numUserId.Value <= 0)
            {
                return false;
            }

            return true;
        }

        private void AddTeacher()
        {
            try
            {
                if (!this.IsValidToAdd())
                {
                    MessageBox.Show("Please fill all the required fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.Query = $"INSERT INTO UserDetails(FullName, UserId, UserType, RegistrationDate, Subject, Password) VALUES('{this.txtFullName.Text}', {this.numUserId.Value}, 'Teacher', '{this.dtpRegDate.Text}', '{this.cmbSubject.Text}', '{this.txtPassword.Text}');"; 

                int result = this.dataAccess.ExecuteNonQuery(Query);

                if (result != 1)
                {
                    MessageBox.Show("User addition failed.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                this.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "AddTeacher() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnAddTeacher_Click(object sender, EventArgs e)
        {
            this.AddTeacher();
        }

        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            this.ShowPassword();
        }
    }
}
