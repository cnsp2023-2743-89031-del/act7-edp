using System.Drawing;
using System.Windows.Forms;

namespace FujiPootInformationSystem
{
    public class AboutProgramForm : Form
    {
        public AboutProgramForm()
        {
            Text = "About Program - FujiPoot Information System";
            Width = 1150;
            Height = 760;
            BackColor = Theme.Background;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            var header = UiFactory.CreateCard(20, 20, 1090, 80);
            Controls.Add(header);
            header.Controls.Add(UiFactory.CreateLabel("About the Program", 24, 20, 360, 40, Theme.HeaderFont(20), Theme.Text));

            var loginButton = UiFactory.CreateButton("Login", 790, 20, 120, 36, Color.White, Color.Black);
            loginButton.Click += (s, e) => Navigation.Open(this, new LoginForm());
            header.Controls.Add(loginButton);

            var dashButton = UiFactory.CreateButton("Open Dashboard", 930, 20, 136, 36, Theme.Primary, Color.White);
            dashButton.Click += (s, e) => Navigation.Open(this, new DashboardForm());
            header.Controls.Add(dashButton);

            var hero = UiFactory.CreateCard(20, 118, 1090, 150);
            Controls.Add(hero);
            hero.Controls.Add(UiFactory.CreateLabel("System Overview", 24, 18, 180, 24, Theme.SmallFont(10), Theme.Primary));
            hero.Controls.Add(UiFactory.CreateLabel("FujiPoot Information System", 24, 44, 460, 34, Theme.HeaderFont(22), Theme.Text));
            hero.Controls.Add(UiFactory.CreateWrappedLabel("FujiPoot Information System is a Windows Forms program connected to a MySQL database. It demonstrates login authentication, password recovery, account management, and report preview functions.", 24, 82, 980, Theme.BodyFont(10), Theme.Muted));

            var desc = UiFactory.CreateCard(20, 288, 530, 250);
            Controls.Add(desc);
            desc.Controls.Add(UiFactory.CreateLabel("Program Description", 20, 18, 240, 28, Theme.TitleFont(13), Theme.Text));
            desc.Controls.Add(UiFactory.CreateWrappedLabel("This program uses the database from Activity 3 and the user interface from Activity 4. It adds database-backed user authentication and account management features required for the continuation activity.", 20, 54, 470, Theme.BodyFont(10), Theme.Muted));
            desc.Controls.Add(UiFactory.CreateLabel("Database: pokemon_db", 20, 160, 400, 24, Theme.BodyFont(10), Theme.Text));
            desc.Controls.Add(UiFactory.CreateLabel("Table: user_accounts", 20, 188, 360, 24, Theme.BodyFont(10), Theme.Text));
            desc.Controls.Add(UiFactory.CreateLabel("Platform: C# Windows Forms + MySQL", 20, 216, 320, 24, Theme.BodyFont(10), Theme.Text));

            var objectives = UiFactory.CreateCard(580, 288, 530, 250);
            Controls.Add(objectives);
            objectives.Controls.Add(UiFactory.CreateLabel("Purpose and Objectives", 20, 18, 280, 28, Theme.TitleFont(13), Theme.Text));
            objectives.Controls.Add(Bullet("Authenticate users using MySQL records.", 20, 58));
            objectives.Controls.Add(Bullet("Provide password recovery/reset functionality.", 20, 98));
            objectives.Controls.Add(Bullet("Add, update, activate, and inactivate accounts.", 20, 138));
            objectives.Controls.Add(Bullet("Display and search account records.", 20, 178));

            Controls.Add(UiFactory.CreateStatCard("Authentication", "Ready", Theme.Primary, 20, 562));
            Controls.Add(UiFactory.CreateStatCard("User Module", "Complete", Theme.Success, 250, 562));
            Controls.Add(UiFactory.CreateStatCard("MySQL", "Connected", Theme.Warning, 480, 562));
        }

        private Control Bullet(string text, int x, int y)
        {
            var panel = new Panel { Left = x, Top = y, Width = 470, Height = 32, BackColor = Color.Transparent };
            panel.Controls.Add(UiFactory.CreateLabel("•", 0, 5, 16, 20, Theme.TitleFont(13), Theme.Primary));
            panel.Controls.Add(UiFactory.CreateLabel(text, 20, 4, 430, 24, Theme.BodyFont(10), Theme.Text));
            return panel;
        }
    }
}
