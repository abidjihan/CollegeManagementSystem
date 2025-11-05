using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CollegeManagementSystem
{
    public partial class FormStudent : Form
    {
        private DataAccess dataAccess = new DataAccess();
        private DataTable dataTable;
        private string StudentName { get; set; } = "James Wilson";
        private int StudentId { get; set; } = 1002;

        public FormStudent()
        {
            InitializeComponent();
            this.RefreshAll();
        }

        public FormStudent(string name, int id)
        {
            InitializeComponent();
            this.StudentName = name;
            this.StudentId = id;
            this.RefreshAll();
        }

        private void LoadDgv(string query)
        {
            try
            {
                this.dataTable = this.dataAccess.Execute(query);
                this.dgvStudentResult.DataSource = this.dataTable;
                this.dgvStudentResult.ClearSelection();
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message, "LoadDgv() Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ----------------------------
        // FACULTY PRINTING SYSTEM BELOW
        // ----------------------------

        private void PrintResult()
        {
            try
            {
                PrintDocument printDoc = new PrintDocument();
                printDoc.PrintPage += PrintDoc_PrintPage;

                PrintPreviewDialog printPreview = new PrintPreviewDialog();
                printPreview.Document = printDoc;
                printPreview.ShowDialog();
            }
            catch (Exception e)
            {
                MessageBox.Show("Printing Error: " + e.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            string receipt = BuildReceipt();
            Font font = new Font("Courier New", 10);
            float yPosition = 20;
            float lineHeight = 15;

            foreach (string line in receipt.Split('\n'))
            {
                e.Graphics.DrawString(line, font, Brushes.Black, 20, yPosition);
                yPosition += lineHeight;
            }
        }

        private string BuildReceipt()
        {
            string receipt = "";
            receipt += CenterText("COLLEGE MANAGEMENT SYSTEM") + "\n";
            receipt += CenterText("Student Result Summary") + "\n";
            receipt += CenterText("*************************") + "\n";
            receipt += "\n";
            receipt += $"Student Name: {this.StudentName}\n";
            receipt += $"Student ID  : {this.StudentId}\n";
            receipt += $"Print Date  : {DateTime.Now:dd-MM-yyyy}\n";
            receipt += CenterText("*************************") + "\n";
            receipt += "\n";

            // Table Header
            receipt += "Subject".PadRight(25) + "Marks".PadLeft(10) + "\n";
            receipt += new string('-', 40) + "\n";

            // Identify proper subject and marks columns
            string subjectColumn = "";
            string marksColumn = "";

            foreach (DataGridViewColumn col in dgvStudentResult.Columns)
            {
                string name = col.HeaderText.ToLower();
                if (name.Contains("subject") || name.Contains("course") || name.Contains("name"))
                    subjectColumn = col.Name;
                if (name.Contains("mark") || name.Contains("score") || name.Contains("grade"))
                    marksColumn = col.Name;
            }

            // Display results
            if (this.dgvStudentResult != null && this.dgvStudentResult.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in this.dgvStudentResult.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        string subject = "";
                        string marks = "";

                        if (!string.IsNullOrEmpty(subjectColumn))
                            subject = row.Cells[subjectColumn].Value?.ToString() ?? "";
                        else
                            subject = "(Unknown)";

                        if (!string.IsNullOrEmpty(marksColumn))
                            marks = row.Cells[marksColumn].Value?.ToString() ?? "";
                        else
                            marks = "-";

                        receipt += subject.PadRight(25) + marks.PadLeft(10) + "\n";
                    }
                }
            }
            else
            {
                receipt += "No records found.\n";
            }

            receipt += "\n" + CenterText("*************************") + "\n";
            receipt += CenterText("END OF RESULT") + "\n";
            receipt += CenterText("*************************") + "\n";

            return receipt;
        }

        private string CenterText(string text)
        {
            int totalWidth = 50;
            int spaces = (totalWidth - text.Length) / 2;
            return new string(' ', Math.Max(0, spaces)) + text;
        }

        // ----------------------------
        // OTHER EXISTING FUNCTIONS
        // ----------------------------

        private void RefreshAll()
        {
            this.LoadDgv($"SELECT * FROM ResultDetails WHERE StudentId = {this.StudentId};");
            this.lblWelcome.Text = $"Welcome, {this.StudentName} [{this.StudentId}]";
        }

        private void Logout()
        {
            FormLogin formLogin = new FormLogin();
            this.Hide();
            formLogin.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Logout();
        }

        private void FormStudent_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void FormStudent_Load(object sender, EventArgs e)
        {
            this.RefreshAll();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            this.PrintResult();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
