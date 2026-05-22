using System.Drawing;
using System.Windows.Forms;

namespace FujiPootInformationSystem
{
    internal static class UiFactory
    {
        public static Panel CreateCard(int x, int y, int w, int h)
        {
            return new Panel
            {
                Left = x,
                Top = y,
                Width = w,
                Height = h,
                BackColor = Theme.Surface,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        public static Label CreateLabel(string text, int x, int y, int w, int h, Font font, Color color)
        {
            return new Label
            {
                Text = text,
                Left = x,
                Top = y,
                Width = w,
                Height = h,
                Font = font,
                ForeColor = color,
                BackColor = Color.Transparent,
                AutoSize = false
            };
        }

        public static Label CreateWrappedLabel(string text, int x, int y, int w, Font font, Color color)
        {
            return new Label
            {
                Text = text,
                Left = x,
                Top = y,
                MaximumSize = new Size(w, 0),
                AutoSize = true,
                Font = font,
                ForeColor = color,
                BackColor = Color.Transparent
            };
        }

        public static TextBox CreateTextBox(int x, int y, int w, string placeholder = "")
        {
            var box = new TextBox
            {
                Left = x,
                Top = y,
                Width = w,
                Height = 34,
                Font = Theme.BodyFont(),
                BorderStyle = BorderStyle.FixedSingle
            };

            if (!string.IsNullOrWhiteSpace(placeholder))
            {
                box.Text = placeholder;
                box.ForeColor = Theme.Muted;

                box.GotFocus += (s, e) =>
                {
                    if (box.Text == placeholder)
                    {
                        box.Text = "";
                        box.ForeColor = Theme.Text;
                    }
                };

                box.LostFocus += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(box.Text))
                    {
                        box.Text = placeholder;
                        box.ForeColor = Theme.Muted;
                    }
                };
            }

            return box;
        }

        public static Button CreateButton(string text, int x, int y, int w, int h, Color backColor, Color foreColor)
        {
            var button = new Button
            {
                Text = text,
                Left = x,
                Top = y,
                Width = w,
                Height = h,
                BackColor = backColor,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Font = Theme.ButtonFont()
            };
            button.FlatAppearance.BorderColor = Color.FromArgb(148, 163, 184);
            return button;
        }

        public static Button CreateSidebarButton(string text, int top)
        {
            var button = CreateButton(text, 14, top, 192, 42, Color.FromArgb(30, 41, 59), Color.White);
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        public static Panel CreateStatCard(string title, string value, Color accent, int x, int y)
        {
            var card = CreateCard(x, y, 200, 115);
            card.Controls.Add(new Panel { Left = 0, Top = 0, Width = 200, Height = 6, BackColor = accent });
            card.Controls.Add(CreateLabel(title, 16, 18, 160, 24, Theme.SmallFont(9.5f), Theme.Muted));
            card.Controls.Add(CreateLabel(value, 16, 44, 160, 36, Theme.HeaderFont(18), Theme.Text));
            return card;
        }
    }
}
