using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;

namespace Stagiaire
{
    public partial class Matiere : Form
    {
        private readonly SqlConnection cnx = new SqlConnection(ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        int pos = 0;

        public Matiere()
        {
            InitializeComponent();
            Color navy = UiPalette.Header;
            Color surface = UiPalette.Background;
            Text = "Gestion des matières";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 600);
            ClientSize = new Size(1120, 700);
            BackColor = surface;
            Font = new Font("Segoe UI", 9.5F);
            Controls.Clear();

            textBox1.Enabled = false;
            dataGridView1.Columns.Add("identifiant", "Identifiant");
            dataGridView1.Columns.Add("libelle", "Libelle");
            dataGridView1.Columns.Add("coefficient", "Coefficient");

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(18),
                ColumnCount = 1,
                RowCount = 2
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Panel header = new Panel { Dock = DockStyle.Fill, BackColor = navy, Padding = new Padding(14, 8, 14, 8) };
            label1.Text = "← Retour";
            label1.Dock = DockStyle.Left;
            label1.Width = 110;
            label1.Height = 40;
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Padding = Padding.Empty;
            label1.Font = Font;
            label1.FlatStyle = FlatStyle.Standard;
            UiPalette.ApplyButton(label1);
            label5.Text = "Gestion des matières";
            label5.Dock = DockStyle.Fill;
            label5.TextAlign = ContentAlignment.MiddleCenter;
            label5.ForeColor = Color.White;
            label5.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            header.Controls.Add(label5);
            header.Controls.Add(label1);

            TableLayoutPanel content = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 14, 0, 0)
            };
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
            content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));

            TableLayoutPanel editor = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(14),
                ColumnCount = 2,
                RowCount = 5
            };
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
            editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            StyleEditorField(label2, textBox1, editor, 0);
            StyleEditorField(label3, textBox2, editor, 1);
            StyleEditorField(label4, textBox3, editor, 2);
            Label editorTitle = new Label
            {
                Text = "Informations de la matière",
                Dock = DockStyle.Fill,
                ForeColor = UiPalette.Text,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            editor.Controls.Add(editorTitle, 0, 0);
            editor.SetColumnSpan(editorTitle, 2);

            FlowLayoutPanel navigation = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = surface
            };
            AddStyledButton(navigation, button1, 52);
            AddStyledButton(navigation, button2, 52);
            AddStyledButton(navigation, button3, 52);
            AddStyledButton(navigation, button4, 52);
            editor.Controls.Add(navigation, 0, 4);
            editor.SetColumnSpan(navigation, 2);

            FlowLayoutPanel commands = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Padding = new Padding(10),
                BackColor = surface
            };
            AddStyledButton(commands, button5, 100, true);
            AddStyledButton(commands, button6, 100);
            AddStyledButton(commands, button7, 110);
            AddStyledButton(commands, button8, 85);
            editor.Controls.Add(commands, 0, 5);
            editor.SetColumnSpan(commands, 2);
            editor.RowCount = 6;
            editor.RowStyles.Add(new RowStyle(SizeType.Absolute, 74));

            ConfigureGrid(dataGridView1);
            TableLayoutPanel gridSection = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(12)
            };
            gridSection.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            gridSection.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            Label gridTitle = new Label
            {
                Text = "Matières enregistrées",
                Dock = DockStyle.Fill,
                ForeColor = UiPalette.Text,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };
            gridSection.Controls.Add(gridTitle, 0, 0);
            gridSection.Controls.Add(dataGridView1, 0, 1);

            content.Controls.Add(editor, 0, 0);
            content.Controls.Add(gridSection, 1, 0);
            root.Controls.Add(header, 0, 0);
            root.Controls.Add(content, 0, 1);
            Controls.Add(root);
        }

        private static void StyleEditorField(Label label, TextBox input, TableLayoutPanel layout, int row)
        {
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.ForeColor = UiPalette.Text;
            label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(4, 8, 8, 8);
            input.Multiline = false;
            input.BackColor = UiPalette.Surface;
            input.ForeColor = UiPalette.Text;
            input.BorderStyle = BorderStyle.FixedSingle;
            layout.Controls.Add(label, 0, row + 1);
            layout.Controls.Add(input, 1, row + 1);
        }

        private static void AddStyledButton(FlowLayoutPanel panel, Button button, int width, bool primary = false)
        {
            button.Size = new Size(width, 36);
            button.Margin = new Padding(4);
            button.FlatStyle = FlatStyle.Standard;
            UiPalette.ApplyButton(button, primary);
            panel.Controls.Add(button);
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.Dock = DockStyle.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            UiPalette.ApplyGrid(grid);
        }

        private void Matiere_Load(object sender, EventArgs e)
        {
            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button6.Enabled = false;
            button7.Enabled = false;

            try
            {
                cnx.Open();
                InternshipSchema.Ensure(cnx);
                using (SqlCommand cmd = new SqlCommand("SELECT idmat,libelle,coeff FROM dbo.matiere1 ORDER BY idmat", cnx))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dataGridView1.Rows.Add(reader[0], reader[1], reader[2]);
                    }
                }
                if (dataGridView1.Rows.Count >= 1)
                {
                    remplire(0);
                    if (dataGridView1.Rows.Count > 0) {
                        button1.Enabled = true;
                        button2.Enabled = true;
                        button3.Enabled = true;
                        button4.Enabled = true;
                        button6.Enabled = true;
                        button7.Enabled = true;
                    }

                }
                cnx.Close();
            }
            catch (Exception e5)
            {
                MessageBox.Show("" + e5.Message);
            }
            finally
            {
                cnx.Close();
            }

        }

        public void remplire(int x)
        {

            try
            {
                textBox1.Text = dataGridView1.Rows[x].Cells[0].Value.ToString();
                textBox2.Text = dataGridView1.Rows[x].Cells[1].Value.ToString();
                textBox3.Text = dataGridView1.Rows[x].Cells[2].Value.ToString();
            }
            catch (Exception e6)
            {
                MessageBox.Show("" + e6.Message);
            }

        }

        private void button8_Click(object sender, EventArgs e)
        {
            LesFonctions.vider(this);
        }

        private void Matiere_FormClosing(object sender, FormClosingEventArgs e)
        {
            Stagiaire stg = new Stagiaire();
            stg.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Stagiaire stg = new Stagiaire();
            this.Hide();
            stg.Show();


        }

    

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            remplire(e.RowIndex);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pos = 0;
            remplire(pos);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pos = dataGridView1.Rows.Count - 1;
            remplire(pos);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (pos == 0) MessageBox.Show("Debut De Liste", "Impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else { pos = pos - 1;
            remplire(pos);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (pos == dataGridView1.Rows.Count-1) MessageBox.Show("Fin De Liste", "Impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else { pos = pos + 1;
            remplire(pos);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
          
            try{
                decimal coefficient;
                if (string.IsNullOrWhiteSpace(textBox2.Text) || !decimal.TryParse(textBox3.Text, out coefficient) || coefficient < 0)
                {
                    MessageBox.Show("Enter a subject name and a valid non-negative coefficient.", "Add subject");
                    return;
                }
                int x;
                using (SqlCommand cmd = new SqlCommand("INSERT INTO dbo.matiere1 (libelle,coeff) VALUES (@libelle,@coeff)", cnx))
                {
                    cmd.Parameters.AddWithValue("@libelle", textBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@coeff", coefficient);
                    cnx.Open();
                    x = cmd.ExecuteNonQuery();
                }

        cnx.Close();
        
    MessageBox.Show(""+x+" Ligne(s) affectée(s)","Ajouter");
                    dataGridView1.Rows.Clear();
                    Matiere_Load(sender,e);

            }
            catch(Exception e7){
            
           MessageBox.Show(""+e7.Message); 
            
            }
           finally{
            
            cnx.Close();
            
            }

        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(textBox1.Text))
                {
                int x;
                using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.matiere1 WHERE idmat=@id", cnx))
                {
                    cmd.Parameters.AddWithValue("@id", textBox1.Text);
                    cnx.Open();
                    x = cmd.ExecuteNonQuery();
                }

                cnx.Close();

                MessageBox.Show("" + x + " Ligne(s) Affectée(s)", "Supprimer");
                dataGridView1.Rows.Clear();
                Matiere_Load(sender, e);
                } else MessageBox.Show("s'il vous plaît remplir les champs necessaires ,est ressayer", "Supprimer", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            }
            catch(Exception e8) {
                MessageBox.Show(""+e8.Message);
            }
            finally{

                cnx.Close();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                if(LesFonctions.verifiersivide(this)){
                
                 decimal coefficient;
                 if (!decimal.TryParse(textBox3.Text, out coefficient) || coefficient < 0)
                 {
                     MessageBox.Show("Enter a valid non-negative coefficient.", "Update subject");
                     return;
                 }
                int x;
                 using (SqlCommand cmd = new SqlCommand("UPDATE dbo.matiere1 SET libelle=@libelle, coeff=@coeff WHERE idmat=@idmat", cnx))
                 {
                     cmd.Parameters.AddWithValue("@libelle", textBox2.Text.Trim());
                     cmd.Parameters.AddWithValue("@coeff", coefficient);
                     cmd.Parameters.AddWithValue("@idmat", textBox1.Text);
                     cnx.Open();
                     x = cmd.ExecuteNonQuery();
                 }

                cnx.Close();



                MessageBox.Show("" + x + " Ligne(s) affectée(s)", "Modifier");
                }
                else MessageBox.Show("s'il vous plaît remplir les champs necessaires ,est ressayer", "Modifier", MessageBoxButtons.OK, MessageBoxIcon.Error);
            
            
            }
            catch(Exception e9)
            {
                MessageBox.Show("" + e9.Message);
            }
            finally 
            {
                cnx.Close();
            }

        
        
        }


    }
}
