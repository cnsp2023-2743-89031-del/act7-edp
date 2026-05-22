using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FujiPootInformationSystem
{
    public class LoginForm : Form
    {
        private readonly TextBox emailBox;
        private readonly TextBox passwordBox;

        public LoginForm()
        {
            Text = "Login - FujiPoot Information System";
            Width = 1150;
            Height = 760;
            BackColor = Theme.Background;
            Font = Theme.BodyFont();
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var shell = UiFactory.CreateCard(20, 20, 1090, 680);
            shell.BackColor = Color.White;
            Controls.Add(shell);

            var left = new Panel { Left = 0, Top = 0, Width = 560, Height = 680, BackColor = Theme.Primary };
            shell.Controls.Add(left);

            left.Controls.Add(UiFactory.CreateLabel("FP", 34, 34, 50, 40, Theme.TitleFont(16), Color.White));
            left.Controls.Add(UiFactory.CreateLabel("FujiPoot Information System", 92, 34, 400, 34, Theme.TitleFont(14), Color.White));
            left.Controls.Add(UiFactory.CreateLabel("Welcome back to your information system.", 34, 110, 470, 80, Theme.HeaderFont(22), Color.White));
            left.Controls.Add(UiFactory.CreateWrappedLabel("Sign in using your active account from the MySQL database. This activity demonstrates user authentication, password recovery, and user management.", 34, 205, 455, Theme.BodyFont(11), Color.White));

            AddFeature(left, "User authentication using MySQL", 34, 320);
            AddFeature(left, "Active and inactive account validation", 34, 390);
            AddFeature(left, "Connected to Activity 3 database: pokemon_db", 34, 460);

            var right = new Panel { Left = 560, Top = 0, Width = 530, Height = 680, BackColor = Color.White };
            shell.Controls.Add(right);

            right.Controls.Add(UiFactory.CreateLabel("User Access", 54, 70, 160, 24, Theme.SmallFont(10), Theme.Primary));
            right.Controls.Add(UiFactory.CreateLabel("Sign in", 54, 100, 220, 44, Theme.HeaderFont(24), Theme.Text));
            right.Controls.Add(UiFactory.CreateWrappedLabel("Enter your username/email and password.", 54, 146, 350, Theme.BodyFont(10), Theme.Muted));

            right.Controls.Add(UiFactory.CreateLabel("Username or Email", 54, 210, 180, 24, Theme.BodyFont(10), Theme.Text));
            emailBox = UiFactory.CreateTextBox(54, 238, 380);
            emailBox.Text = "admin";
            right.Controls.Add(emailBox);

            right.Controls.Add(UiFactory.CreateLabel("Password", 54, 300, 100, 24, Theme.BodyFont(10), Theme.Text));

            var forgot = new LinkLabel { Text = "Forgot Password?", Left = 290, Top = 300, Width = 150, LinkColor = Theme.Primary, Font = Theme.BodyFont(10) };
            forgot.Click += (s, e) => Navigation.Open(this, new PasswordRecoveryForm());
            right.Controls.Add(forgot);

            passwordBox = UiFactory.CreateTextBox(54, 328, 380);
            passwordBox.PasswordChar = '•';
            passwordBox.Text = "admin123";
            right.Controls.Add(passwordBox);

            var loginButton = UiFactory.CreateButton("Login to Dashboard", 54, 404, 380, 42, Theme.Primary, Color.White);
            loginButton.Click += LoginButton_Click;
            right.Controls.Add(loginButton);

            var userButton = UiFactory.CreateButton("User Management", 54, 458, 180, 40, Color.White, Color.Black);
            userButton.Click += (s, e) => Navigation.Open(this, new UserManagementForm());
            right.Controls.Add(userButton);

            var aboutButton = UiFactory.CreateButton("About Program", 254, 458, 180, 40, Color.White, Color.Black);
            aboutButton.Click += (s, e) => Navigation.Open(this, new AboutProgramForm());
            right.Controls.Add(aboutButton);

            right.Controls.Add(UiFactory.CreateLabel("Default demo login:", 54, 530, 220, 22, Theme.SmallFont(9), Theme.Muted));
            right.Controls.Add(UiFactory.CreateLabel("Username: admin  |  Password: admin123", 54, 552, 330, 22, Theme.SmallFont(9.5f), Theme.Text));
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            string login = emailBox.Text.Trim();
            string password = passwordBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username/email and password.", "Login Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseConnection db = new DatabaseConnection();
                using MySqlConnection conn = db.GetConnection();
                conn.Open();

                string query = @"SELECT user_id, full_name, role, status 
                                 FROM user_accounts 
                                 WHERE (username = @login OR email = @login) AND password = @password 
                                 LIMIT 1";

                using MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);

                using MySqlDataReader reader = cmd.ExecuteReader();

                if (!reader.Read())
                {
                    MessageBox.Show("Invalid username/email or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string status = reader["status"].ToString() ?? "Inactive";
                if (status != "Active")
                {
                    MessageBox.Show("This account is inactive. Please contact the administrator.", "Inactive Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string fullName = reader["full_name"].ToString() ?? "User";
                string role = reader["role"].ToString() ?? "User";

                MessageBox.Show($"Welcome, {fullName}!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Navigation.Open(this, new DashboardForm(fullName, role));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error:\n" + ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddFeature(Control parent, string text, int x, int y)
        {
            var card = new Panel { Left = x, Top = y, Width = 450, Height = 52, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            card.Controls.Add(UiFactory.CreateLabel("•", 12, 13, 18, 20, Theme.TitleFont(14), Theme.Primary));
            card.Controls.Add(UiFactory.CreateLabel(text, 34, 14, 390, 24, Theme.BodyFont(10), Color.Black));
            parent.Controls.Add(card);
        }
    }
}
