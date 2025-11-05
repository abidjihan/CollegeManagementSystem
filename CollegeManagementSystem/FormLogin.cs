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
    public partial class FormLogin : Form
    {
        private DataAccess dataAccess = new DataAccess();
        private DataTable dataTable;

        public FormLogin()
        {
            InitializeComponent();
            AddCollegeNameLabel(); // Show college name at the top
        }

        // Method to add college name label centered at the top
        private void AddCollegeNameLabel()
        {
            Label lblCollegeName = new Label();
            lblCollegeName.Text = " DHAKA COLLEGE"; 
            lblCollegeName.Font = new Font("Arial", 18, FontStyle.Bold);
            lblCollegeName.ForeColor = Color.Gray;
            lblCollegeName.AutoSize = true;

            // Center horizontally
            lblCollegeName.Location = new Point((this.ClientSize.Width - lblCollegeName.PreferredWidth) / 2, 20);
            lblCollegeName.Anchor = AnchorStyles.Top;

            this.Controls.Add(lblCollegeName);
        }

        private void Login()
        {
            try
            {
                if (this.numUserId.Value == 0 || string.IsNullOrEmpty(this.txtPassword.Text))
                {
                    MessageBox.Show("Please fill all fields.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                this.dataTable = this.dataAccess.Execute($"SELECT * FROM UserDetails WHERE UserId = {this.numUserId.Value} AND Password = '{this.txtPassword.Text}';");

                if (this.dataTable.Rows.Count != 1)
                {
                    MessageBox.Show("Invalid UserId or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (this.dataTable.Rows[0]["UserType"].ToString().Contains("Admin"))
                {
                    FormAdmin formAdmin = new FormAdmin();
                    this.Hide();
                    formAdmin.Show();
                }
                else if (this.dataTable.Rows[0]["UserType"].ToString().Contains("Teacher"))
                {
                    FormTeacher formTeacher = new FormTeacher(this.dataTable.Rows[0]["Subject"].ToString());
                    this.Hide();
                    formTeacher.Show();
                }
                else if (this.dataTable.Rows[0]["UserType"].ToString().Contains("Student"))
                {
                    FormStudent formStudent = new FormStudent(this.dataTable.Rows[0]["FullName"].ToString(), Convert.ToInt32(this.dataTable.Rows[0]["UserId"]));
                    this.Hide();
                    formStudent.Show();
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "Login() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btnLogin_Click(object sender, EventArgs e)
        {
            this.Login();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
