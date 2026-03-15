using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace StudentExamManagement
{
    public partial class Form1 : Form
    {
        SQLiteConnection connection = new SQLiteConnection("Data Source=school.db;Version=3;");
        private int selectedStudentId = -1;
        private int selectedGradeId = -1;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                connection.Open();

                string query = @"CREATE TABLE IF NOT EXISTS Students(
                            StudentID INTEGER PRIMARY KEY AUTOINCREMENT,
                            FirstName TEXT,
                            LastName TEXT,
                            StudentNumber TEXT,
                            Department TEXT)";

                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database creation error: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            LoadStudents();
            LoadExams();

            this.dgvStudents.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStudents.EnableHeadersVisualStyles = false;
            this.dgvStudents.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvStudents.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            this.dgvGrades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGrades.EnableHeadersVisualStyles = false;
            this.dgvGrades.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.dgvGrades.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            this.dgvGrades.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(245, 245, 245);

            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdd.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);

            this.btnAddGrade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddGrade.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnAddGrade.ForeColor = System.Drawing.Color.White;
            this.btnAddGrade.FlatAppearance.BorderSize = 0;
            this.btnAddGrade.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddGrade.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddGrade.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);

            this.btnCreateExam.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateExam.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnCreateExam.ForeColor = System.Drawing.Color.White;
            this.btnCreateExam.FlatAppearance.BorderSize = 0;
            this.btnCreateExam.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCreateExam.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateExam.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);

            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);

            this.btnDeleteGrade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteGrade.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnDeleteGrade.ForeColor = System.Drawing.Color.White;
            this.btnDeleteGrade.FlatAppearance.BorderSize = 0;
            this.btnDeleteGrade.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteGrade.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteGrade.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);

            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnUpdate.FlatAppearance.BorderSize = 0;
            this.btnUpdate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);

            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnClear.FlatAppearance.BorderSize = 0;
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);

            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(44, 62, 80);
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefresh.Padding = new System.Windows.Forms.Padding(6, 0, 6, 0);
        }

        private void LoadExams()
        {
            try
            {
                var da = new DataAccess();
                var dt = da.GetExams();
                cboExams.DataSource = dt;
                cboExams.DisplayMember = "Name";
                cboExams.ValueMember = "ExamID";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading exams: " + ex.Message);
            }
        }

        private void btnCreateExam_Click(object sender, EventArgs e)
        {
            var name = txtExamName.Text?.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Exam name cannot be empty.");
                return;
            }

            try
            {
                var da = new DataAccess();
                da.AddExam(name, 100);
                LoadExams();
                MessageBox.Show("Exam created: " + name);
                txtExamName.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating exam: " + ex.Message);
            }
        }

        private void LoadStudents()
        {
            try
            {
                connection.Open();
                string query = "SELECT StudentID, FirstName, LastName, StudentNumber, Department FROM Students ORDER BY StudentID DESC";
                using (var da = new SQLiteDataAdapter(query, connection))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvStudents.DataSource = dt;
                    if (dgvStudents.Columns.Contains("StudentID"))
                        dgvStudents.Columns["StudentID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading students: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            ClearInputs();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();
            string number = txtStudentNumber.Text.Trim();
            string dept = txtDepartment.Text.Trim();

            if (string.IsNullOrEmpty(first) || string.IsNullOrEmpty(number))
            {
                MessageBox.Show("First name and student number cannot be empty.");
                return;
            }

            try
            {
                connection.Open();
                string query = "INSERT INTO Students(FirstName, LastName, StudentNumber, Department) VALUES(@fn, @ln, @sn, @dep)";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@fn", first);
                    cmd.Parameters.AddWithValue("@ln", last);
                    cmd.Parameters.AddWithValue("@sn", number);
                    cmd.Parameters.AddWithValue("@dep", dept);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Student added.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add error: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            LoadStudents();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedStudentId < 0)
            {
                MessageBox.Show("Please select a student to update.");
                return;
            }

            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();
            string number = txtStudentNumber.Text.Trim();
            string dept = txtDepartment.Text.Trim();

            try
            {
                connection.Open();
                string query = "UPDATE Students SET FirstName=@fn, LastName=@ln, StudentNumber=@sn, Department=@dep WHERE StudentID=@id";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@fn", first);
                    cmd.Parameters.AddWithValue("@ln", last);
                    cmd.Parameters.AddWithValue("@sn", number);
                    cmd.Parameters.AddWithValue("@dep", dept);
                    cmd.Parameters.AddWithValue("@id", selectedStudentId);
                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                        MessageBox.Show("Updated.");
                    else
                        MessageBox.Show("No update performed.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            LoadStudents();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedStudentId < 0)
            {
                MessageBox.Show("Please select a student to delete.");
                return;
            }

            var confirm = MessageBox.Show("Are you sure you want to delete the selected student?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                connection.Open();
                string query = "DELETE FROM Students WHERE StudentID=@id";
                using (var cmd = new SQLiteCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@id", selectedStudentId);
                    int affected = cmd.ExecuteNonQuery();
                    if (affected > 0)
                        MessageBox.Show("Deleted.");
                    else
                        MessageBox.Show("Delete did not occur.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();
            }

            LoadStudents();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStudents();
            LoadExams();
        }

        private void ClearInputs()
        {
            txtFirstName.Text = "";
            txtLastName.Text = "";
            txtStudentNumber.Text = "";
            txtDepartment.Text = "";
            txtScore.Text = "";
            selectedStudentId = -1;
            selectedGradeId = -1;
            dgvStudents.ClearSelection();
            dgvGrades.DataSource = null;
        }

        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                selectedStudentId = -1;
                dgvGrades.DataSource = null;
                return;
            }

            var row = dgvStudents.SelectedRows[0];
            if (row == null) return;

            if (row.Cells["StudentID"].Value != DBNull.Value)
            {
                selectedStudentId = Convert.ToInt32(row.Cells["StudentID"].Value);
                txtFirstName.Text = row.Cells["FirstName"].Value?.ToString();
                txtLastName.Text = row.Cells["LastName"].Value?.ToString();
                txtStudentNumber.Text = row.Cells["StudentNumber"].Value?.ToString();
                txtDepartment.Text = row.Cells["Department"].Value?.ToString();

                LoadGradesForSelectedStudent();
            }
            else
            {
                selectedStudentId = -1;
                dgvGrades.DataSource = null;
            }
        }

        private void LoadGradesForSelectedStudent()
        {
            if (selectedStudentId < 0)
            {
                dgvGrades.DataSource = null;
                return;
            }

            try
            {
                var da = new DataAccess();
                var dt = da.GetGradesByStudent(selectedStudentId);
                dgvGrades.DataSource = dt;
                if (dgvGrades.Columns.Contains("GradeID")) dgvGrades.Columns["GradeID"].Visible = false;
                if (dgvGrades.Columns.Contains("StudentID")) dgvGrades.Columns["StudentID"].Visible = false;
                if (dgvGrades.Columns.Contains("ExamID")) dgvGrades.Columns["ExamID"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading grades: " + ex.Message);
            }
        }

        private void btnAddGrade_Click(object sender, EventArgs e)
        {
            if (selectedStudentId < 0)
            {
                MessageBox.Show("Please select a student first.");
                return;
            }

            if (cboExams.SelectedValue == null)
            {
                MessageBox.Show("Please select an exam.");
                return;
            }

            if (!int.TryParse(txtScore.Text.Trim(), out var score) || score < 0 || score > 100)
            {
                MessageBox.Show("Please enter a score between 0 and 100.");
                return;
            }

            try
            {
                var examId = Convert.ToInt32(cboExams.SelectedValue);
                var da = new DataAccess();
                da.AddGrade(selectedStudentId, examId, score);
                LoadGradesForSelectedStudent();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding grade: " + ex.Message);
            }
        }

        private void dgvGrades_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvGrades.SelectedRows.Count == 0)
            {
                selectedGradeId = -1;
                txtScore.Text = "";
                return;
            }

            var row = dgvGrades.SelectedRows[0];
            if (row == null) return;

            if (row.Cells["GradeID"].Value != DBNull.Value)
            {
                selectedGradeId = Convert.ToInt32(row.Cells["GradeID"].Value);
                txtScore.Text = row.Cells["Score"].Value?.ToString();
            }
            else
            {
                selectedGradeId = -1;
                txtScore.Text = "";
            }
        }

        private void btnDeleteGrade_Click(object sender, EventArgs e)
        {
            if (selectedGradeId < 0)
            {
                MessageBox.Show("Please select a grade to delete.");
                return;
            }

            try
            {
                var da = new DataAccess();
                da.DeleteGrade(selectedGradeId);
                LoadGradesForSelectedStudent();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting grade: " + ex.Message);
            }
        }
    }
}
