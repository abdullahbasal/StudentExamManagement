using System;
using System.Windows.Forms;
using System.Drawing;

namespace StudentExamManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var db = new DataAccess();
            db.InitializeDatabase();

            using (var login = new LoginForm())
            {
                var res = login.ShowDialog();
                if (res == DialogResult.OK && Auth.IsAuthenticated)
                {
                    Application.Run(new Form1());
                }
            }
        }
    }

    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnOk;
        private Button btnCancel;

        public LoginForm()
        {
            Text = "Login";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(320, 140);

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            var lblUser = new Label { Text = "Username:", Left = 10, Top = 15, Width = 70 };
            txtUsername = new TextBox { Left = 90, Top = 12, Width = 200 };

            var lblPass = new Label { Text = "Password:", Left = 10, Top = 45, Width = 70 };
            txtPassword = new TextBox { Left = 90, Top = 42, Width = 200, UseSystemPasswordChar = true };

            btnOk = new Button { Text = "Login", Left = 130, Width = 75, Top = 80 };
            btnCancel = new Button { Text = "Cancel", Left = 215, Width = 75, Top = 80, DialogResult = DialogResult.Cancel };

            btnOk.Click += BtnOk_Click;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            Controls.Add(lblUser);
            Controls.Add(txtUsername);
            Controls.Add(lblPass);
            Controls.Add(txtPassword);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text?.Trim();
            var password = txtPassword.Text ?? string.Empty;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Enter username and password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var da = new DataAccess();
                var role = da.ValidateUser(username, password);
                if (!string.IsNullOrEmpty(role))
                {
                    Auth.IsAuthenticated = true;
                    Auth.CurrentUser = username;
                    Auth.CurrentUserRole = role;

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return;
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during login: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public static class Auth
    {
        public static bool IsAuthenticated { get; set; } = false;
        public static string CurrentUser { get; set; }
        public static string CurrentUserRole { get; set; }
    }
}