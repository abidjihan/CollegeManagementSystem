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
    public partial class FormTeacherUpdate : Form
    {
        DataAccess dataAccess = new DataAccess();

        public FormTeacherUpdate()
        {
            InitializeComponent();
        }

        public FormTeacherUpdate(string fullName, string regDate, int userId, string subject, string password)
        {
            try
            {
                InitializeComponent();
                this.txtFullName.Text = fullName;
                this.dtpRegDate.Text = regDate;
                this.numUserId.Value = userId;
                this.cmbSubject.Text = subject;
                this.txtPassword.Text = password;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "FormTeacherUpdate() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidToUpdate()
        {
            if (string.IsNullOrEmpty(this.txtFullName.Text) || string.IsNullOrEmpty(this.txtPassword.Text) || string.IsNullOrEmpty(this.cmbSubject.Text))
            {
                return false;
            }
            return true;
        }

        private void UpdateTeacher()
        {
            if (!this.IsValidToUpdate())
            {
                MessageBox.Show("Please fill all the fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dialogResult = MessageBox.Show("Are you sure you want to update the teacher details?",
                "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.No)
            {
                return;
            }

            int result = this.dataAccess.ExecuteNonQuery(
                $"UPDATE UserDetails SET FullName = '{this.txtFullName.Text}', RegistrationDate = '{this.dtpRegDate.Value.ToString("yyyy-MM-dd")}', Subject = '{this.cmbSubject.Text}', Password = '{this.txtPassword.Text}' WHERE UserId = {this.numUserId.Value}");

            if (result != 1)
            {
                MessageBox.Show("Teacher details update failed.", "Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            this.Close();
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

        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            this.ShowPassword();
        }

        private void btnUpdateTeacher_Click(object sender, EventArgs e)
        {
            this.UpdateTeacher();
        }
    }
}
