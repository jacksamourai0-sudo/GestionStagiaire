using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;

namespace Stagiaire
{
    public partial class Notes : Form
    {
        private readonly SqlConnection cnx = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);

        public Notes()
        {
            InitializeComponent();
            dataGridView1.Columns.Add("notes", "Notes");
            dataGridView1.Columns.Add("matieres", "Matières");
            label6.Text = LesFonctions.IDstagiaire;
            label3.Text = LesFonctions.nom;
            label4.Text = LesFonctions.prenom;

            BuildNotesLayout();
        }

        private void BuildNotesLayout()
        {
            Color navy = UiPalette.Header;
            Color teal = UiPalette.Accent;
            Color surface = UiPalette.Background;
            Text = "Gestion des notes";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(760, 620);
            ClientSize = new Size(900, 680);
            BackColor = surface;
            Font = new Font("Segoe UI", 9.5F);
            Controls.Clear();

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(18),
                ColumnCount = 1,
                RowCount = 4
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 88));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 148));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Panel header = new Panel { Dock = DockStyle.Fill, BackColor = navy, Padding = new Padding(14, 8, 14, 8) };
            label1.Text = "← Retour";
            label1.Dock = DockStyle.Left;
            label1.Width = 110;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Size = new Size(110, 40);
            label1.Padding = Padding.Empty;
            label1.Font = Font;
            label1.FlatStyle = FlatStyle.Standard;
            UiPalette.ApplyButton(label1);
            label2.Text = "Notes du stagiaire";
            label2.Dock = DockStyle.Fill;
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.ForeColor = Color.White;
            label2.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            header.Controls.Add(label2);
            header.Controls.Add(label1);

            TableLayoutPanel studentInfo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                ColumnCount = 6,
                RowCount = 1,
                Padding = new Padding(12, 8, 12, 8)
            };
            studentInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12));
            studentInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22));
            studentInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14));
            studentInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22));
            studentInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12));
            studentInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18));
            studentInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            AddInfoPair(studentInfo, "Nom", label3, 0, 0);
            AddInfoPair(studentInfo, "Prénom", label4, 2, 0);
            AddInfoPair(studentInfo, "Identifiant", label6, 4, 0);

            TableLayoutPanel editor = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                ColumnCount = 4,
                RowCount = 2,
                Padding = new Padding(12, 8, 12, 8)
            };
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            editor.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            editor.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            StyleInputLabel(label7);
            StyleInputLabel(label8);
            StyleEntry(comboBox1);
            StyleEntry(textBox1);
            label9.AutoSize = false;
            label9.Dock = DockStyle.Fill;
            label9.ForeColor = teal;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            editor.Controls.Add(label7, 0, 0);
            editor.Controls.Add(comboBox1, 1, 0);
            editor.Controls.Add(label9, 2, 0);
            editor.SetColumnSpan(label9, 2);
            editor.Controls.Add(label8, 0, 1);
            editor.Controls.Add(textBox1, 1, 1);
            button1.Text = "Ajouter la note";
            StyleNoteButton(button1);
            editor.Controls.Add(button1, 3, 1);

            StyleNotesGrid(dataGridView1);
            TableLayoutPanel gridSection = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = surface
            };
            gridSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            gridSection.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Label gridTitle = new Label
            {
                Text = "Notes enregistrées",
                Dock = DockStyle.Fill,
                ForeColor = UiPalette.Text,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            gridSection.Controls.Add(gridTitle, 0, 0);
            gridSection.Controls.Add(dataGridView1, 0, 1);

            root.Controls.Add(header, 0, 0);
            root.Controls.Add(studentInfo, 0, 1);
            root.Controls.Add(editor, 0, 2);
            root.Controls.Add(gridSection, 0, 3);
            Controls.Add(root);
        }

        private static void AddInfoPair(TableLayoutPanel layout, string caption, Label value, int column, int row)
        {
            Label title = new Label
            {
                Text = caption,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = UiPalette.Text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            value.Dock = DockStyle.Fill;
            value.TextAlign = ContentAlignment.MiddleLeft;
            value.ForeColor = UiPalette.Text;
            value.Font = new Font("Segoe UI", 9.5F);
            layout.Controls.Add(title, column, row);
            layout.Controls.Add(value, column + 1, row);
        }

        private static void StyleInputLabel(Label label)
        {
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.ForeColor = UiPalette.Text;
            label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        }

        private static void StyleEntry(Control control)
        {
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(4, 5, 14, 5);
            control.ForeColor = UiPalette.Text;
            control.BackColor = UiPalette.Surface;
            if (control is TextBox)
            {
                ((TextBox)control).Multiline = false;
                ((TextBox)control).BorderStyle = BorderStyle.FixedSingle;
            }
        }

        private static void StyleNoteButton(Button button)
        {
            button.Dock = DockStyle.Fill;
            button.FlatStyle = FlatStyle.Standard;
            UiPalette.ApplyButton(button, true);
        }

        private static void StyleNotesGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            UiPalette.ApplyGrid(grid);
        }

        private void Notes_Load(object sender, EventArgs e)
        {
            label9.Visible = false;

            cnx.Open();
            InternshipSchema.Ensure(cnx);

            dataGridView1.Rows.Clear();

            using (SqlCommand cmd = new SqlCommand("SELECT idstg,idmat,note FROM dbo.note1 WHERE idstg=@idstg", cnx))
            {
                cmd.Parameters.AddWithValue("@idstg", LesFonctions.IDstagiaire);
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        dataGridView1.Rows.Add(dr[1], dr[2]);
                    }
                }
            }

            DataTable matieres = new DataTable();
            using (SqlCommand cmd = new SqlCommand("SELECT idmat, libelle FROM dbo.matiere1", cnx))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(matieres);
            }

            comboBox1.DataSource = matieres;
            comboBox1.DisplayMember = "libelle";
            comboBox1.ValueMember = "idmat";
            comboBox1.SelectedIndex = -1;

            cnx.Close();

            if (matieres.Rows.Count == 0)
            {
                comboBox1.Enabled = false;
                textBox1.Enabled = false;
                label9.Visible = true;
            }
            else
            {
                comboBox1.Enabled = true;
                textBox1.Enabled = true;
            }
        }

        private void Notes_FormClosing_1(object sender, FormClosingEventArgs e)
        {
            Stagiaire stg = new Stagiaire();
            stg.Show();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Stagiaire stg = new Stagiaire();
            this.Hide();
            stg.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                decimal grade;
                if (comboBox1.SelectedValue != null && decimal.TryParse(textBox1.Text, out grade))
                {
                    int subjectId = (int)comboBox1.SelectedValue;

                    using (SqlCommand cmd = new SqlCommand("INSERT INTO dbo.note1 (idstg,idmat,note) VALUES (@idstg,@idmat,@note)", cnx))
                    {
                        cmd.Parameters.AddWithValue("@idstg", LesFonctions.IDstagiaire);
                        cmd.Parameters.AddWithValue("@idmat", subjectId);
                        cmd.Parameters.AddWithValue("@note", grade);
                        cnx.Open();
                        cmd.ExecuteNonQuery();
                        cnx.Close();
                    }

                    textBox1.Text = null;
                    Notes_Load(sender, e);
                }
                else
                {
                    MessageBox.Show("s'il vous plaît remplir les champs !!", "Ajouter");
                }
            }
            catch (Exception e4)
            {
                MessageBox.Show("" + e4.Message);
            }
            finally
            {
                cnx.Close();
            }
        }
    }
}