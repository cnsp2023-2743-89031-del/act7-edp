using System.Windows.Forms;

namespace FujiPootInformationSystem
{
    internal static class Navigation
    {
        public static void Open(Form current, Form next)
        {
            next.StartPosition = FormStartPosition.CenterScreen;
            next.FormClosed += (s, e) =>
            {
                if (!current.IsDisposed) current.Show();
            };
            current.Hide();
            next.Show();
        }
    }
}
