using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace socialMedical
{
    public class UcWards : UserControl
    {
        private DataGridView dgvWards;
        private TextBox txtSearch;
        private CheckBox chkMyDepartment;
        private DataTable dataTable;

        public UcWards()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            Panel panelTop = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.WhiteSmoke };
            this.Controls.Add(panelTop);
            
            Label lblSearch = new Label { Text = "Поиск:", Location = new Point(20, 20), AutoSize = true };
            txtSearch = new TextBox { Location = new Point(80, 18), Width = 300 };
            txtSearch.TextChanged += (s, e) => ApplyFilters();
            panelTop.Controls.Add(lblSearch);
            panelTop.Controls.Add(txtSearch);

            chkMyDepartment = new CheckBox { Text = "Показывать только моё отделение (по профилю)", Location = new Point(80, 48), AutoSize = true, ForeColor = Color.DimGray };
            chkMyDepartment.CheckedChanged += (s, e) => ApplyFilters();
            
            if (AppSession.Role == "Администратор") 
            {
                chkMyDepartment.Visible = false;
            }
            else 
            {
                chkMyDepartment.Checked = true;
            }
            panelTop.Controls.Add(chkMyDepartment);

            Button btnAdd = CreateFlatButton("Добавить", new Point(400, 15), Color.FromArgb(40, 167, 69));
            Button btnEdit = CreateFlatButton("Редактировать", new Point(510, 15), Color.FromArgb(23, 162, 184));
            Button btnDelete = CreateFlatButton("Удалить", new Point(640, 15), Color.FromArgb(220, 53, 69));
            
            Button btnHistory = CreateFlatButton("История процедур", new Point(740, 15), Color.FromArgb(108, 117, 125));
            btnHistory.Click += BtnHistory_Click;
            panelTop.Controls.Add(btnHistory);

            btnAdd.Click += (s, e) => { if (new FormWardEdit().ShowDialog() == DialogResult.OK) LoadData(); };
            
            btnAdd.Click += (s, e) => { if (new FormWardEdit().ShowDialog() == DialogResult.OK) LoadData(); };
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;

            panelTop.Controls.Add(btnAdd);
            panelTop.Controls.Add(btnEdit);
            panelTop.Controls.Add(btnDelete);

            dgvWards = new DataGridView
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
            this.Controls.Add(dgvWards);
            dgvWards.BringToFront(); 
        }
        
        private void BtnHistory_Click(object sender, EventArgs e)
        {
            if (dgvWards.SelectedRows.Count == 0)
            {
                MessageBox.Show("Сначала выберите воспитанника из списка!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
    
            int id = Convert.ToInt32(dgvWards.SelectedRows[0].Cells["ID"].Value);
            string name = dgvWards.SelectedRows[0].Cells["ФИО"].Value.ToString();
    
            new FormWardHistory(id, name).ShowDialog();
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
                        w.ID_Ward as 'ID', 
                        w.FullName as 'ФИО', 
                        w.BirthDate as 'Дата рождения', 
                        w.Gender as 'Пол', 
                        w.AdmissionDate as 'Дата поступления', 
                        w.Diagnosis as 'Диагноз/Статус', 
                        d.Name as 'Отделение',
                        d.CareSpecifics as 'Специфика'
                    FROM Wards w
                    LEFT JOIN Departments d ON w.ID_Department = d.ID_Department";

                using (var cmd = new SqliteCommand(query, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }
            dgvWards.DataSource = null;
            dgvWards.Columns.Clear();
            dgvWards.DataSource = dataTable;
            
            if (dgvWards.Columns.Contains("Специфика"))
                dgvWards.Columns["Специфика"].Visible = false;

            ApplyFilters();
        }

        private string GetSpecForPosition(string position)
        {
            return position switch
            {
                "Психолог" => "Психологическая коррекция",
                "Педагог-дефектолог" => "Дефектологическая программа",
                "Воспитатель" => "Социально-бытовая адаптация",
                "Врач" => "Медицинская реабилитация",
                "Медицинская сестра" => "Медицинская реабилитация",
                _ => ""
            };
        }

        private void ApplyFilters()
        {
            if (dataTable == null) return;

            string finalFilter = "";

            string searchText = txtSearch.Text.Replace("'", "''");
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                finalFilter = $"(ФИО LIKE '%{searchText}%' OR Отделение LIKE '%{searchText}%' OR [Диагноз/Статус] LIKE '%{searchText}%')";
            }

            if (chkMyDepartment.Checked)
            {
                string targetSpec = GetSpecForPosition(AppSession.Position);
                if (!string.IsNullOrEmpty(targetSpec))
                {
                    string specFilter = $"Специфика = '{targetSpec}'";
                    
                    if (string.IsNullOrEmpty(finalFilter))
                        finalFilter = specFilter;
                    else
                        finalFilter += $" AND {specFilter}";
                }
            }

            dataTable.DefaultView.RowFilter = finalFilter;
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvWards.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvWards.SelectedRows[0].Cells["ID"].Value);
            if (new FormWardEdit(id).ShowDialog() == DialogResult.OK) LoadData();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvWards.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvWards.SelectedRows[0].Cells["ID"].Value);

            if (MessageBox.Show("Удалить воспитанника?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var conn = new SqliteConnection(DbHelper.ConnectionString))
                {
                    conn.Open();
                    var cmd = new SqliteCommand("DELETE FROM Wards WHERE ID_Ward = @id", conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                LoadData();
            }
        }
    }
}