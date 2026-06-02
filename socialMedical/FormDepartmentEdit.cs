using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace socialMedical
{
    public class FormDepartmentEdit : Form
    {
        private int _deptId = 0;
        
        private TextBox txtName;
        private ComboBox cmbCareSpecifics;
        private NumericUpDown numCapacity;
        private ListBox lstParticipants; 
        private Button btnSave;
        private Button btnCancel;

        public FormDepartmentEdit(int deptId = 0)
        {
            _deptId = deptId;
            InitializeUI();
            LoadRehabPrograms();
            
            if (_deptId > 0)
            {
                this.Text = "Редактирование отделения";
                LoadData();
                LoadParticipants(); 
            }
            else
            {
                this.Text = "Добавление отделения";
            }
        }

        private void InitializeUI()
        {
            this.Size = new Size(400, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            int yPos = 20;
            int margin = 30;

            this.Controls.Add(new Label { Text = "Название отделения:", Location = new Point(margin, yPos), AutoSize = true });
            txtName = new TextBox { Location = new Point(margin, yPos + 25), Width = 320 };
            this.Controls.Add(txtName);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Специфика ухода (Программа ИПР):", Location = new Point(margin, yPos), AutoSize = true });
            cmbCareSpecifics = new ComboBox { Location = new Point(margin, yPos + 25), Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cmbCareSpecifics);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Вместимость (чел.):", Location = new Point(margin, yPos), AutoSize = true });
            numCapacity = new NumericUpDown { Location = new Point(margin, yPos + 25), Width = 320, Minimum = 1, Maximum = 200, Value = 15 };
            this.Controls.Add(numCapacity);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Текущие воспитанники:", Location = new Point(margin, yPos), AutoSize = true });
            lstParticipants = new ListBox { Location = new Point(margin, yPos + 25), Width = 320, Height = 100, BackColor = Color.WhiteSmoke };
            this.Controls.Add(lstParticipants);
            yPos += 140;

            btnSave = new Button { Text = "Сохранить", Location = new Point(margin, yPos), Width = 150, Height = 40, BackColor = Color.FromArgb(0, 150, 136), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button { Text = "Отмена", Location = new Point(190, yPos), Width = 150, Height = 40, BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);
        }

        private void LoadRehabPrograms()
        {
            cmbCareSpecifics.Items.Clear();
            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT Name FROM RehabPrograms", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbCareSpecifics.Items.Add(reader["Name"].ToString());
                    }
                }
            }
            if (cmbCareSpecifics.Items.Count > 0) 
                cmbCareSpecifics.SelectedIndex = 0;
            else
                cmbCareSpecifics.Items.Add("Сначала создайте программы ИПР");
        }

        private void LoadData()
        {
            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT * FROM Departments WHERE ID_Department = @id", conn);
                cmd.Parameters.AddWithValue("@id", _deptId);
                
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtName.Text = reader["Name"].ToString();
                        
                        string care = reader["CareSpecifics"].ToString();
                        if (cmbCareSpecifics.Items.Contains(care))
                            cmbCareSpecifics.SelectedItem = care;
                            
                        numCapacity.Value = Convert.ToDecimal(reader["Capacity"]);
                    }
                }
            }
        }

        private void LoadParticipants()
        {
            lstParticipants.Items.Clear();
            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT FullName FROM Wards WHERE ID_Department = @deptId", conn);
                cmd.Parameters.AddWithValue("@deptId", _deptId);
                
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lstParticipants.Items.Add(reader["FullName"].ToString());
                    }
                }
            }
            if (lstParticipants.Items.Count == 0) lstParticipants.Items.Add("Нет прикрепленных воспитанников");
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbCareSpecifics.SelectedItem == null || cmbCareSpecifics.SelectedItem.ToString() == "Сначала создайте программы ИПР")
            {
                MessageBox.Show("Сначала необходимо создать хотя бы одну программу ИПР в соответствующем разделе!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();

                if (_deptId == 0)
                {
                    cmd.CommandText = "INSERT INTO Departments (Name, CareSpecifics, Capacity) VALUES (@name, @care, @cap)";
                }
                else
                {
                    cmd.CommandText = "UPDATE Departments SET Name=@name, CareSpecifics=@care, Capacity=@cap WHERE ID_Department=@id";
                    cmd.Parameters.AddWithValue("@id", _deptId);
                }

                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@care", cmbCareSpecifics.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@cap", numCapacity.Value);

                cmd.ExecuteNonQuery();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}