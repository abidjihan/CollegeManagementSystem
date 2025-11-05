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
    public partial class FormStudentUpdate : Form
    {
        DataAccess dataAccess = new DataAccess();

        public FormStudentUpdate()
        {
            InitializeComponent();
        }

        public FormStudentUpdate(string fullName, string regDate, int userId, int @class, string password)
        {

            try
            {
                InitializeComponent();
                this.txtFullName.Text = fullName;
                this.dtpRegDate.Text = regDate;
                this.numUserId.Value = userId;
                this.numClass.Value = @class;
                this.txtPassword.Text = password;
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "FormStudentUpdate() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsValidToUpdate()
        {
            if (string.IsNullOrEmpty(this.txtFullName.Text) || string.IsNullOrEmpty(this.txtPassword.Text))
            {
                return false;
            }
            return true;
        }

        private void UpdateStudent()
        {
            try
            {
                if (!this.IsValidToUpdate())
                {
                    MessageBox.Show("Please fill all the fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult dialogResult = MessageBox.Show("Are you sure you want to update the student details?",
                    "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.No)
                {
                    return;
                }

                int result = this.dataAccess.ExecuteNonQuery(
                    $"UPDATE UserDetails SET FullName = '{this.txtFullName.Text}', RegistrationDate = '{this.dtpRegDate.Value.ToString("yyyy-MM-dd")}', Class = {this.numClass.Value}, Password = '{this.txtPassword.Text}' WHERE UserId = {this.numUserId.Value}");
                if (result != 1)
                {
                    MessageBox.Show("Student details update failed.", "Failure", MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
                this.Close();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "UpdateStudent() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void cbShowPass_CheckedChanged(object sender, EventArgs e)
        {
            this.ShowPassword();
        }

        private void btnUpdateStudent_Click(object sender, EventArgs e)
        {
            this.UpdateStudent();
        }

        private void FormStudentUpdate_Load(object sender, EventArgs e)
        {

        }
    }
}
