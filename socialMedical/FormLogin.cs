using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace socialMedical
{
    public class FormLogin : Form
    {
        public string LoggedInUserName { get; private set; }
        public string LoggedInUserRole { get; private set; }

        private TextBox txtLogin;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnExit;
        
        private DbHelper _dbHelper = new DbHelper();

        public FormLogin()
        {
            InitializeUI();
            
            _dbHelper.InitializeDatabase();

        }

        private void InitializeUI()
        {
            this.Size = new Size(350, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(51, 51, 76);
            this.Font = new Font("Segoe UI", 11);

            int yPos = 40;
            int margin = 40;

            Label lblTitle = new Label { Text = "АВТОРИЗАЦИЯ", Location = new Point(0, yPos), Width = this.Width, TextAlign = ContentAlignment.MiddleCenter, ForeColor = Color.White, Font = new Font("Segoe UI", 16, FontStyle.Bold) };
            this.Controls.Add(lblTitle);
            yPos += 70;
            
            this.Controls.Add(new Label { Text = "Логин:", Location = new Point(margin, yPos), AutoSize = true, ForeColor = Color.Gainsboro });
            txtLogin = new TextBox { Location = new Point(margin, yPos + 25), Width = 270, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtLogin);
            yPos += 70;

            this.Controls.Add(new Label { Text = "Пароль:", Location = new Point(margin, yPos), AutoSize = true, ForeColor = Color.Gainsboro });
            txtPassword = new TextBox { Location = new Point(margin, yPos + 25), Width = 270, UseSystemPasswordChar = true, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            this.Controls.Add(txtPassword);
            yPos += 80;

            btnLogin = new Button { Text = "ВОЙТИ", Location = new Point(margin, yPos), Width = 270, Height = 45, BackColor = Color.FromArgb(0, 150, 136), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            this.Controls.Add(btnLogin);
            yPos += 55;

            btnExit = new Button { Text = "ВЫХОД", Location = new Point(margin, yPos), Width = 270, Height = 40, BackColor = Color.FromArgb(39, 39, 58), ForeColor = Color.Gainsboro, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Click += (s, e) => Application.Exit();
            this.Controls.Add(btnExit);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var conn = new SqliteConnection(DbHelper.ConnectionString))
            {
                conn.Open();
                
                var cmd = new SqliteCommand("SELECT ID_Staff, FullName, Role, Position FROM Staff WHERE Login = @log AND Password = @pass", conn);
                cmd.Parameters.AddWithValue("@log", txtLogin.Text);
                cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        AppSession.Id = Convert.ToInt32(reader["ID_Staff"]);
                        AppSession.Name = reader["FullName"].ToString();
                        AppSession.Role = reader["Role"].ToString();
                        AppSession.Position = reader["Position"].ToString();

                        if (AppSession.Role == "Сотрудник (Нет доступа)")
                        {
                            MessageBox.Show("У вашей учетной записи нет прав для входа в систему.", "Отказ в доступе", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}