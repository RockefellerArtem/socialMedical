using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace socialMedical
{
    public class FormRehabEdit : Form
    {
        private int _programId = 0;
        
        private TextBox txtName;
        private ComboBox cmbCategory;
        private ComboBox cmbStaff;
        private NumericUpDown numDuration;
        
        private Button btnSave;
        private Button btnCancel;

        public FormRehabEdit(int programId = 0)
        {
            _programId = programId;
            
            InitializeUI();
            
            cmbCategory.SelectedIndexChanged += (s, e) => {
                LoadStaffList(cmbCategory.SelectedItem.ToString());
            };            
            if (_programId > 0)
            {
                this.Text = "Редактирование программы";
                LoadData();
            }
            else
            {
                this.Text = "Создание программы ИПР";
            }
        }

        private void InitializeUI()
        {
            this.Size = new Size(420, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10);

            int yPos = 20;
            int margin = 30;

            // Название
            this.Controls.Add(new Label { Text = "Название программы:", Location = new Point(margin, yPos), AutoSize = true });
            txtName = new TextBox { Location = new Point(margin, yPos + 25), Width = 340 };
            this.Controls.Add(txtName);
            yPos += 60;

            // Категория
            this.Controls.Add(new Label { Text = "Категория реабилитации:", Location = new Point(margin, yPos), AutoSize = true });
            cmbCategory = new ComboBox { Location = new Point(margin, yPos + 25), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCategory.Items.AddRange(new string[] { "Медицинская реабилитация", "Психологическая коррекция", "Дефектологическая программа", "Социально-бытовая адаптация", "Лечебная физкультура (ЛФК)" });
            cmbCategory.SelectedIndex = 0;
            this.Controls.Add(cmbCategory);
            yPos += 60;

            // Сотрудник (Куратор)
            this.Controls.Add(new Label { Text = "Ответственный сотрудник:", Location = new Point(margin, yPos), AutoSize = true });
            cmbStaff = new ComboBox { Location = new Point(margin, yPos + 25), Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
            this.Controls.Add(cmbStaff);
            yPos += 60;

            // Длительность
            this.Controls.Add(new Label { Text = "Длительность (в днях):", Location = new Point(margin, yPos), AutoSize = true });
            numDuration = new NumericUpDown { Location = new Point(margin, yPos + 25), Width = 340, Minimum = 1, Maximum = 1000, Value = 30 };
            this.Controls.Add(numDuration);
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
        
        private string[] GetPositionsForCategory(string category)
        {
            return category switch
            {
                "Медицинская реабилитация" => new[] { "Врач", "Медицинская сестра" },
                "Психологическая коррекция" => new[] { "Психолог" },
                "Дефектологическая программа" => new[] { "Педагог-дефектолог" },
                "Социально-бытовая адаптация" => new[] { "Воспитатель" },
                "Лечебная физкультура (ЛФК)" => new[] { "Врач", "Медицинская сестра" },
                _ => new[] { "Администрация" }
            };
        }

        private void LoadStaffList(string selectedCategory)
        {
            cmbStaff.Items.Clear();
    
            var positions = GetPositionsForCategory(selectedCategory);

            string positionFilter = "'" + string.Join("','", positions) + "'";

            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                
                var cmd = new SqliteCommand($"SELECT ID_Staff, FullName, Position FROM Staff WHERE Position IN ({positionFilter})", conn);
        
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string displayName = $"{reader["FullName"]} ({reader["Position"]})";
                        int id = Convert.ToInt32(reader["ID_Staff"]);
                        cmbStaff.Items.Add(new ComboBoxItem(displayName, id));
                    }
                }
            }

            if (cmbStaff.Items.Count > 0) 
                cmbStaff.SelectedIndex = 0;
            else
                cmbStaff.Text = "Нет подходящих специалистов";
        }
        
        private void LoadData()
        {
            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                var cmd = new SqliteCommand("SELECT * FROM RehabPrograms WHERE ID_Program = @id", conn);
                cmd.Parameters.AddWithValue("@id", _programId);
                
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtName.Text = reader["Name"].ToString();
                        
                        string cat = reader["Category"].ToString();
                        if (cmbCategory.Items.Contains(cat)) cmbCategory.SelectedItem = cat;

                        numDuration.Value = Convert.ToDecimal(reader["DurationDays"]);

                        int staffId = Convert.ToInt32(reader["ID_Staff"]);
                        foreach (ComboBoxItem item in cmbStaff.Items)
                        {
                            if (item.Value == staffId)
                            {
                                cmbStaff.SelectedItem = item;
                                break;
                            }
                        }
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название программы!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbStaff.SelectedItem == null)
            {
                MessageBox.Show("Выберите ответственного сотрудника. Если список пуст, сначала добавьте сотрудников в базу.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int selectedStaffId = ((ComboBoxItem)cmbStaff.SelectedItem).Value;

            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();

                if (_programId == 0)
                {
                    cmd.CommandText = "INSERT INTO RehabPrograms (Name, Category, ID_Staff, DurationDays) VALUES (@name, @cat, @staff, @dur)";
                }
                else
                {
                    cmd.CommandText = "UPDATE RehabPrograms SET Name=@name, Category=@cat, ID_Staff=@staff, DurationDays=@dur WHERE ID_Program=@id";
                    cmd.Parameters.AddWithValue("@id", _programId);
                }

                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@cat", cmbCategory.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@staff", selectedStaffId);
                cmd.Parameters.AddWithValue("@dur", numDuration.Value);

                cmd.ExecuteNonQuery();
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }

    public class ComboBoxItem
    {
        public string Text { get; set; }
        public int Value { get; set; }

        public ComboBoxItem(string text, int value)
        {
            Text = text;
            Value = value;
        }

        public override string ToString()
        {
            return Text;
        }
    }
}