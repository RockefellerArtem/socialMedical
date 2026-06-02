using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace socialMedical
{
    public class FormWardEdit : Form
    {
        private int _wardId = 0; 
        
        private TextBox txtFullName;
        private DateTimePicker dtpBirthDate;
        private ComboBox cmbGender;
        private DateTimePicker dtpAdmissionDate;
        private TextBox txtDiagnosis;
        private ComboBox cmbDepartment;
        
        private Button btnSave;
        private Button btnCancel;

        public FormWardEdit(int wardId = 0)
        {
            _wardId = wardId;
            InitializeUI();
            LoadDepartments();
            
            if (_wardId > 0)
            {
                this.Text = "Редактирование воспитанника";
                LoadData();
            }
            else
            {
                this.Text = "Добавление воспитанника";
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

            this.Controls.Add(new Label { Text = "ФИО:", Location = new Point(margin, yPos), AutoSize = true });
            txtFullName = new TextBox { Location = new Point(margin, yPos + 25), Width = 320 };
            this.Controls.Add(txtFullName);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Дата рождения:", Location = new Point(margin, yPos), AutoSize = true });
            dtpBirthDate = new DateTimePicker { Location = new Point(margin, yPos + 25), Width = 320, Format = DateTimePickerFormat.Short };
            this.Controls.Add(dtpBirthDate);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Пол:", Location = new Point(margin, yPos), AutoSize = true });
            cmbGender = new ComboBox { Location = new Point(margin, yPos + 25), Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbGender.Items.AddRange(new string[] { "Мужской", "Женский" });
            cmbGender.SelectedIndex = 0;
            this.Controls.Add(cmbGender);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Дата поступления:", Location = new Point(margin, yPos), AutoSize = true });
            dtpAdmissionDate = new DateTimePicker { Location = new Point(margin, yPos + 25), Width = 320, Format = DateTimePickerFormat.Short };
            this.Controls.Add(dtpAdmissionDate);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Основной диагноз / статус:", Location = new Point(margin, yPos), AutoSize = true });
            txtDiagnosis = new TextBox { Location = new Point(margin, yPos + 25), Width = 320 };
            this.Controls.Add(txtDiagnosis);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Отделение:", Location = new Point(margin, yPos), AutoSize = true });
            cmbDepartment = new ComboBox { Location = new Point(margin, yPos + 25), Width = 320, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cmbDepartment);
            yPos += 70;

            btnSave = new Button { Text = "Сохранить", Location = new Point(margin, yPos), Width = 150, Height = 40, BackColor = Color.FromArgb(0, 150, 136), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button { Text = "Отмена", Location = new Point(190, yPos), Width = 150, Height = 40, BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);
        }

        private void LoadDepartments()
        {
            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT ID_Department, Name FROM Departments", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        cmbDepartment.Items.Add(new ComboBoxItem(reader["Name"].ToString(), Convert.ToInt32(reader["ID_Department"])));
                    }
                }
            }
            if (cmbDepartment.Items.Count > 0) cmbDepartment.SelectedIndex = 0;
        }

        private void LoadData()
        {
            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT * FROM Wards WHERE ID_Ward = @id", conn);
                cmd.Parameters.AddWithValue("@id", _wardId);
                
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtFullName.Text = reader["FullName"].ToString();
                        dtpBirthDate.Value = Convert.ToDateTime(reader["BirthDate"]);
                        cmbGender.SelectedItem = reader["Gender"].ToString();
                        dtpAdmissionDate.Value = Convert.ToDateTime(reader["AdmissionDate"]);
                        txtDiagnosis.Text = reader["Diagnosis"].ToString();
                        
                        int depId = Convert.ToInt32(reader["ID_Department"]);
                        foreach (ComboBoxItem item in cmbDepartment.Items)
                        {
                            if (item.Value == depId)
                            {
                                cmbDepartment.SelectedItem = item;
                                break;
                            }
                        }
                    }
                }
            }
        }

private void BtnSave_Click(object sender, EventArgs e)
{
    if (string.IsNullOrWhiteSpace(txtFullName.Text))
    {
        MessageBox.Show("Заполните ФИО!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    // --- ДОБАВЛЕНО: Проверка возраста (не старше 18 лет) ---
    DateTime birthDate = dtpBirthDate.Value;
    int age = DateTime.Now.Year - birthDate.Year;
    if (birthDate.Date > DateTime.Now.AddYears(-age)) age--; // Корректировка, если день рождения еще не наступил в этом году

    if (age >= 18)
    {
        MessageBox.Show("Возраст воспитанника не может быть 18 лет и старше!", "Ограничение по возрасту", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }
    // -------------------------------------------------------

    if (cmbDepartment.SelectedItem == null)
    {
        MessageBox.Show("Сначала создайте отделения в базе данных!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    int selectedDepId = ((ComboBoxItem)cmbDepartment.SelectedItem).Value;

    using (var conn = new SqliteConnection(DbHelper.ConnectionString))
    {
        conn.Open();

        bool needCapacityCheck = true;

        if (_wardId > 0)
        {
            var checkCmd = new SqliteCommand("SELECT ID_Department FROM Wards WHERE ID_Ward = @id", conn);
            checkCmd.Parameters.AddWithValue("@id", _wardId);
            var currentDepIdObj = checkCmd.ExecuteScalar();
            if (currentDepIdObj != null && Convert.ToInt32(currentDepIdObj) == selectedDepId)
            {
                needCapacityCheck = false; 
            }
        }

        if (needCapacityCheck)
        {
            var capCmd = new SqliteCommand(@"
                SELECT 
                    d.Capacity, 
                    (SELECT COUNT(*) FROM Wards WHERE ID_Department = d.ID_Department) as Occupied
                FROM Departments d 
                WHERE d.ID_Department = @depId", conn);
            
            capCmd.Parameters.AddWithValue("@depId", selectedDepId);

            using (var reader = capCmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    int capacity = Convert.ToInt32(reader["Capacity"]);
                    int occupied = Convert.ToInt32(reader["Occupied"]);

                    if (occupied >= capacity)
                    {
                        MessageBox.Show($"В выбранном отделении нет свободных мест!\n\nМаксимальная вместимость: {capacity}\nУже числится воспитанников: {occupied}", 
                            "Ограничение мест", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
            }
        }

        var cmd = conn.CreateCommand();

        if (_wardId == 0)
        {
            cmd.CommandText = "INSERT INTO Wards (FullName, BirthDate, Gender, AdmissionDate, Diagnosis, ID_Department) VALUES (@fio, @bdate, @gender, @adate, @diag, @dep)";
        }
        else
        {
            cmd.CommandText = "UPDATE Wards SET FullName=@fio, BirthDate=@bdate, Gender=@gender, AdmissionDate=@adate, Diagnosis=@diag, ID_Department=@dep WHERE ID_Ward=@id";
            cmd.Parameters.AddWithValue("@id", _wardId);
        }

        cmd.Parameters.AddWithValue("@fio", txtFullName.Text);
        cmd.Parameters.AddWithValue("@bdate", dtpBirthDate.Value.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem.ToString());
        cmd.Parameters.AddWithValue("@adate", dtpAdmissionDate.Value.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("@diag", txtDiagnosis.Text);
        cmd.Parameters.AddWithValue("@dep", selectedDepId);

        cmd.ExecuteNonQuery();
    }

    DialogResult = DialogResult.OK;
    Close();
}
    }
}