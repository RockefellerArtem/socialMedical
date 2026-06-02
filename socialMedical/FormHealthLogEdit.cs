using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace socialMedical
{
    public class FormHealthLogEdit : Form
    {
        private int _logId = 0;
        
        private ComboBox cmbWard;
        private ComboBox cmbStaff;
        private DateTimePicker dtpDate;
        private ComboBox cmbEventType;
        private TextBox txtNotes;
        
        private Button btnSave;
        private Button btnCancel;

        public FormHealthLogEdit(int logId = 0)
        {
            _logId = logId;
            InitializeUI();
            LoadWardsAndStaff();
            
            if (_logId > 0)
            {
                this.Text = "Редактирование медицинской записи";
                LoadData();
            }
            else
            {
                this.Text = "Новая запись в журнал здоровья";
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

            this.Controls.Add(new Label { Text = "Воспитанник (пациент):", Location = new Point(margin, yPos), AutoSize = true });
            cmbWard = new ComboBox { Location = new Point(margin, yPos + 25), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cmbWard);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Сотрудник (кто проводил осмотр):", Location = new Point(margin, yPos), AutoSize = true });
            cmbStaff = new ComboBox { Location = new Point(margin, yPos + 25), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cmbStaff);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Дата и время:", Location = new Point(margin, yPos), AutoSize = true });
            dtpDate = new DateTimePicker { 
                Location = new Point(margin, yPos + 25), 
                Width = 340, 
                Format = DateTimePickerFormat.Custom, 
                CustomFormat = "dd.MM.yyyy HH:mm"
            };
            this.Controls.Add(dtpDate);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Тип мероприятия:", Location = new Point(margin, yPos), AutoSize = true });
            cmbEventType = new ComboBox { Location = new Point(margin, yPos + 25), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbEventType.Items.AddRange(new string[] { "Плановый осмотр", "Выдача лекарств", "Процедура / Укол", "Обострение / Жалоба", "Первичный осмотр" });
            cmbEventType.SelectedIndex = 0;
            this.Controls.Add(cmbEventType);
            yPos += 60;

            this.Controls.Add(new Label { Text = "Заключение и рекомендации:", Location = new Point(margin, yPos), AutoSize = true });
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

private void LoadWardsAndStaff()
{
    cmbWard.Items.Clear();
    cmbStaff.Items.Clear();

    using (var conn = new SqliteConnection(DbHelper.ConnectionString))
    {
        conn.Open();
        
        var cmdWards = new SqliteCommand("SELECT ID_Ward, FullName FROM Wards", conn);
        using (var reader = cmdWards.ExecuteReader())
        {
            while (reader.Read())
            {
                cmbWard.Items.Add(new ComboBoxItem(reader["FullName"].ToString(), Convert.ToInt32(reader["ID_Ward"])));
            }
        }

        var cmdStaff = new SqliteCommand("SELECT ID_Staff, FullName, Position FROM Staff WHERE Position IN ('Врач', 'Медицинская сестра') OR ID_Staff = @currentUserId", conn);
        cmdStaff.Parameters.AddWithValue("@currentUserId", AppSession.Id);

        using (var reader = cmdStaff.ExecuteReader())
        {
            while (reader.Read())
            {
                cmbStaff.Items.Add(new ComboBoxItem($"{reader["FullName"]} ({reader["Position"]})", Convert.ToInt32(reader["ID_Staff"])));
            }
        }
    }

    if (cmbWard.Items.Count > 0) cmbWard.SelectedIndex = 0;

    if (AppSession.Role != "Администратор")
    {
        cmbStaff.Enabled = false;
        
        foreach (ComboBoxItem item in cmbStaff.Items)
        {
            if (item.Value == AppSession.Id)
            {
                cmbStaff.SelectedItem = item;
                break;
            }
        }
    }
    else
    {
        if (cmbStaff.Items.Count > 0) cmbStaff.SelectedIndex = 0;
    }
}

        private void LoadData()
        {
            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT * FROM HealthLog WHERE ID_Log = @id", conn);
                cmd.Parameters.AddWithValue("@id", _logId);
                
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        dtpDate.Value = Convert.ToDateTime(reader["LogDate"]);
                        
                        string ev = reader["EventType"].ToString();
                        if (cmbEventType.Items.Contains(ev)) cmbEventType.SelectedItem = ev;

                        txtNotes.Text = reader["Notes"].ToString();

                        int wId = Convert.ToInt32(reader["ID_Ward"]);
                        foreach (ComboBoxItem item in cmbWard.Items)
                            if (item.Value == wId) { cmbWard.SelectedItem = item; break; }

                        int sId = Convert.ToInt32(reader["ID_Staff"]);
                        foreach (ComboBoxItem item in cmbStaff.Items)
                            if (item.Value == sId) { cmbStaff.SelectedItem = item; break; }
                    }
                }
            }
        }

private void BtnSave_Click(object sender, EventArgs e)
{
    if (cmbWard.SelectedItem == null || cmbStaff.SelectedItem == null)
    {
        MessageBox.Show("Необходимо выбрать воспитанника и медицинского сотрудника!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    int wardId = ((ComboBoxItem)cmbWard.SelectedItem).Value;
    int staffId = ((ComboBoxItem)cmbStaff.SelectedItem).Value;
    DateTime selectedDate = dtpDate.Value;

    using (var conn = new SqliteConnection(DbHelper.ConnectionString))
    {
        conn.Open();

        var checkCmd = new SqliteCommand("SELECT LogDate FROM HealthLog WHERE ID_Staff = @staff AND ID_Log != @id", conn);
        checkCmd.Parameters.AddWithValue("@staff", staffId);
        checkCmd.Parameters.AddWithValue("@id", _logId);

        using (var reader = checkCmd.ExecuteReader())
        {
            while (reader.Read())
            {
                DateTime existingDate = Convert.ToDateTime(reader["LogDate"]);
                
                if (Math.Abs((selectedDate - existingDate).TotalMinutes) < 30) 
                {
                    MessageBox.Show($"У данного сотрудника уже есть запись на {existingDate:HH:mm}.\nСоблюдайте интервал между приемами минимум 30 минут!", "Наложение расписания", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
        }

        var cmd = conn.CreateCommand();

        if (_logId == 0)
        {
            cmd.CommandText = "INSERT INTO HealthLog (ID_Ward, ID_Staff, LogDate, EventType, Notes) VALUES (@ward, @staff, @date, @type, @notes)";
        }
        else
        {
            cmd.CommandText = "UPDATE HealthLog SET ID_Ward=@ward, ID_Staff=@staff, LogDate=@date, EventType=@type, Notes=@notes WHERE ID_Log=@id";
            cmd.Parameters.AddWithValue("@id", _logId);
        }

        cmd.Parameters.AddWithValue("@ward", wardId);
        cmd.Parameters.AddWithValue("@staff", staffId);
        cmd.Parameters.AddWithValue("@date", selectedDate.ToString("yyyy-MM-dd HH:mm"));
        cmd.Parameters.AddWithValue("@type", cmbEventType.SelectedItem.ToString());
        cmd.Parameters.AddWithValue("@notes", txtNotes.Text);

        cmd.ExecuteNonQuery();
    }

    this.DialogResult = DialogResult.OK;
    this.Close();
}    }
}