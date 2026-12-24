using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Threading;
using System.Globalization;

namespace Stagiaire
{
    public partial class Stagiaire : Form
    {
       

        private readonly SqlConnection cnx = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        int pos = 0;
        private readonly DataGridView matiereGrid = new DataGridView();


        public Stagiaire()
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo("en-US");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("en-US");
            InitializeComponent();

            Color navy = UiPalette.Header;
            Color surface = UiPalette.Background;

            Text = "Gestion des stagiaires";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(760, 520);
            ClientSize = new Size(1100, 720);
            WindowState = FormWindowState.Maximized;
            BackColor = surface;
            Font = new Font("Segoe UI", 9.5F);
            Controls.Clear();

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(16),
                ColumnCount = 1,
                RowCount = 4
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 184));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            Panel header = new Panel { Dock = DockStyle.Fill, BackColor = navy, Padding = new Padding(12, 8, 12, 8) };
            label7.Text = "Gestion des stagiaires";
            label7.Dock = DockStyle.Fill;
            label7.TextAlign = ContentAlignment.MiddleLeft;
            label7.ForeColor = Color.White;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            Button subjectsButton = new Button { Text = "Matières", Size = new Size(126, 40), Margin = new Padding(8, 0, 8, 0) };
            StyleActionButton(subjectsButton);
            subjectsButton.Click += label8_Click;
            Button stageStatusButton = new Button { Text = "Gestion des stages", Size = new Size(174, 40), Margin = new Padding(8, 0, 8, 0) };
            StyleActionButton(stageStatusButton);
            stageStatusButton.Click += stageStatusButton_Click;
            FlowLayoutPanel pageNavigation = new FlowLayoutPanel
            {
                AutoSize = true,
                Anchor = AnchorStyles.None,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = navy,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            pageNavigation.Controls.Add(stageStatusButton);
            pageNavigation.Controls.Add(subjectsButton);
            TableLayoutPanel headerLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = navy,
                ColumnCount = 3,
                RowCount = 1
            };
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
            headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            headerLayout.Controls.Add(label7, 0, 0);
            headerLayout.Controls.Add(pageNavigation, 1, 0);
            header.Controls.Add(headerLayout);

            TableLayoutPanel fields = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(16, 12, 16, 12),
                ColumnCount = 4,
                RowCount = 3
            };
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14));
            fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
            for (int row = 0; row < 3; row++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));

            AddStudentField(fields, label10, identifiant, 0, 0);
            AddStudentField(fields, label4, dateTimePicke1, 2, 0);
            AddStudentField(fields, label2, textBox2, 0, 1);
            AddStudentField(fields, label5, textBox4, 2, 1);
            AddStudentField(fields, label3, textBox3, 0, 2);
            AddStudentField(fields, label6, textBox5, 2, 2);
            textBox5.Enabled = false;

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(4, 8, 4, 4),
                AutoScroll = true
            };
            AddAction(actions, button1, 52);
            AddAction(actions, button2, 48);
            AddAction(actions, button3, 48);
            AddAction(actions, button4, 52);
            AddAction(actions, button5, 100, true);
            AddAction(actions, button6, 100);
            AddAction(actions, button7, 105);
            AddAction(actions, button8, 78);
            AddAction(actions, button9, 86);

            TabControl lists = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(12, 4),
                BackColor = surface
            };
            TabPage studentsPage = new TabPage("Liste des stagiaires") { BackColor = UiPalette.Surface };
            TabPage subjectsPage = new TabPage("Liste des matières") { BackColor = UiPalette.Surface };

            ConfigureStudentGrid(dataGridView1);
            dataGridView1.Columns.Add("identifiant", "Identifiant");
            dataGridView1.Columns.Add("nom", "Nom");
            dataGridView1.Columns.Add("prenom", "Prénom");
            dataGridView1.Columns.Add("date de naissance", "Date de naissance");
            dataGridView1.Columns.Add("groupe", "Groupe");
            dataGridView1.Columns.Add("moyenne", "Moyenne");
            dataGridView1.Columns.Add("statut", "Statut du stage");

            ConfigureStudentGrid(matiereGrid);
            matiereGrid.Columns.Add("idmat", "Identifiant");
            matiereGrid.Columns.Add("libelle", "Matière");
            matiereGrid.Columns.Add("coeff", "Coefficient");

            studentsPage.Controls.Add(dataGridView1);
            subjectsPage.Controls.Add(matiereGrid);
            lists.TabPages.Add(studentsPage);
            lists.TabPages.Add(subjectsPage);

            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(fields, 0, 1);
            layout.Controls.Add(actions, 0, 2);
            layout.Controls.Add(lists, 0, 3);
            Controls.Add(layout);
        }

        private static void AddStudentField(TableLayoutPanel layout, Label label, Control input, int column, int row)
        {
            label.AutoSize = false;
            label.Dock = DockStyle.Fill;
            label.TextAlign = ContentAlignment.MiddleLeft;
            label.ForeColor = UiPalette.Text;
            label.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(4, 6, 14, 6);
            if (input is TextBox)
            {
                TextBox textBox = (TextBox)input;
                textBox.Multiline = false;
                textBox.BackColor = UiPalette.Surface;
                textBox.ForeColor = UiPalette.Text;
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }
            if (input is DateTimePicker) ((DateTimePicker)input).Format = DateTimePickerFormat.Short;
            layout.Controls.Add(label, column, row);
            layout.Controls.Add(input, column + 1, row);
        }

        private static void AddAction(FlowLayoutPanel panel, Button button, int width, bool primary = false)
        {
            button.Size = new Size(width, 36);
            button.Margin = new Padding(4, 0, 4, 0);
            button.FlatStyle = FlatStyle.Standard;
            UiPalette.ApplyButton(button, primary);
            panel.Controls.Add(button);
        }

        private static void StyleActionButton(Button button)
        {
            button.FlatStyle = FlatStyle.Standard;
            UiPalette.ApplyButton(button);
        }

        private static void ConfigureStudentGrid(DataGridView grid)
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

        private void Stagiaire_Load(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            try
            {
                cnx.Open();
                InternshipSchema.Ensure(cnx);
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT s.idstg,s.nom,s.prenom,s.daten,s.groupe,s.moyenne,COALESCE(ss.statut,'Recherche de stage') " +
                    "FROM dbo.stagiaire1 s LEFT JOIN dbo.stage_status ss ON ss.idstg=s.idstg ORDER BY s.idstg", cnx))
                {
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        object birthDate = reader[3];
                        if (birthDate != DBNull.Value && Convert.ToDateTime(birthDate) == DateTime.MinValue)
                        {
                            birthDate = string.Empty;
                        }
                        dataGridView1.Rows.Add(reader[0], reader[1], reader[2], birthDate, reader[4], reader[5], reader[6]);
                    }
                }
                }

                matiereGrid.Rows.Clear();
                using (SqlCommand matiereCommand = new SqlCommand("SELECT idmat,libelle,coeff FROM dbo.matiere1 ORDER BY idmat", cnx))
                using (SqlDataReader matiereReader = matiereCommand.ExecuteReader())
                {
                    while (matiereReader.Read())
                    {
                        matiereGrid.Rows.Add(matiereReader[0], matiereReader[1], matiereReader[2]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (cnx.State != ConnectionState.Closed) cnx.Close();
            }

            if (dataGridView1.Rows.Count > 0)
            {
                pos = 0;
                remplirchamp(pos);
            }
            else
            {
                LesFonctions.vider(this);
                identifiant.Text = "Auto";
                textBox5.Enabled = false;
            }
        }

        public void remplirchamp(int x) {

            if (x < 0 || x >= dataGridView1.Rows.Count)
            {
                return;
            }

            try
            {
                identifiant.Text = dataGridView1.Rows[x].Cells[0].Value.ToString();
                textBox2.Text = dataGridView1.Rows[x].Cells[1].Value.ToString();
                textBox3.Text = dataGridView1.Rows[x].Cells[2].Value.ToString();
                textBox4.Text = dataGridView1.Rows[x].Cells[4].Value.ToString();
                textBox5.Text = dataGridView1.Rows[x].Cells[5].Value == DBNull.Value
                    ? string.Empty
                    : dataGridView1.Rows[x].Cells[5].Value.ToString();
                textBox5.Enabled = IsInternshipCompleted(Convert.ToString(dataGridView1.Rows[x].Cells[6].Value));
                DateTime dateNaissance = Convert.ToDateTime(dataGridView1.Rows[x].Cells[3].Value);
                if (dateNaissance < dateTimePicke1.MinDate || dateNaissance > dateTimePicke1.MaxDate)
                {
                    dateNaissance = DateTime.Today;
                }
                dateTimePicke1.Value = dateNaissance;
            }
            catch (Exception e1) {
                MessageBox.Show(" "+e1.Message);
            
            
            }
        }

        public void bouge(int i) {
            if (i < 0) { pos = 0; bouge(pos); }
            else if (i > (dataGridView1.Rows.Count - 1)) { pos = dataGridView1.Rows.Count - 1; bouge(pos); }
            else { remplirchamp(i); if (i == 0)MessageBox.Show("Debut De liste", "Debut"); else if (i == dataGridView1.Rows.Count - 1)MessageBox.Show("Fin De liste", "Fin"); }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            pos = 0;
            bouge(pos);
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            pos=dataGridView1.Rows.Count-1;
            bouge(pos);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pos = pos - 1;
            bouge(pos);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pos = pos + 1;
            bouge(pos);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            pos = 0;
            LesFonctions.vider(this);
        }
        private void button9_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(identifiant.Text) && identifiant.Text != "Auto" &&
                !string.IsNullOrWhiteSpace(textBox2.Text) &&
                !string.IsNullOrWhiteSpace(textBox3.Text) &&
                !string.IsNullOrWhiteSpace(textBox4.Text))
            {
                LesFonctions.IDstagiaire = identifiant.Text;
                LesFonctions.nom = textBox2.Text;
                LesFonctions.prenom = textBox3.Text;

                Notes notes = new Notes();
                notes.Show();
            

                this.Hide();
            }
            else MessageBox.Show("s'il vous plaît remplir les champs ,est ressayer","Notes",MessageBoxButtons.OK,MessageBoxIcon.Error);
        }

        private void label8_Click(object sender, EventArgs e)
        {  
            Matiere matiere = new Matiere();
            matiere.Show();
            this.Hide();
        }


        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                identifiant.Text = "Auto";
                object average;
                if (ValidateStudentInput(true, out average))
                {
                    int x;
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO dbo.stagiaire1 (nom,prenom,daten,groupe,moyenne) VALUES (@nom,@prenom,@daten,@groupe,@moyenne)", cnx))
                    {
                        cmd.Parameters.AddWithValue("@nom", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@prenom", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@daten", dateTimePicke1.Value.Date);
                        cmd.Parameters.AddWithValue("@groupe", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@moyenne", average);
                        cnx.Open();
                        x = cmd.ExecuteNonQuery();
                    }
                    cnx.Close();
                    Stagiaire_Load(sender, e);

                    pos = dataGridView1.Rows.Count - 1;
                    remplirchamp(pos);
                    MessageBox.Show("" + x + "Ligne affectée ,  la mise à jour a été faite", "Ajouter");
                }
            }
            catch (Exception e2)
            {

                MessageBox.Show(""+ e2.Message);
                remplirchamp(pos);
            }
            finally {

                cnx.Close();
                
               
            
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try{
                object average;
                if (ValidateStudentInput(false, out average) && !string.IsNullOrWhiteSpace(identifiant.Text) && identifiant.Text != "Auto")
                {
                    int x;
                    using (SqlCommand cmd = new SqlCommand(
                        "UPDATE dbo.stagiaire1 SET nom=@nom,daten=@daten,prenom=@prenom,groupe=@groupe,moyenne=@moyenne WHERE idstg=@idstg", cnx))
                    {
                        cmd.Parameters.AddWithValue("@nom", textBox2.Text.Trim());
                        cmd.Parameters.AddWithValue("@daten", dateTimePicke1.Value.Date);
                        cmd.Parameters.AddWithValue("@prenom", textBox3.Text.Trim());
                        cmd.Parameters.AddWithValue("@groupe", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@moyenne", average);
                        cmd.Parameters.AddWithValue("@idstg", identifiant.Text);
                        cnx.Open();
                        x = cmd.ExecuteNonQuery();
                    }
                    cnx.Close();
                    Stagiaire_Load(sender, e);
                    remplirchamp(pos);
                    MessageBox.Show("" + x + " affectée ,  la mise à jour a été faite ", "Update");
                }

            }
            catch(Exception e3){


            MessageBox.Show(""+e3,"Error");
            
            }
            finally{

                cnx.Close();
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(identifiant.Text) && identifiant.Text != "Auto")
                {
                    int x;
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.stagiaire1 WHERE idstg=@id", cnx))
                    {
                        cmd.Parameters.AddWithValue("@id", identifiant.Text);
                        cnx.Open();
                        x = cmd.ExecuteNonQuery();
                    }
                    cnx.Close();
                    Stagiaire_Load(sender, e);
                    pos = Math.Max(0, Math.Min(pos - 1, dataGridView1.Rows.Count - 1));
                    remplirchamp(pos);

                    MessageBox.Show("" + x + " student record(s) deleted.", "Delete");
                }
                else MessageBox.Show("Select a student to delete.", "Delete");

            }
            catch (Exception e3)
            {


                MessageBox.Show("" + e3, "Error");

            }
            finally
            {

                cnx.Close();

          


            }
        
        
        
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dataGridView1.Rows.Count)
            {
                return;
            }

            pos = e.RowIndex;
            remplirchamp(e.RowIndex);
            dataGridView1.ClearSelection();
        }

        private void stageStatusButton_Click(object sender, EventArgs e)
        {
            StageStatus page = new StageStatus();
            page.FormClosed += delegate
            {
                Show();
                Stagiaire_Load(this, EventArgs.Empty);
            };
            Hide();
            page.Show();
        }

        private bool ValidateStudentInput(bool isNewStudent, out object average)
        {
            average = DBNull.Value;
            if (string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Enter the student's name, first name, and group.", "Student information");
                return false;
            }

            bool internshipCompleted = !isNewStudent && pos >= 0 && pos < dataGridView1.Rows.Count &&
                IsInternshipCompleted(Convert.ToString(dataGridView1.Rows[pos].Cells[6].Value));
            if (!internshipCompleted)
            {
                textBox5.Clear();
                return true;
            }

            decimal parsedAverage;
            if (!decimal.TryParse(textBox5.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out parsedAverage))
            {
                MessageBox.Show("Enter the student's average after the internship is completed.", "Average required");
                return false;
            }

            average = parsedAverage;
            return true;
        }

        private bool IsInternshipCompleted(string status)
        {
            return string.Equals(status, "Stage termine", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(status, "Stage terminé", StringComparison.OrdinalIgnoreCase);
        }
    }
}
