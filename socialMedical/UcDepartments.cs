using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace socialMedical
{
    public class UcDepartments : UserControl
    {
        private DataGridView dgvDepartments;
        private TextBox txtSearch;
        private DataTable dataTable;

        public UcDepartments()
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

            btnAdd.Click += (s, e) => { if (new FormDepartmentEdit().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            panelTop.Controls.Add(btnAdd);
            panelTop.Controls.Add(btnEdit);
            panelTop.Controls.Add(btnDelete);

            dgvDepartments = new DataGridView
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
            this.Controls.Add(dgvDepartments);
            dgvDepartments.BringToFront(); 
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
                d.ID_Department as 'ID', 
                d.Name as 'Название', 
                d.CareSpecifics as 'Специфика ухода', 
                d.Capacity as 'Вместимость',
                CAST(COUNT(w.ID_Ward) AS INTEGER) as 'Занято мест'
            FROM Departments d
            LEFT JOIN Wards w ON d.ID_Department = w.ID_Department
            GROUP BY d.ID_Department";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }
    
            dgvDepartments.DataSource = null;
            dgvDepartments.Columns.Clear(); 
    
            dgvDepartments.DataSource = dataTable;
        }
        
        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (dataTable == null) return;
            string filter = txtSearch.Text.Replace("'", "''");
            if (string.IsNullOrWhiteSpace(filter)) dataTable.DefaultView.RowFilter = string.Empty;
            else dataTable.DefaultView.RowFilter = $"Название LIKE '%{filter}%' OR [Специфика ухода] LIKE '%{filter}%'";
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvDepartments.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvDepartments.SelectedRows[0].Cells["ID"].Value);
            if (new FormDepartmentEdit(id).ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDepartments.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvDepartments.SelectedRows[0].Cells["ID"].Value);
            int occupied = Convert.ToInt32(dgvDepartments.SelectedRows[0].Cells["Занято мест"].Value);

            if (occupied > 0)
            {
                MessageBox.Show("Нельзя удалить отделение, пока в нем числятся воспитанники!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Удалить отделение?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var conn = new SqliteConnection(DbHelper.ConnectionString))
                {
                    conn.Open();
                    var cmd = new SqliteCommand("DELETE FROM Departments WHERE ID_Department = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                
                LoadData();
            }
        }
    }
}