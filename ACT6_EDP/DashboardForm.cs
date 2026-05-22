using System.Drawing;
using System.Windows.Forms;

namespace FujiPootInformationSystem
{
    public class DashboardForm : Form
    {
        public DashboardForm(string fullName = "Administrator", string role = "Admin")
        {
            Text = "Dashboard - FujiPoot Information System";
            Width = 1280;
            Height = 780;
            BackColor = Theme.Background;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var sidebar = new Panel { Left = 0, Top = 0, Width = 220, Height = 780, BackColor = Color.FromArgb(15, 23, 42) };
            Controls.Add(sidebar);

            sidebar.Controls.Add(UiFactory.CreateLabel("FP", 20, 26, 40, 28, Theme.TitleFont(16), Color.White));
            sidebar.Controls.Add(UiFactory.CreateLabel("FujiPoot", 62, 28, 120, 24, Theme.TitleFont(13), Color.White));

            var btnDash = UiFactory.CreateSidebarButton("Dashboard", 96);
            sidebar.Controls.Add(btnDash);

            var btnUsers = UiFactory.CreateSidebarButton("User Management", 148);
            btnUsers.Click += (s, e) => Navigation.Open(this, new UserManagementForm());
            sidebar.Controls.Add(btnUsers);

            var btnAbout = UiFactory.CreateSidebarButton("About Program", 200);
            btnAbout.Click += (s, e) => Navigation.Open(this, new AboutProgramForm());
            sidebar.Controls.Add(btnAbout);

            var btnReports = UiFactory.CreateSidebarButton("Report Generator", 252);
            btnReports.Click += (s, e) => Navigation.Open(this, new ReportGeneratorForm());
            sidebar.Controls.Add(btnReports);

            var btnRecovery = UiFactory.CreateSidebarButton("Password Recovery", 304);
            btnRecovery.Click += (s, e) => Navigation.Open(this, new PasswordRecoveryForm());
            sidebar.Controls.Add(btnRecovery);

            var btnLogout = UiFactory.CreateSidebarButton("Logout", 356);
            btnLogout.Click += (s, e) => Navigation.Open(this, new LoginForm());
            sidebar.Controls.Add(btnLogout);
            var btnTrainer = UiFactory.CreateSidebarButton("Trainer Transaction", 408);
            btnTrainer.Click += (s, e) => Navigation.Open(this, new TrainerTransactionForm());
            sidebar.Controls.Add(btnTrainer);

            var btnPokemon = UiFactory.CreateSidebarButton("Pokemon Transaction", 460);
            btnPokemon.Click += (s, e) => Navigation.Open(this, new PokemonTransactionForm());
            sidebar.Controls.Add(btnPokemon);

            var btnAssign = UiFactory.CreateSidebarButton("Assignment", 512);
            btnAssign.Click += (s, e) => Navigation.Open(this, new TrainerPokemonTransactionForm());
            sidebar.Controls.Add(btnAssign);


            var topbar = UiFactory.CreateCard(236, 18, 1018, 70);
            Controls.Add(topbar);
            topbar.Controls.Add(UiFactory.CreateLabel("Dashboard", 20, 20, 220, 28, Theme.TitleFont(14), Theme.Text));
            topbar.Controls.Add(UiFactory.CreateLabel($"Logged in as: {fullName} ({role})", 690, 22, 300, 26, Theme.SmallFont(9.5f), Theme.Muted));

            var hero = UiFactory.CreateCard(236, 106, 1018, 150);
            Controls.Add(hero);
            hero.Controls.Add(UiFactory.CreateLabel("Welcome Back", 20, 16, 180, 20, Theme.SmallFont(10), Theme.Primary));
            hero.Controls.Add(UiFactory.CreateLabel($"Hello, {fullName}", 20, 38, 520, 34, Theme.HeaderFont(20), Theme.Text));
            hero.Controls.Add(UiFactory.CreateWrappedLabel("This dashboard connects Activity 4's user interface with Activity 3's MySQL database. Use User Management to add, update, activate, inactivate, list, and search accounts.", 20, 78, 760, Theme.BodyFont(10), Theme.Muted));

            Controls.Add(UiFactory.CreateStatCard("Database", "pokemon_db", Theme.Primary, 236, 276));
            Controls.Add(UiFactory.CreateStatCard("Authentication", "Active", Theme.Success, 456, 276));
            Controls.Add(UiFactory.CreateStatCard("User Module", "Ready", Theme.Warning, 676, 276));
            Controls.Add(UiFactory.CreateStatCard("Connection", "MySQL", Theme.Primary, 896, 276));

            var activity = UiFactory.CreateCard(236, 416, 620, 320);
            Controls.Add(activity);
            activity.Controls.Add(UiFactory.CreateLabel("Required Functionalities", 18, 16, 250, 26, Theme.TitleFont(13), Theme.Text));
            activity.Controls.Add(UiFactory.CreateWrappedLabel("✓ User Authentication\n✓ Password Recovery\n✓ User Management\n✓ Add Account\n✓ Update Account Profile\n✓ Activate Account\n✓ Inactivate Account\n✓ Account List and Search\n✓ Public MySQL Connection Class", 28, 58, 520, Theme.BodyFont(11), Theme.Text));

            var shortcuts = UiFactory.CreateCard(874, 416, 380, 320);
            Controls.Add(shortcuts);
            shortcuts.Controls.Add(UiFactory.CreateLabel("Quick Shortcuts", 18, 16, 220, 26, Theme.TitleFont(13), Theme.Text));

            var openUsers = UiFactory.CreateButton("Open User Management", 38, 68, 300, 46, Theme.Primary, Color.White);
            openUsers.Click += (s, e) => Navigation.Open(this, new UserManagementForm());
            shortcuts.Controls.Add(openUsers);

            var openReports = UiFactory.CreateButton("Open Report Generator", 38, 132, 300, 46, Color.White, Color.Black);
            openReports.Click += (s, e) => Navigation.Open(this, new ReportGeneratorForm());
            shortcuts.Controls.Add(openReports);

            var openAbout = UiFactory.CreateButton("About Program", 38, 196, 300, 46, Color.White, Color.Black);
            openAbout.Click += (s, e) => Navigation.Open(this, new AboutProgramForm());
            shortcuts.Controls.Add(openAbout);
        }
    }
}
