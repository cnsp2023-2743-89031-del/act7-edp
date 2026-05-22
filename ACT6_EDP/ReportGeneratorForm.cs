using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace FujiPootInformationSystem
{
    public class ReportGeneratorForm : Form
    {
        private readonly ComboBox reportType;
        private readonly DataGridView grid;
        private DataTable currentTable = new();

        public ReportGeneratorForm()
        {
            Text = "Report Generation - FujiPoot Information System";
            Width = 1280;
            Height = 800;
            BackColor = Theme.Background;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            BuildSidebar();

            var topbar = UiFactory.CreateCard(236, 18, 1018, 70);
            Controls.Add(topbar);
            topbar.Controls.Add(UiFactory.CreateLabel("Report Generation Module", 20, 20, 350, 28, Theme.TitleFont(14), Theme.Text));

            var controlsCard = UiFactory.CreateCard(236, 106, 1018, 140);
            Controls.Add(controlsCard);
            controlsCard.Controls.Add(UiFactory.CreateLabel("Generate Report", 20, 16, 240, 26, Theme.TitleFont(13), Theme.Text));
            controlsCard.Controls.Add(UiFactory.CreateLabel("Report Template", 20, 54, 160, 20, Theme.BodyFont(10), Theme.Text));

            reportType = new ComboBox { Left = 20, Top = 78, Width = 300, Height = 32, DropDownStyle = ComboBoxStyle.DropDownList };
            reportType.Items.AddRange(new[]
            {
                "Trainer Transaction Report",
                "Pokemon Transaction Report",
                "Trainer Pokemon Assignment Report"
            });
            reportType.SelectedIndex = 0;
            controlsCard.Controls.Add(reportType);

            var generateButton = UiFactory.CreateButton("Generate", 344, 76, 120, 38, Theme.Primary, Color.White);
            generateButton.Click += (s, e) => GenerateReport();
            controlsCard.Controls.Add(generateButton);

            var excelButton = UiFactory.CreateButton("Export to Excel", 480, 76, 150, 38, Color.White, Color.Black);
            excelButton.Click += (s, e) => new ExcelReportExporter().Export(currentTable, reportType.Text);
            controlsCard.Controls.Add(excelButton);

            var note = UiFactory.CreateWrappedLabel("The Excel export creates a report template with system header, table records, signature placeholder, and graph.", 20, 116, 780, Theme.SmallFont(9), Theme.Muted);
            controlsCard.Controls.Add(note);

            var preview = UiFactory.CreateCard(236, 268, 1018, 448);
            Controls.Add(preview);
            preview.Controls.Add(UiFactory.CreateLabel("Report Preview Data Grid", 18, 16, 300, 26, Theme.TitleFont(13), Theme.Text));

            grid = new DataGridView
            {
                Left = 18,
                Top = 52,
                Width = 980,
                Height = 360,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            preview.Controls.Add(grid);

            GenerateReport();
        }

        private void BuildSidebar()
        {
            var sidebar = new Panel { Left = 0, Top = 0, Width = 220, Height = 800, BackColor = Color.FromArgb(15, 23, 42) };
            Controls.Add(sidebar);
            sidebar.Controls.Add(UiFactory.CreateLabel("FP", 20, 26, 40, 28, Theme.TitleFont(16), Color.White));
            sidebar.Controls.Add(UiFactory.CreateLabel("FujiPoot", 62, 28, 120, 24, Theme.TitleFont(13), Color.White));

            var dash = UiFactory.CreateSidebarButton("Dashboard", 96); dash.Click += (s, e) => Navigation.Open(this, new DashboardForm()); sidebar.Controls.Add(dash);
            var trainer = UiFactory.CreateSidebarButton("Trainer Transaction", 148); trainer.Click += (s, e) => Navigation.Open(this, new TrainerTransactionForm()); sidebar.Controls.Add(trainer);
            var pokemon = UiFactory.CreateSidebarButton("Pokemon Transaction", 200); pokemon.Click += (s, e) => Navigation.Open(this, new PokemonTransactionForm()); sidebar.Controls.Add(pokemon);
            var assign = UiFactory.CreateSidebarButton("Assignment", 252); assign.Click += (s, e) => Navigation.Open(this, new TrainerPokemonTransactionForm()); sidebar.Controls.Add(assign);
            sidebar.Controls.Add(UiFactory.CreateSidebarButton("Reports", 304));
            var logout = UiFactory.CreateSidebarButton("Logout", 356); logout.Click += (s, e) => Navigation.Open(this, new LoginForm()); sidebar.Controls.Add(logout);
        }

        private void GenerateReport()
        {
            try
            {
                using MySqlConnection conn = new DatabaseConnection().GetConnection();
                conn.Open();

                string query = reportType.SelectedIndex switch
                {
                    0 => "SELECT trainer_id, trainer_name, region_name, contact_number, email, status, created_at FROM trainer_transactions ORDER BY trainer_id DESC",
                    1 => "SELECT pokemon_id, pokemon_name, type_name, pokedex_no, description, status, created_at FROM pokemon_transactions ORDER BY pokemon_id DESC",
                    _ => "SELECT assignment_id, trainer_name, pokemon_name, nickname, level, caught_date, status FROM trainer_pokemon_transactions ORDER BY assignment_id DESC"
                };

                using MySqlCommand cmd = new MySqlCommand(query, conn);
                using MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                currentTable = new DataTable();
                adapter.Fill(currentTable);
                grid.DataSource = currentTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not generate report:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
