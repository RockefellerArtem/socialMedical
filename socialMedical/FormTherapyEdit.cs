using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace socialMedical
{
    public class FormTherapyEdit : Form
    {
        private int _sessionId = 0;
        
        private TextBox txtName;
        private ComboBox cmbDepartment;
        private ComboBox cmbStaff;
        private DateTimePicker dtpDate;
        private TextBox txtNotes;
        
        private Button btnSave;
        private Button btnCancel;

        public FormTherapyEdit(int sessionId = 0)
        {
            _sessionId = sessionId;
            InitializeUI();
            LoadDepartmentsAndStaff();
            
            if (_sessionId > 0)
            {
                this.Text = "Редактирование занятия";
                LoadData();
            }
            else
            {
                this.Text = "Новое коррекционное занятие";
            }
        }

        private void InitializeUI()
        {
            this.Size = new Size(420, 520);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            int yPos = 20;
            int margin = 30;

            this.Controls.Add(new Label { Text = "Название занятия (например, Арт-терапия):", Location = new Point(margin, yPos), AutoSize = true });
            txtName = new TextBox { Location = new Point(margin, yPos + 25), Width = 340 };
            this.Controls.Add(txtName);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Для какого отделения проводится:", Location = new Point(margin, yPos), AutoSize = true });
            cmbDepartment = new ComboBox { Location = new Point(margin, yPos + 25), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cmbDepartment);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Сотрудник (кто проводит):", Location = new Point(margin, yPos), AutoSize = true });
            cmbStaff = new ComboBox { Location = new Point(margin, yPos + 25), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cmbStaff);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Дата и время:", Location = new Point(margin, yPos), AutoSize = true });
            dtpDate = new DateTimePicker { Location = new Point(margin, yPos + 25), Width = 340, Format = DateTimePickerFormat.Custom, CustomFormat = "dd.MM.yyyy HH:mm" };
            this.Controls.Add(dtpDate);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Отметка о результатах / Поведение детей:", Location = new Point(margin, yPos), AutoSize = true });
            txtNotes = new TextBox { Location = new Point(margin, yPos + 25), Width = 340, Multiline = true, Height = 70, ScrollBars = ScrollBars.Vertical };
            this.Controls.Add(txtNotes);
            yPos += 110;

            btnSave = new Button { Text = "Сохранить", Location = new Point(margin, yPos), Width = 160, Height = 40, BackColor = Color.FromArgb(0, 150, 136), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button { Text = "Отмена", Location = new Point(210, yPos), Width = 160, Height = 40, BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);
        }

        private void LoadDepartmentsAndStaff()
        {
            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                
                var cmdDept = new SqliteCommand("SELECT ID_Department, Name FROM Departments", conn);
                using (var reader = cmdDept.ExecuteReader())
                {
                    while (reader.Read())
                        cmbDepartment.Items.Add(new ComboBoxItem(reader["Name"].ToString(), Convert.ToInt32(reader["ID_Department"])));
                }

                var cmdStaff = new SqliteCommand("SELECT ID_Staff, FullName, Position FROM Staff WHERE Position IN ('Психолог', 'Педагог-дефектолог', 'Воспитатель')", conn);
                using (var reader = cmdStaff.ExecuteReader())
                {
                    while (reader.Read())
                        cmbStaff.Items.Add(new ComboBoxItem($"{reader["FullName"]} ({reader["Position"]})", Convert.ToInt32(reader["ID_Staff"])));
                }
            }

            if (cmbDepartment.Items.Count > 0) cmbDepartment.SelectedIndex = 0;
            if (cmbStaff.Items.Count > 0) cmbStaff.SelectedIndex = 0;
        }

        private void LoadData()
        {
            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT * FROM TherapySessions WHERE ID_Session = @id", conn);
                cmd.Parameters.AddWithValue("@id", _sessionId);
                
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtName.Text = reader["Name"].ToString();
                        dtpDate.Value = Convert.ToDateTime(reader["SessionDate"]);
                        txtNotes.Text = reader["ResultNotes"].ToString();

                        int depId = Convert.ToInt32(reader["ID_Department"]);
                        foreach (ComboBoxItem item in cmbDepartment.Items)
                            if (item.Value == depId) { cmbDepartment.SelectedItem = item; break; }

                        int staffId = Convert.ToInt32(reader["ID_Staff"]);
                        foreach (ComboBoxItem item in cmbStaff.Items)
                            if (item.Value == staffId) { cmbStaff.SelectedItem = item; break; }
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbDepartment.SelectedItem == null || cmbStaff.SelectedItem == null)
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();

                if (_sessionId == 0)
                {
                    cmd.CommandText = "INSERT INTO TherapySessions (Name, ID_Department, ID_Staff, SessionDate, ResultNotes) VALUES (@name, @dept, @staff, @date, @notes)";
                }
                else
                {
                    cmd.CommandText = "UPDATE TherapySessions SET Name=@name, ID_Department=@dept, ID_Staff=@staff, SessionDate=@date, ResultNotes=@notes WHERE ID_Session=@id";
                    cmd.Parameters.AddWithValue("@id", _sessionId);
                }

                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@dept", ((ComboBoxItem)cmbDepartment.SelectedItem).Value);
                cmd.Parameters.AddWithValue("@staff", ((ComboBoxItem)cmbStaff.SelectedItem).Value);
                cmd.Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd HH:mm"));
                cmd.Parameters.AddWithValue("@notes", txtNotes.Text);

                cmd.ExecuteNonQuery();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}