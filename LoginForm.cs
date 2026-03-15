using System;
using System.Windows.Forms;

namespace StudentExamManagement
{
    public partial class LoginForm : Form
    {
        private DataAccess db = new DataAccess();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var user = txtUser.Text.Trim();
            var pass = txtPass.Text;

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Enter username and password.");
                return;
            }

            try
            {
                var role = db.ValidateUser(user, pass);
                if (role != null)
                {
                    Auth.CurrentUser = user;
                    Auth.CurrentUserRole = role;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Login failed. Invalid username or password.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}