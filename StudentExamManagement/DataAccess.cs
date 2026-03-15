using System;
using System.Data;
using System.Data.SQLite;
using System.Security.Cryptography;
using System.Text;

namespace StudentExamManagement
{
    public class DataAccess
    {
        private readonly string _connectionString = "Data Source=school.db;Version=3;";

        public void InitializeDatabase()
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();

                using (var pragma = conn.CreateCommand())
                {
                    pragma.CommandText = "PRAGMA foreign_keys = ON;";
                    pragma.ExecuteNonQuery();
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Students(
                        StudentID INTEGER PRIMARY KEY AUTOINCREMENT,
                        FirstName TEXT,
                        LastName TEXT,
                        StudentNumber TEXT,
                        Department TEXT
                    );";
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Users(
                        UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT UNIQUE,
                        PasswordHash TEXT,
                        Role TEXT
                    );";
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Exams(
                        ExamID INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        MaxScore INTEGER NOT NULL DEFAULT 100
                    );";
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Grades(
                        GradeID INTEGER PRIMARY KEY AUTOINCREMENT,
                        StudentID INTEGER NOT NULL,
                        ExamID INTEGER NOT NULL,
                        Score INTEGER NOT NULL,
                        FOREIGN KEY(StudentID) REFERENCES Students(StudentID) ON DELETE CASCADE,
                        FOREIGN KEY(ExamID) REFERENCES Exams(ExamID) ON DELETE CASCADE
                    );";
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(1) FROM Users WHERE Username = @u";
                    cmd.Parameters.AddWithValue("@u", "admin");
                    var exists = Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    if (!exists)
                    {
                        using (var ins = conn.CreateCommand())
                        {
                            ins.CommandText = "INSERT INTO Users(Username, PasswordHash, Role) VALUES(@u, @p, @r)";
                            ins.Parameters.AddWithValue("@u", "admin");
                            ins.Parameters.AddWithValue("@p", HashPassword("admin"));
                            ins.Parameters.AddWithValue("@r", "Admin");
                            ins.ExecuteNonQuery();
                        }
                    }
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE Users SET PasswordHash = @p WHERE Username = @u";
                    cmd.Parameters.AddWithValue("@p", HashPassword("admin"));
                    cmd.Parameters.AddWithValue("@u", "admin");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetStudents()
        {
            var dt = new DataTable();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var da = new SQLiteDataAdapter("SELECT StudentID, FirstName, LastName, StudentNumber, Department FROM Students ORDER BY StudentID DESC", conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public int AddStudent(string firstName, string lastName, string studentNumber, string department)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO Students(FirstName, LastName, StudentNumber, Department) VALUES(@fn, @ln, @sn, @dep)";
                    cmd.Parameters.AddWithValue("@fn", firstName);
                    cmd.Parameters.AddWithValue("@ln", lastName);
                    cmd.Parameters.AddWithValue("@sn", studentNumber);
                    cmd.Parameters.AddWithValue("@dep", department);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int UpdateStudent(int id, string firstName, string lastName, string studentNumber, string department)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE Students SET FirstName=@fn, LastName=@ln, StudentNumber=@sn, Department=@dep WHERE StudentID=@id";
                    cmd.Parameters.AddWithValue("@fn", firstName);
                    cmd.Parameters.AddWithValue("@ln", lastName);
                    cmd.Parameters.AddWithValue("@sn", studentNumber);
                    cmd.Parameters.AddWithValue("@dep", department);
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int DeleteStudent(int id)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Students WHERE StudentID=@id";
                    cmd.Parameters.AddWithValue("@id", id);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int CreateUser(string username, string password, string role)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO Users(Username, PasswordHash, Role) VALUES(@u, @p, @r)";
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", HashPassword(password));
                    cmd.Parameters.AddWithValue("@r", role);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public string ValidateUser(string username, string password)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT Role, PasswordHash FROM Users WHERE Username=@u";
                    cmd.Parameters.AddWithValue("@u", username);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var storedHash = reader["PasswordHash"] as string;
                            var role = reader["Role"] as string;
                            if (storedHash == HashPassword(password))
                                return role;
                        }
                    }
                }
            }
            return null;
        }

        public DataTable GetExams()
        {
            var dt = new DataTable();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var da = new SQLiteDataAdapter("SELECT ExamID, Name, MaxScore FROM Exams ORDER BY ExamID DESC", conn))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public int AddExam(string name, int maxScore = 100)
        {
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Exam name is required", nameof(name));
            if (maxScore <= 0 || maxScore > 100) throw new ArgumentOutOfRangeException(nameof(maxScore), "MaxScore must be between 1 and 100");

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO Exams(Name, MaxScore) VALUES(@n, @m)";
                    cmd.Parameters.AddWithValue("@n", name);
                    cmd.Parameters.AddWithValue("@m", maxScore);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetGradesByStudent(int studentId)
        {
            var dt = new DataTable();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string q = @"SELECT g.GradeID, g.StudentID, s.FirstName || ' ' || s.LastName as StudentName, g.ExamID, e.Name as ExamName, g.Score
                             FROM Grades g
                             JOIN Exams e ON g.ExamID = e.ExamID
                             JOIN Students s ON g.StudentID = s.StudentID
                             WHERE g.StudentID = @sid
                             ORDER BY g.GradeID DESC";
                using (var da = new SQLiteDataAdapter(q, conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@sid", studentId);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable GetGradesByExam(int examId)
        {
            var dt = new DataTable();
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                string q = @"SELECT g.GradeID, g.ExamID, e.Name as ExamName, g.StudentID, s.FirstName || ' ' || s.LastName as StudentName, g.Score
                             FROM Grades g
                             JOIN Exams e ON g.ExamID = e.ExamID
                             JOIN Students s ON g.StudentID = s.StudentID
                             WHERE g.ExamID = @eid
                             ORDER BY g.GradeID DESC";
                using (var da = new SQLiteDataAdapter(q, conn))
                {
                    da.SelectCommand.Parameters.AddWithValue("@eid", examId);
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public int AddGrade(int studentId, int examId, int score)
        {
            if (score < 0 || score > 100) throw new ArgumentOutOfRangeException(nameof(score), "Score must be between 0 and 100.");

            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO Grades(StudentID, ExamID, Score) VALUES(@sid, @eid, @s)";
                    cmd.Parameters.AddWithValue("@sid", studentId);
                    cmd.Parameters.AddWithValue("@eid", examId);
                    cmd.Parameters.AddWithValue("@s", score);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int UpdateGrade(int gradeId, int score)
        {
            if (score < 0 || score > 100) throw new ArgumentOutOfRangeException(nameof(score), "Score must be between 0 and 100.");
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "UPDATE Grades SET Score=@s WHERE GradeID=@gid";
                    cmd.Parameters.AddWithValue("@s", score);
                    cmd.Parameters.AddWithValue("@gid", gradeId);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public int DeleteGrade(int gradeId)
        {
            using (var conn = new SQLiteConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM Grades WHERE GradeID=@gid";
                    cmd.Parameters.AddWithValue("@gid", gradeId);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        private string HashPassword(string password)
        {
            if (password == null) return null;
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha.ComputeHash(bytes);
                var sb = new StringBuilder();
                foreach (var b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}