using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FujiPootInformationSystem
{
    public class UserManagementForm : Form
    {
        private readonly TextBox idBox;
        private readonly TextBox fullNameBox;
        private readonly TextBox usernameBox;
        private readonly TextBox emailBox;
        private readonly TextBox passwordBox;
        private readonly ComboBox roleBox;
        private readonly ComboBox statusBox;
        private readonly TextBox searchBox;
        private readonly DataGridView grid;

        public UserManagementForm()
        {
            Text = "User Management - FujiPoot Information System";
            Width = 1280;
            Height = 800;
            BackColor = Theme.Background;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var sidebar = new Panel { Left = 0, Top = 0, Width = 220, Height = 800, BackColor = Color.FromArgb(15, 23, 42) };
            Controls.Add(sidebar);

            sidebar.Controls.Add(UiFactory.CreateLabel("FP", 20, 26, 40, 28, Theme.TitleFont(16), Color.White));
            sidebar.Controls.Add(UiFactory.CreateLabel("FujiPoot", 62, 28, 120, 24, Theme.TitleFont(13), Color.White));

            var btnDash = UiFactory.CreateSidebarButton("Dashboard", 96);
            btnDash.Click += (s, e) => Navigation.Open(this, new DashboardForm());
            sidebar.Controls.Add(btnDash);

            var btnUsers = UiFactory.CreateSidebarButton("User Management", 148);
            sidebar.Controls.Add(btnUsers);

            var btnRecovery = UiFactory.CreateSidebarButton("Password Recovery", 200);
            btnRecovery.Click += (s, e) => Navigation.Open(this, new PasswordRecoveryForm());
            sidebar.Controls.Add(btnRecovery);

            var btnLogout = UiFactory.CreateSidebarButton("Logout", 252);
            btnLogout.Click += (s, e) => Navigation.Open(this, new LoginForm());
            sidebar.Controls.Add(btnLogout);

            var topbar = UiFactory.CreateCard(236, 18, 1018, 70);
            Controls.Add(topbar);
            topbar.Controls.Add(UiFactory.CreateLabel("User Management", 20, 20, 300, 28, Theme.TitleFont(14), Theme.Text));

            var formCard = UiFactory.CreateCard(236, 106, 360, 610);
            Controls.Add(formCard);
            formCard.Controls.Add(UiFactory.CreateLabel("Account Profile", 20, 18, 220, 26, Theme.TitleFont(13), Theme.Text));

            formCard.Controls.Add(UiFactory.CreateLabel("Account ID", 20, 58, 120, 22, Theme.BodyFont(10), Theme.Text));
            idBox = UiFactory.CreateTextBox(20, 82, 300);
            idBox.ReadOnly = true;
            formCard.Controls.Add(idBox);

            formCard.Controls.Add(UiFactory.CreateLabel("Full Name", 20, 126, 120, 22, Theme.BodyFont(10), Theme.Text));
            fullNameBox = UiFactory.CreateTextBox(20, 150, 300);
            formCard.Controls.Add(fullNameBox);

            formCard.Controls.Add(UiFactory.CreateLabel("Username", 20, 194, 120, 22, Theme.BodyFont(10), Theme.Text));
            usernameBox = UiFactory.CreateTextBox(20, 218, 300);
            formCard.Controls.Add(usernameBox);

            formCard.Controls.Add(UiFactory.CreateLabel("Email", 20, 262, 120, 22, Theme.BodyFont(10), Theme.Text));
            emailBox = UiFactory.CreateTextBox(20, 286, 300);
            formCard.Controls.Add(emailBox);

            formCard.Controls.Add(UiFactory.CreateLabel("Password", 20, 330, 120, 22, Theme.BodyFont(10), Theme.Text));
            passwordBox = UiFactory.CreateTextBox(20, 354, 300);
            formCard.Controls.Add(passwordBox);

            formCard.Controls.Add(UiFactory.CreateLabel("Role", 20, 398, 120, 22, Theme.BodyFont(10), Theme.Text));
            roleBox = new ComboBox { Left = 20, Top = 422, Width = 300, Height = 32, DropDownStyle = ComboBoxStyle.DropDownList };
            roleBox.Items.AddRange(new[] { "Admin", "Staff", "User" });
            roleBox.SelectedIndex = 0;
            formCard.Controls.Add(roleBox);

            formCard.Controls.Add(UiFactory.CreateLabel("Status", 20, 466, 120, 22, Theme.BodyFont(10), Theme.Text));
            statusBox = new ComboBox { Left = 20, Top = 490, Width = 300, Height = 32, DropDownStyle = ComboBoxStyle.DropDownList };
            statusBox.Items.AddRange(new[] { "Active", "Inactive" });
            statusBox.SelectedIndex = 0;
            formCard.Controls.Add(statusBox);

            var addButton = UiFactory.CreateButton("Add", 20, 544, 70, 38, Theme.Primary, Color.White);
            addButton.Click += AddButton_Click;
            formCard.Controls.Add(addButton);

            var updateButton = UiFactory.CreateButton("Update", 98, 544, 80, 38, Color.White, Color.Black);
            updateButton.Click += UpdateButton_Click;
            formCard.Controls.Add(updateButton);

            var clearButton = UiFactory.CreateButton("Clear", 188, 544, 70, 38, Color.White, Color.Black);
            clearButton.Click += (s, e) => ClearFields();
            formCard.Controls.Add(clearButton);

            var listCard = UiFactory.CreateCard(616, 106, 638, 610);
            Controls.Add(listCard);
            listCard.Controls.Add(UiFactory.CreateLabel("Account List / Search", 20, 18, 260, 26, Theme.TitleFont(13), Theme.Text));

            searchBox = UiFactory.CreateTextBox(20, 58, 330);
            listCard.Controls.Add(searchBox);

            var searchButton = UiFactory.CreateButton("Search", 366, 56, 90, 36, Theme.Primary, Color.White);
            searchButton.Click += (s, e) => LoadAccounts(searchBox.Text.Trim());
            listCard.Controls.Add(searchButton);

            var refreshButton = UiFactory.CreateButton("Refresh", 466, 56, 90, 36, Color.White, Color.Black);
            refreshButton.Click += (s, e) => LoadAccounts();
            listCard.Controls.Add(refreshButton);

            grid = new DataGridView
            {
                Left = 20,
                Top = 110,
                Width = 596,
                Height = 380,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            grid.CellClick += Grid_CellClick;
            listCard.Controls.Add(grid);

            var activeButton = UiFactory.CreateButton("Activate Account", 20, 512, 160, 40, Theme.Primary, Color.White);
            activeButton.Click += (s, e) => ChangeStatus("Active");
            listCard.Controls.Add(activeButton);

            var inactiveButton = UiFactory.CreateButton("Inactivate Account", 196, 512, 170, 40, Color.White, Color.Black);
            inactiveButton.Click += (s, e) => ChangeStatus("Inactive");
            listCard.Controls.Add(inactiveButton);

            var backButton = UiFactory.CreateButton("Back to Dashboard", 386, 512, 170, 40, Color.White, Color.Black);
            backButton.Click += (s, e) => Navigation.Open(this, new DashboardForm());
            listCard.Controls.Add(backButton);

            LoadAccounts();
        }

        private void AddButton_Click(object? sender, EventArgs e)
        {
            if (!ValidateFields()) return;

            try
            {
                using MySqlConnection conn = new DatabaseConnection().GetConnection();
                conn.Open();

                string query = @"INSERT INTO user_accounts (full_name, username, email, password, role, status)
                                 VALUES (@full_name, @username, @email, @password, @role, @status)";

                using MySqlCommand cmd = new MySqlCommand(query, conn);
                AddParameters(cmd);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Account added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add account failed:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateButton_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(idBox.Text))
            {
                MessageBox.Show("Please select an account to update.", "No Account Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateFields()) return;

            try
            {
                using MySqlConnection conn = new DatabaseConnection().GetConnection();
                conn.Open();

                string query = @"UPDATE user_accounts 
                                 SET full_name=@full_name, username=@username, email=@email, password=@password, role=@role, status=@status
                                 WHERE user_id=@user_id";

                using MySqlCommand cmd = new MySqlCommand(query, conn);
                AddParameters(cmd);
                cmd.Parameters.AddWithValue("@user_id", idBox.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Account updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ChangeStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(idBox.Text))
            {
                MessageBox.Show("Please select an account first.", "No Account Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using MySqlConnection conn = new DatabaseConnection().GetConnection();
                conn.Open();

                string query = "UPDATE user_accounts SET status=@status WHERE user_id=@user_id";
                using MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@user_id", idBox.Text);
                cmd.ExecuteNonQuery();

                MessageBox.Show($"Account set to {status}.", "Status Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadAccounts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Status update failed:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAccounts(string keyword = "")
        {
            try
            {
                using MySqlConnection conn = new DatabaseConnection().GetConnection();
                conn.Open();

                string query = @"SELECT user_id, full_name, username, email, role, status, created_at 
                                 FROM user_accounts
                                 WHERE full_name LIKE @keyword OR username LIKE @keyword OR email LIKE @keyword OR role LIKE @keyword OR status LIKE @keyword
                                 ORDER BY user_id DESC";

                using MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                using MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                DataTable table = new DataTable();
                adapter.Fill(table);
                grid.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load accounts:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = grid.Rows[e.RowIndex];

            idBox.Text = row.Cells["user_id"].Value?.ToString();
            fullNameBox.Text = row.Cells["full_name"].Value?.ToString();
            usernameBox.Text = row.Cells["username"].Value?.ToString();
            emailBox.Text = row.Cells["email"].Value?.ToString();
            roleBox.Text = row.Cells["role"].Value?.ToString();
            statusBox.Text = row.Cells["status"].Value?.ToString();

            try
            {
                using MySqlConnection conn = new DatabaseConnection().GetConnection();
                conn.Open();

                string query = "SELECT password FROM user_accounts WHERE user_id=@user_id";
                using MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user_id", idBox.Text);
                passwordBox.Text = cmd.ExecuteScalar()?.ToString() ?? "";
            }
            catch
            {
                passwordBox.Text = "";
            }
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(fullNameBox.Text) ||
                string.IsNullOrWhiteSpace(usernameBox.Text) ||
                string.IsNullOrWhiteSpace(emailBox.Text) ||
                string.IsNullOrWhiteSpace(passwordBox.Text))
            {
                MessageBox.Show("Please complete all account fields.", "Missing Details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void AddParameters(MySqlCommand cmd)
        {
            cmd.Parameters.AddWithValue("@full_name", fullNameBox.Text.Trim());
            cmd.Parameters.AddWithValue("@username", usernameBox.Text.Trim());
            cmd.Parameters.AddWithValue("@email", emailBox.Text.Trim());
            cmd.Parameters.AddWithValue("@password", passwordBox.Text.Trim());
            cmd.Parameters.AddWithValue("@role", roleBox.Text);
            cmd.Parameters.AddWithValue("@status", statusBox.Text);
        }

        private void ClearFields()
        {
            idBox.Text = "";
            fullNameBox.Text = "";
            usernameBox.Text = "";
            emailBox.Text = "";
            passwordBox.Text = "";
            roleBox.SelectedIndex = 0;
            statusBox.SelectedIndex = 0;
            searchBox.Text = "";
        }
    }
}
