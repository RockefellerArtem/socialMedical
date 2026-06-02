using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace socialMedical
{
    public class FormWardHistory : Form
    {
        private int _wardId;
        private DataGridView dgvHistory;

        public FormWardHistory(int wardId, string wardName)
        {
            _wardId = wardId;
            this.Text = $"История процедур и осмотров: {wardName}";
            this.Size = new Size(700, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.BackColor = Color.White;

            dgvHistory = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BackgroundColor = Color.White,
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(240, 240, 240) }
            };
            this.Controls.Add(dgvHistory);

            LoadHistory();
        }

        private void LoadHistory()
        {
            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                string query = @"
                    SELECT 
                        h.LogDate as 'Дата', 
                        h.EventType as 'Мероприятие', 
                        s.FullName as 'Сотрудник', 
                        h.Notes as 'Заключение/Результат'
                    FROM HealthLog h
                    LEFT JOIN Staff s ON h.ID_Staff = s.ID_Staff
                    WHERE h.ID_Ward = @id
                    ORDER BY h.LogDate DESC";
                
                using (var cmd = new SqliteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", _wardId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        dgvHistory.DataSource = dt;
                    }
                }
            }
        }
    }
}