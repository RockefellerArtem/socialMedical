using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace socialMedical
{
    public class UcHealthLog : UserControl
    {
        private DataGridView dgvLog;
        private TextBox txtSearch;
        private DataTable dataTable;

        public UcHealthLog()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            Panel panelTop = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Color.WhiteSmoke };
            this.Controls.Add(panelTop);

            Label lblSearch = new Label { Text = "Поиск:", Location = new Point(20, 20), AutoSize = true };
            txtSearch = new TextBox { Location = new Point(80, 18), Width = 300 };
            txtSearch.TextChanged += TxtSearch_TextChanged; 
            panelTop.Controls.Add(lblSearch);
            panelTop.Controls.Add(txtSearch);

            Button btnAdd = CreateFlatButton("Добавить", new Point(400, 15), Color.FromArgb(40, 167, 69));
            Button btnEdit = CreateFlatButton("Редактировать", new Point(510, 15), Color.FromArgb(23, 162, 184));
            Button btnDelete = CreateFlatButton("Удалить", new Point(640, 15), Color.FromArgb(220, 53, 69));

            btnAdd.Click += (s, e) => { if (new FormHealthLogEdit().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            if (AppSession.Role != "Администратор")
            {
                btnDelete.Visible = false;
            }

            panelTop.Controls.Add(btnAdd);
            panelTop.Controls.Add(btnEdit);
            panelTop.Controls.Add(btnDelete);

            dgvLog = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(240, 240, 240) }
            };
            this.Controls.Add(dgvLog);
            dgvLog.BringToFront(); 
        }

        private Button CreateFlatButton(string text, Point location, Color backColor)
        {
            Button btn = new Button { Text = text, Location = location, AutoSize = true, Padding = new Padding(5), BackColor = backColor, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void LoadData()
        {
            dataTable = new DataTable();
            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                string query = @"
                    SELECT 
                        h.ID_Log as 'ID', 
                        h.LogDate as 'Дата и время', 
                        w.FullName as 'Пациент (Воспитанник)', 
                        s.FullName as 'Врач',
                        h.EventType as 'Тип',
                        h.Notes as 'Заключение'
                    FROM HealthLog h
                    LEFT JOIN Wards w ON h.ID_Ward = w.ID_Ward
                    LEFT JOIN Staff s ON h.ID_Staff = s.ID_Staff
                    ORDER BY h.LogDate DESC";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }
            dgvLog.DataSource = null;
            dgvLog.Columns.Clear();
            dgvLog.DataSource = dataTable;
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dataTable == null) return;
            string filter = txtSearch.Text.Replace("'", "''");
            if (string.IsNullOrWhiteSpace(filter)) 
                dataTable.DefaultView.RowFilter = string.Empty;
            else 
                dataTable.DefaultView.RowFilter = $"[Пациент (Воспитанник)] LIKE '%{filter}%' OR Врач LIKE '%{filter}%' OR Тип LIKE '%{filter}%' OR Заключение LIKE '%{filter}%'";
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvLog.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvLog.SelectedRows[0].Cells["ID"].Value);
            if (new FormHealthLogEdit(id).ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvLog.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvLog.SelectedRows[0].Cells["ID"].Value);

            if (MessageBox.Show("Удалить выбранную медицинскую запись?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (var conn = new SqliteConnection(DbHelper.ConnectionString))
                {
                    conn.Open();
                    var cmd = new SqliteCommand("DELETE FROM HealthLog WHERE ID_Log = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                LoadData();
            }
        }
    }
}