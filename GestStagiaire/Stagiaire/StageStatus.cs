using System;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Stagiaire
{
    internal static class InternshipSchema
    {
        public static void Ensure(SqlConnection connection)
        {
            const string schema =
                "IF OBJECT_ID(N'dbo.stagiaire1', N'U') IS NULL " +
                "CREATE TABLE dbo.stagiaire1 (idstg INT IDENTITY(1,1) NOT NULL PRIMARY KEY, nom NVARCHAR(150) NOT NULL, " +
                "prenom NVARCHAR(150) NOT NULL, daten DATE NULL, groupe NVARCHAR(100) NOT NULL, moyenne DECIMAL(6,2) NULL); " +
                "IF OBJECT_ID(N'dbo.matiere1', N'U') IS NULL " +
                "CREATE TABLE dbo.matiere1 (idmat INT IDENTITY(1,1) NOT NULL PRIMARY KEY, libelle NVARCHAR(150) NOT NULL, coeff DECIMAL(6,2) NOT NULL); " +
                "IF OBJECT_ID(N'dbo.note1', N'U') IS NULL " +
                "CREATE TABLE dbo.note1 (idstg INT NOT NULL, idmat INT NOT NULL, note DECIMAL(6,2) NOT NULL, " +
                "CONSTRAINT PK_note1 PRIMARY KEY (idstg,idmat), " +
                "CONSTRAINT FK_note1_stagiaire FOREIGN KEY (idstg) REFERENCES dbo.stagiaire1(idstg) ON DELETE CASCADE, " +
                "CONSTRAINT FK_note1_matiere FOREIGN KEY (idmat) REFERENCES dbo.matiere1(idmat) ON DELETE CASCADE); " +
                "IF OBJECT_ID(N'dbo.stage_status', N'U') IS NULL " +
                "CREATE TABLE dbo.stage_status (idstg INT NOT NULL PRIMARY KEY, statut NVARCHAR(50) NOT NULL DEFAULT N'Recherche de stage', " +
                "date_debut DATE NULL, date_fin DATE NULL, tuteur NVARCHAR(150) NULL, enseignant_encadrant NVARCHAR(150) NULL, " +
                "maitre_stage NVARCHAR(150) NULL, encadrant_entreprise NVARCHAR(150) NULL, maitre_ecole NVARCHAR(150) NULL, " +
                "lieu_stage NVARCHAR(255) NULL, attestation_path NVARCHAR(MAX) NULL, " +
                "CONSTRAINT FK_stage_status_stagiaire FOREIGN KEY (idstg) REFERENCES dbo.stagiaire1(idstg) ON DELETE CASCADE);";
            using (SqlCommand create = new SqlCommand(schema, connection))
            {
                create.ExecuteNonQuery();
            }
        }
    }

    public class StageStatus : Form
    {
        private readonly SqlConnection cnx = new SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString);
        private readonly DataGridView grid = new DataGridView();
        private readonly ComboBox status = new ComboBox();
        private readonly DateTimePicker startDate = new DateTimePicker();
        private readonly DateTimePicker endDate = new DateTimePicker();
        private readonly TextBox schoolMaitre = new TextBox();
        private readonly TextBox companyEncadrant = new TextBox();
        private readonly TextBox internshipLocation = new TextBox();
        private readonly TextBox evidencePath = new TextBox();
        private readonly Button save = new Button();
        private bool loadingGrid;

        public StageStatus()
        {
            Text = "Gestion des stages";
            StartPosition = FormStartPosition.CenterScreen;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.SelectionChanged += grid_SelectionChanged;
            save.Text = "Enregistrer les informations";
            save.Click += save_Click;
            BuildResponsiveLayout();
            Load += StageStatus_Load;
        }

        private void BuildResponsiveLayout()
        {
            Color navy = UiPalette.Header;
            Color surface = UiPalette.Background;
            Controls.Clear();
            ClientSize = new Size(1180, 760);
            MinimumSize = new Size(960, 680);
            BackColor = surface;
            Font = new Font("Segoe UI", 9.5F);

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(18),
                ColumnCount = 1,
                RowCount = 4
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 230));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));

            Panel header = new Panel { Dock = DockStyle.Fill, BackColor = navy, Padding = new Padding(18, 8, 18, 8) };
            header.Controls.Add(new Label
            {
                Text = "Gestion des stages",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18F, FontStyle.Bold)
            });

            grid.Dock = DockStyle.Fill;
            grid.AllowUserToResizeRows = false;
            grid.RowHeadersVisible = false;
            UiPalette.ApplyGrid(grid);

            TableLayoutPanel list = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(0, 12, 0, 8),
                ColumnCount = 1,
                RowCount = 2
            };
            list.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            list.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            list.Controls.Add(new Label
            {
                Text = "Stagiaires et informations de stage",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = UiPalette.Text,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            }, 0, 0);
            list.Controls.Add(grid, 0, 1);

            TableLayoutPanel fields = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(12),
                ColumnCount = 6,
                RowCount = 3
            };
            float[] widths = { 12, 22, 12, 22, 10, 22 };
            foreach (float width in widths) fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
            for (int row = 0; row < 3; row++) fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));

            status.Items.Clear();
            status.Items.AddRange(new object[] { "En stage", "Recherche de stage", "Stage terminé" });
            status.DropDownStyle = ComboBoxStyle.DropDownList;
            AddStageField(fields, "Statut", status, 0, 0);
            AddStageField(fields, "Début", startDate, 2, 0);
            AddStageField(fields, "Fin", endDate, 4, 0);
            AddStageField(fields, "Maître école", schoolMaitre, 0, 1);
            AddStageField(fields, "Encadrant entreprise", companyEncadrant, 2, 1);
            AddStageField(fields, "Lieu de stage", internshipLocation, 0, 2);
            AddStageLabel(fields, "Justificatif", 2, 2);
            startDate.Format = DateTimePickerFormat.Custom;
            startDate.CustomFormat = "yyyy-MM-dd";
            startDate.ShowCheckBox = true;
            endDate.Format = DateTimePickerFormat.Custom;
            endDate.CustomFormat = "yyyy-MM-dd";
            endDate.ShowCheckBox = true;

            evidencePath.ReadOnly = true;
            evidencePath.Width = 280;
            evidencePath.Margin = new Padding(4, 4, 4, 4);
            evidencePath.BackColor = UiPalette.Surface;
            evidencePath.ForeColor = UiPalette.Text;
            evidencePath.BorderStyle = BorderStyle.FixedSingle;
            Button browse = CreateStageButton("Choisir...", 82);
            Button open = CreateStageButton("Ouvrir", 76);
            Button remove = CreateStageButton("Retirer", 76);
            browse.Click += browse_Click;
            open.Click += open_Click;
            remove.Click += delegate { evidencePath.Clear(); };
            FlowLayoutPanel evidence = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = true,
                BackColor = surface,
                Padding = new Padding(0, 4, 0, 0)
            };
            evidence.Controls.Add(evidencePath);
            evidence.Controls.Add(browse);
            evidence.Controls.Add(open);
            evidence.Controls.Add(remove);
            fields.Controls.Add(evidence, 3, 2);
            fields.SetColumnSpan(evidence, 3);

            save.Text = "Enregistrer les informations";
            save.Size = new Size(230, 38);
            StyleStageAction(save, true);
            Button close = CreateStageButton("Retour", 110);
            close.Click += delegate { Close(); };
            FlowLayoutPanel footer = new FlowLayoutPanel
            {
                Size = new Size(360, 48),
                Anchor = AnchorStyles.None,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = surface,
                Padding = new Padding(0, 4, 0, 0)
            };
            footer.Controls.Add(close);
            footer.Controls.Add(save);

            root.Controls.Add(header, 0, 0);
            root.Controls.Add(list, 0, 1);
            root.Controls.Add(fields, 0, 2);
            root.Controls.Add(footer, 0, 3);
            Controls.Add(root);
        }

        private static void AddStageField(TableLayoutPanel layout, string text, Control control, int column, int row)
        {
            AddStageLabel(layout, text, column, row);
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(4, 4, 12, 4);
            control.BackColor = UiPalette.Surface;
            control.ForeColor = UiPalette.Text;
            layout.Controls.Add(control, column + 1, row);
        }

        private static void AddStageLabel(TableLayoutPanel layout, string text, int column, int row)
        {
            layout.Controls.Add(new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = UiPalette.Text,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            }, column, row);
        }

        private static Button CreateStageButton(string text, int width)
        {
            Button button = new Button { Text = text, Size = new Size(width, 34), Margin = new Padding(4) };
            StyleStageAction(button);
            return button;
        }

        private static void StyleStageAction(Button button, bool primary = false)
        {
            button.FlatStyle = FlatStyle.Standard;
            UiPalette.ApplyButton(button, primary);
        }

        private void StageStatus_Load(object sender, EventArgs e)
        {
            try
            {
                cnx.Open();
                InternshipSchema.Ensure(cnx);
                cnx.Close();
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (cnx.State != ConnectionState.Closed) cnx.Close();
            }
        }

        private void LoadStudents()
        {
            loadingGrid = true;
            try
            {
                grid.Rows.Clear();
                grid.Columns.Clear();
                grid.Columns.Add("idstg", "Identifiant");
                grid.Columns.Add("nom", "Nom");
                grid.Columns.Add("prenom", "Prénom");
                grid.Columns.Add("statut", "Statut du stage");
                grid.Columns.Add("date_debut", "Début");
                grid.Columns.Add("date_fin", "Fin");
                grid.Columns.Add("maitre_ecole", "Maître (école)");
                grid.Columns.Add("encadrant_entreprise", "Encadrant (entreprise)");
                grid.Columns.Add("lieu_stage", "Lieu de stage");
                grid.Columns.Add("attestation_path", "Justificatif");

                const string query = "SELECT s.idstg,s.nom,s.prenom,COALESCE(ss.statut,'Recherche de stage')," +
                    "ss.date_debut,ss.date_fin,ss.maitre_ecole,ss.encadrant_entreprise,ss.lieu_stage,ss.attestation_path " +
                    "FROM stagiaire1 s LEFT JOIN stage_status ss ON ss.idstg=s.idstg ORDER BY s.nom,s.prenom";
                cnx.Open();
                using (SqlCommand command = new SqlCommand(query, cnx))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        grid.Rows.Add(reader[0], reader[1], reader[2], reader[3],
                            reader[4] == DBNull.Value ? null : Convert.ToDateTime(reader[4]).ToString("yyyy-MM-dd"),
                            reader[5] == DBNull.Value ? null : Convert.ToDateTime(reader[5]).ToString("yyyy-MM-dd"),
                            reader[6] == DBNull.Value ? null : reader[6],
                            reader[7] == DBNull.Value ? null : reader[7],
                            reader[8] == DBNull.Value ? null : reader[8],
                            reader[9] == DBNull.Value ? null : reader[9]);
                    }
                }
            }
            finally
            {
                if (cnx.State != ConnectionState.Closed) cnx.Close();
                loadingGrid = false;
            }

            if (grid.Rows.Count > 0)
            {
                grid.Rows[0].Selected = true;
                grid.CurrentCell = grid.Rows[0].Cells[0];
                DisplaySelectedStudent();
            }
            else
            {
                save.Enabled = false;
                status.SelectedIndex = 1;
            }
        }

        private void grid_SelectionChanged(object sender, EventArgs e)
        {
            if (!loadingGrid) DisplaySelectedStudent();
        }

        private void DisplaySelectedStudent()
        {
            if (grid.CurrentRow == null || grid.CurrentRow.IsNewRow || grid.Columns.Count < 10) return;

            DataGridViewRow row = grid.CurrentRow;
            string storedStatus = Convert.ToString(row.Cells[3].Value);
            int selectedStatus = status.Items.IndexOf(storedStatus);
            if (selectedStatus < 0 && storedStatus.IndexOf("termin", System.StringComparison.OrdinalIgnoreCase) >= 0)
                selectedStatus = 2;
            status.SelectedIndex = selectedStatus >= 0 ? selectedStatus : 1;
            SetDate(startDate, row.Cells[4].Value);
            SetDate(endDate, row.Cells[5].Value);
            schoolMaitre.Text = Convert.ToString(row.Cells[6].Value);
            companyEncadrant.Text = Convert.ToString(row.Cells[7].Value);
            internshipLocation.Text = Convert.ToString(row.Cells[8].Value);
            evidencePath.Text = Convert.ToString(row.Cells[9].Value);
            save.Enabled = true;
        }

        private void SetDate(DateTimePicker picker, object value)
        {
            if (value == null || value == DBNull.Value || string.IsNullOrWhiteSpace(Convert.ToString(value)))
            {
                picker.Checked = false;
                return;
            }

            DateTime date;
            if (DateTime.TryParse(Convert.ToString(value), out date) && date >= picker.MinDate && date <= picker.MaxDate)
            {
                picker.Value = date;
                picker.Checked = true;
            }
            else
            {
                picker.Checked = false;
            }
        }

        private void browse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Select internship proof document";
                dialog.Filter = "Documents and images|*.pdf;*.jpg;*.jpeg;*.png;*.doc;*.docx|All files|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    evidencePath.Text = dialog.FileName;
                }
            }
        }

        private void open_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(evidencePath.Text) || !File.Exists(evidencePath.Text))
            {
                MessageBox.Show("Choisissez ou enregistrez d'abord un justificatif existant.", "Justificatif");
                return;
            }

            Process.Start(new ProcessStartInfo(evidencePath.Text) { UseShellExecute = true });
        }

        private void save_Click(object sender, EventArgs e)
        {
            if (grid.CurrentRow == null || status.SelectedIndex < 0) return;
            bool searching = status.SelectedIndex == 1;
            bool completed = status.SelectedIndex == 2;
            if (startDate.Checked && endDate.Checked && endDate.Value.Date < startDate.Value.Date)
            {
                MessageBox.Show("La date de fin ne peut pas précéder la date de début.", "Vérifiez les dates");
                return;
            }
            if (!searching && (!startDate.Checked || string.IsNullOrWhiteSpace(companyEncadrant.Text) || string.IsNullOrWhiteSpace(internshipLocation.Text)))
            {
                MessageBox.Show("Pour un stage en cours ou terminé, renseignez la date de début, l'encadrant en entreprise et le lieu.", "Informations requises");
                return;
            }
            if (status.SelectedIndex == 2 && !endDate.Checked)
            {
                MessageBox.Show("Renseignez la date de fin avant de marquer le stage comme terminé.", "Date de fin requise");
                return;
            }

            try
            {
                string storedEvidence = null;
                if (!string.IsNullOrWhiteSpace(evidencePath.Text))
                {
                    if (!File.Exists(evidencePath.Text))
                    {
                        MessageBox.Show("Le justificatif sélectionné est introuvable. Sélectionnez-le à nouveau ou retirez-le.", "Justificatif");
                        return;
                    }
                    storedEvidence = SaveEvidenceFile(evidencePath.Text, Convert.ToString(grid.CurrentRow.Cells[0].Value));
                }

                const string query = "IF EXISTS (SELECT 1 FROM dbo.stage_status WHERE idstg=@id) " +
                    "UPDATE dbo.stage_status SET statut=@status,date_debut=@start,date_fin=@end,maitre_ecole=@teacher," +
                    "encadrant_entreprise=@tutor,lieu_stage=@location,attestation_path=@evidence WHERE idstg=@id; " +
                    "ELSE INSERT INTO dbo.stage_status (idstg,statut,date_debut,date_fin,maitre_ecole,encadrant_entreprise,lieu_stage,attestation_path) " +
                    "VALUES (@id,@status,@start,@end,@teacher,@tutor,@location,@evidence);";
                using (SqlCommand command = new SqlCommand(query, cnx))
                {
                    command.Parameters.AddWithValue("@id", grid.CurrentRow.Cells[0].Value);
                    command.Parameters.AddWithValue("@status", status.Text);
                    command.Parameters.AddWithValue("@start", startDate.Checked ? (object)startDate.Value.Date : DBNull.Value);
                    command.Parameters.AddWithValue("@end", endDate.Checked ? (object)endDate.Value.Date : DBNull.Value);
                    command.Parameters.AddWithValue("@teacher", string.IsNullOrWhiteSpace(schoolMaitre.Text) ? (object)DBNull.Value : schoolMaitre.Text.Trim());
                    command.Parameters.AddWithValue("@tutor", string.IsNullOrWhiteSpace(companyEncadrant.Text) ? (object)DBNull.Value : companyEncadrant.Text.Trim());
                    command.Parameters.AddWithValue("@location", string.IsNullOrWhiteSpace(internshipLocation.Text) ? (object)DBNull.Value : internshipLocation.Text.Trim());
                    command.Parameters.AddWithValue("@evidence", string.IsNullOrWhiteSpace(storedEvidence) ? (object)DBNull.Value : storedEvidence);
                    cnx.Open();
                    command.ExecuteNonQuery();
                }
                if (!completed)
                {
                    using (SqlCommand clearAverage = new SqlCommand("UPDATE dbo.stagiaire1 SET moyenne=NULL WHERE idstg=@id", cnx))
                    {
                        clearAverage.Parameters.AddWithValue("@id", grid.CurrentRow.Cells[0].Value);
                        clearAverage.ExecuteNonQuery();
                    }
                }
                cnx.Close();
                LoadStudents();
                MessageBox.Show("Les informations du stage ont été enregistrées.", "Enregistré");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (cnx.State != ConnectionState.Closed) cnx.Close();
            }
        }

        private string SaveEvidenceFile(string sourcePath, string studentId)
        {
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "GestionStagiaire", "Attestations");
            Directory.CreateDirectory(folder);
            string destination = Path.Combine(folder, studentId + "_" + Path.GetFileName(sourcePath));
            if (!string.Equals(Path.GetFullPath(sourcePath), Path.GetFullPath(destination), StringComparison.OrdinalIgnoreCase))
                File.Copy(sourcePath, destination, true);
            return destination;
        }
    }
}
