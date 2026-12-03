using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace ApexPay
{
    internal static class ApplicationButtonTheme
    {
        private const int WmShowWindow = 0x0018;
        private static readonly Font ButtonFont = new("Segoe UI", 9.5F, FontStyle.Bold);
        private static readonly ConditionalWeakTable<Control, object> HookedControls = new();
        private static readonly IMessageFilter MessageFilter = new ShowWindowMessageFilter();

        public static void Install()
        {
            Application.AddMessageFilter(MessageFilter);
        }

        private static void ApplyControlTree(Control control)
        {
            if (HookedControls.TryGetValue(control, out _))
                return;

            HookedControls.Add(control, new object());
            control.ControlAdded += (_, e) => ApplyControlTree(e.Control);

            if (control is Button button)
                ApplyButtonStyle(button);

            foreach (Control child in control.Controls)
                ApplyControlTree(child);
        }

        private static void ApplyButtonStyle(Button button)
        {
            string text = button.Text.Trim();
            Color background;
            Color foreground;
            Color hover;
            Color pressed;

            if (ContainsAny(text, "delete", "drop", "reject", "void", "time out", "clock out"))
            {
                background = Color.FromArgb(190, 45, 50);
                foreground = Color.White;
                hover = Color.FromArgb(165, 35, 40);
                pressed = Color.FromArgb(140, 28, 33);
            }
            else if (ContainsAny(text, "approve", "save", "submit", "file overtime", "time in", "clock in"))
            {
                background = Color.FromArgb(35, 110, 75);
                foreground = Color.White;
                hover = Color.FromArgb(28, 92, 63);
                pressed = Color.FromArgb(22, 75, 52);
            }
            else if (ContainsAny(text, "cancel", "close", "refresh", "back"))
            {
                background = Color.FromArgb(226, 232, 240);
                foreground = Color.FromArgb(30, 41, 59);
                hover = Color.FromArgb(203, 213, 225);
                pressed = Color.FromArgb(181, 193, 208);
            }
            else
            {
                background = Color.FromArgb(30, 58, 95);
                foreground = Color.White;
                hover = Color.FromArgb(39, 75, 120);
                pressed = Color.FromArgb(23, 45, 73);
            }

            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = hover;
            button.FlatAppearance.MouseDownBackColor = pressed;
            button.UseVisualStyleBackColor = false;
            button.BackColor = background;
            button.ForeColor = foreground;
            button.Font = ButtonFont;
            button.Cursor = Cursors.Hand;
        }

        private static bool ContainsAny(string value, params string[] terms)
        {
            foreach (string term in terms)
            {
                if (value.Contains(term, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        private sealed class ShowWindowMessageFilter : IMessageFilter
        {
            public bool PreFilterMessage(ref Message message)
            {
                if (message.Msg == WmShowWindow && Control.FromHandle(message.HWnd) is Control control)
                    ApplyControlTree(control);

                return false;
            }
        }
    }
}
