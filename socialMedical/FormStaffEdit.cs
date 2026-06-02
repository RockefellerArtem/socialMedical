using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace socialMedical
{
    public class FormStaffEdit : Form
    {
        private int _staffId = 0;
        
        private TextBox txtFullName;
        private ComboBox cmbPosition;
        private TextBox txtSpecialization;
        private MaskedTextBox txtPhone;
        
        private TextBox txtLogin;
        private TextBox txtPassword;
        private ComboBox cmbRole;
        
        private Button btnSave;
        private Button btnCancel;

        public FormStaffEdit(int staffId = 0)
        {
            _staffId = staffId;
            InitializeUI();
            
            if (_staffId > 0)
            {
                this.Text = "Редактирование профиля сотрудника";
                LoadData();
            }
            else
            {
                this.Text = "Добавление нового сотрудника";
            }
        }

        private void InitializeUI()
        {
            this.Size = new Size(420, 650);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            int yPos = 20;
            int margin = 30;

            // ФИО
            this.Controls.Add(new Label { Text = "ФИО сотрудника:", Location = new Point(margin, yPos), AutoSize = true });
            txtFullName = new TextBox { Location = new Point(margin, yPos + 25), Width = 340 };
            this.Controls.Add(txtFullName);
            yPos += 60;

            // Должность
            this.Controls.Add(new Label { Text = "Категория должности:", Location = new Point(margin, yPos), AutoSize = true });
            cmbPosition = new ComboBox { Location = new Point(margin, yPos + 25), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPosition.Items.AddRange(new string[] { "Врач", "Медицинская сестра", "Педагог-дефектолог", "Психолог", "Воспитатель", "Администрация" });
            cmbPosition.SelectedIndex = 0;
            this.Controls.Add(cmbPosition);
            yPos += 60;

            // Специализация
            this.Controls.Add(new Label { Text = "Специализация (например, Педиатр):", Location = new Point(margin, yPos), AutoSize = true });
            txtSpecialization = new TextBox { Location = new Point(margin, yPos + 25), Width = 340 };
            this.Controls.Add(txtSpecialization);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Контактный телефон:", Location = new Point(margin, yPos), AutoSize = true });
            txtPhone = new MaskedTextBox { Location = new Point(margin, yPos + 25), Width = 340, Mask = "+7 (000) 000-00-00" };
            this.Controls.Add(txtPhone);
            yPos += 70;

            Label lblDivider = new Label { Text = "ДАННЫЕ ДЛЯ ВХОДА В СИСТЕМУ", Location = new Point(margin, yPos), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold), ForeColor = Color.DimGray };
            this.Controls.Add(lblDivider);
            yPos += 30;

            // Системная роль
            this.Controls.Add(new Label { Text = "Уровень доступа (Роль):", Location = new Point(margin, yPos), AutoSize = true });
            cmbRole = new ComboBox { Location = new Point(margin, yPos + 25), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new string[] { "Сотрудник (Нет доступа)", "Врач", "Воспитатель/Педагог", "Администратор" });
            cmbRole.SelectedIndex = 0;
            this.Controls.Add(cmbRole);
            yPos += 60;

            // Логин
            this.Controls.Add(new Label { Text = "Логин:", Location = new Point(margin, yPos), AutoSize = true });
            txtLogin = new TextBox { Location = new Point(margin, yPos + 25), Width = 340 };
            this.Controls.Add(txtLogin);
            yPos += 60;

            // Пароль
            this.Controls.Add(new Label { Text = "Пароль:", Location = new Point(margin, yPos), AutoSize = true });
            txtPassword = new TextBox { Location = new Point(margin, yPos + 25), Width = 340 };
            this.Controls.Add(txtPassword);
            yPos += 70;

            // Кнопки
            btnSave = new Button { Text = "Сохранить", Location = new Point(margin, yPos), Width = 160, Height = 40, BackColor = Color.FromArgb(0, 150, 136), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            btnCancel = new Button { Text = "Отмена", Location = new Point(210, yPos), Width = 160, Height = 40, BackColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();
            this.Controls.Add(btnCancel);
        }

        private void LoadData()
        {
            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT * FROM Staff WHERE ID_Staff = @id", conn);
                cmd.Parameters.AddWithValue("@id", _staffId);
                
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtFullName.Text = reader["FullName"].ToString();
                        
                        string pos = reader["Position"].ToString();
                        if (cmbPosition.Items.Contains(pos)) cmbPosition.SelectedItem = pos;
                            
                        txtSpecialization.Text = reader["Specialization"].ToString();
                        txtPhone.Text = reader["Phone"].ToString();

                        string role = reader["Role"].ToString();
                        if (cmbRole.Items.Contains(role)) cmbRole.SelectedItem = role;

                        txtLogin.Text = reader["Login"].ToString();
                        txtPassword.Text = reader["Password"].ToString();
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО сотрудника!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!txtPhone.MaskFull)
            {
                MessageBox.Show("Введите телефон полностью!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRole.SelectedIndex > 0 && (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text)))
            {
                MessageBox.Show("Если сотруднику выдан доступ в систему, необходимо указать Логин и Пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var conn = new SqliteConnection(DbHelper.ConnectionString))
                {
                    conn.Open();
                    var cmd = conn.CreateCommand();

                    if (_staffId == 0)
                    {
                        cmd.CommandText = "INSERT INTO Staff (FullName, Position, Specialization, Phone, Login, Password, Role) VALUES (@fio, @pos, @spec, @phone, @log, @pass, @role)";
                    }
                    else
                    {
                        cmd.CommandText = "UPDATE Staff SET FullName=@fio, Position=@pos, Specialization=@spec, Phone=@phone, Login=@log, Password=@pass, Role=@role WHERE ID_Staff=@id";
                        cmd.Parameters.AddWithValue("@id", _staffId);
                    }

                    cmd.Parameters.AddWithValue("@fio", txtFullName.Text);
                    cmd.Parameters.AddWithValue("@pos", cmbPosition.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@spec", txtSpecialization.Text);
                    cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
                    
                    cmd.Parameters.AddWithValue("@log", string.IsNullOrWhiteSpace(txtLogin.Text) ? DBNull.Value : txtLogin.Text);
                    cmd.Parameters.AddWithValue("@pass", string.IsNullOrWhiteSpace(txtPassword.Text) ? DBNull.Value : txtPassword.Text);
                    cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());

                    cmd.ExecuteNonQuery();
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                MessageBox.Show("Такой логин уже занят другим сотрудником! Придумайте другой.", "Ошибка уникальности", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}