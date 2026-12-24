using System;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Stagiaire
{
    class LesFonctions
    {
        public static string IDstagiaire;
        public static string nom;
        public static string prenom;

        public static void vider(Form form)
        {
            ViderControles(form.Controls);
        }

        private static void ViderControles(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is TextBox)
                {
                    control.Text = null;
                }
                else if (control is ComboBox)
                {
                    ((ComboBox)control).SelectedIndex = -1;
                }
                else if (control is DateTimePicker)
                {
                    ((DateTimePicker)control).Value = DateTime.Today;
                }

                if (control.HasChildren)
                {
                    ViderControles(control.Controls);
                }
            }
        }

        public static bool verifiersivide(Form form)
        {
            return ControlesRemplis(form.Controls);
        }

        private static bool ControlesRemplis(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                if (control is TextBox && string.IsNullOrWhiteSpace(control.Text)) return false;
                if (control is ComboBox && string.IsNullOrWhiteSpace(control.Text)) return false;
                if (control is DateTimePicker && string.IsNullOrWhiteSpace(control.Text)) return false;
                if (control.HasChildren && !ControlesRemplis(control.Controls)) return false;
            }

            return true;
        }
    }

    internal static class UiPalette
    {
        public static readonly Color Background = Color.FromArgb(245, 246, 248);
        public static readonly Color Surface = Color.White;
        public static readonly Color Header = Color.FromArgb(47, 63, 76);
        public static readonly Color Text = Color.FromArgb(43, 54, 64);
        public static readonly Color Accent = Color.FromArgb(77, 119, 111);
        public static readonly Color Selection = Color.FromArgb(210, 228, 223);

        public static void ApplyButton(Button button, bool primary = false)
        {
            button.BackColor = primary ? Accent : Surface;
            button.ForeColor = primary ? Color.White : Text;
            button.UseVisualStyleBackColor = false;
        }

        public static void ApplyGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Header;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.SelectionBackColor = Selection;
            grid.DefaultCellStyle.SelectionForeColor = Text;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Background;
        }
    }
}
