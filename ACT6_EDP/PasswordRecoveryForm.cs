using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FujiPootInformationSystem
{
    public class PasswordRecoveryForm : Form
    {
        private readonly TextBox emailBox;
        private readonly TextBox newPasswordBox;

        public PasswordRecoveryForm()
        {
            Text = "Password Recovery - FujiPoot Information System";
            Width = 1150;
            Height = 760;
            BackColor = Theme.Background;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var shell = UiFactory.CreateCard(20, 20, 1090, 680);
            shell.BackColor = Color.White;
            Controls.Add(shell);

            var left = new Panel { Left = 0, Top = 0, Width = 560, Height = 680, BackColor = Theme.Primary };
            shell.Controls.Add(left);

            left.Controls.Add(UiFactory.CreateLabel("FujiPoot Information System", 38, 42, 360, 28, Theme.TitleFont(14), Color.White));
            left.Controls.Add(UiFactory.CreateLabel("Recover account access safely.", 38, 110, 460, 76, Theme.HeaderFont(22), Color.White));
            left.Controls.Add(UiFactory.CreateWrappedLabel("Enter the registered email address and set a new password. The system will update the account if the email exists in MySQL.", 38, 198, 440, Theme.BodyFont(11), Color.White));

            AddFeature(left, "Email verification using database record", 38, 320);
            AddFeature(left, "Password reset functionality", 38, 390);
            AddFeature(left, "Back-to-login navigation", 38, 460);

            var right = new Panel { Left = 560, Top = 0, Width = 530, Height = 680, BackColor = Color.White };
            shell.Controls.Add(right);

            right.Controls.Add(UiFactory.CreateLabel("Account Recovery", 56, 82, 180, 24, Theme.SmallFont(10), Theme.Primary));
            right.Controls.Add(UiFactory.CreateLabel("Reset Password", 56, 114, 320, 44, Theme.HeaderFont(20), Theme.Text));
            right.Controls.Add(UiFactory.CreateWrappedLabel("Enter your registered email and your new password.", 56, 160, 360, Theme.BodyFont(10), Theme.Muted));

            right.Controls.Add(UiFactory.CreateLabel("Registered Email", 56, 234, 180, 22, Theme.BodyFont(10), Theme.Text));
            emailBox = UiFactory.CreateTextBox(56, 262, 380);
            right.Controls.Add(emailBox);

            right.Controls.Add(UiFactory.CreateLabel("New Password", 56, 316, 180, 22, Theme.BodyFont(10), Theme.Text));
            newPasswordBox = UiFactory.CreateTextBox(56, 344, 380);
            newPasswordBox.PasswordChar = '•';
            right.Controls.Add(newPasswordBox);

            var resetButton = UiFactory.CreateButton("Reset Password", 56, 410, 380, 42, Theme.Primary, Color.White);
            resetButton.Click += ResetButton_Click;
            right.Controls.Add(resetButton);

            var backButton = UiFactory.CreateButton("Back to Login", 56, 464, 380, 40, Color.White, Color.Black);
            backButton.Click += (s, e) => Navigation.Open(this, new LoginForm());
            right.Controls.Add(backButton);

            var info = UiFactory.CreateCard(56, 540, 380, 90);
            info.BackColor = Color.White;
            info.Controls.Add(UiFactory.CreateWrappedLabel("Demo: use admin@fujipoot.edu to reset the default admin account password.", 14, 14, 340, Theme.SmallFont(9.5f), Theme.Primary));
            right.Controls.Add(info);
        }

        private void ResetButton_Click(object? sender, EventArgs e)
        {
            string email = emailBox.Text.Trim();
            string newPassword = newPasswordBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Please enter email and new password.", "Missing Details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DatabaseConnection db = new DatabaseConnection();
                using MySqlConnection conn = db.GetConnection();
                conn.Open();

                string query = "UPDATE user_accounts SET password = @password WHERE email = @email";
                using MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@password", newPassword);
                cmd.Parameters.AddWithValue("@email", email);

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    MessageBox.Show("Password has been reset successfully.", "Password Recovery", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("No account found with that email.", "Account Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            card.Controls.Add(UiFactory.CreateLabel(text, 34, 15, 390, 24, Theme.BodyFont(10), Color.Black));
            parent.Controls.Add(card);
        }
    }
}
