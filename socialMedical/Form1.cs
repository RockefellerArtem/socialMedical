using System;
using System.Windows.Forms;

namespace socialMedical
{
    public partial class Form1 : Form
    {
        private DbHelper _dbHelper;
        private UserControl _activeControl;
        
        public Form1()
        {
            InitializeComponent();
            _dbHelper = new DbHelper();
            
            this.Text = $"Пользователь: {AppSession.Name} ({AppSession.Role})";
            
            btnWards.Click += BtnWards_Click;
            btnDepartments.Click += BtnDepartments_Click;
            btnStaff.Click += BtnStaff_Click;
            btnRehab.Click += BtnRehab_Click;
            btnHealth.Click += BtnHealth_Click;

            ApplyRoleAccess();
        }
        
        private void ApplyRoleAccess()
        {
            if (AppSession.Role != "Администратор")
            {
                btnWards.Visible = false;
                btnDepartments.Visible = false;
                btnStaff.Visible = false;
            }
        }
        
        private void btnLogout_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _dbHelper.InitializeDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации базы данных:\n{ex.Message}", 
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            if (AppSession.Role == "Администратор")
            {
                btnWards.PerformClick(); 
            }
            else
            {
                btnRehab.PerformClick();
            }
        }
        
        private void OpenChildControl(UserControl childControl, string title)
        {
            if (_activeControl != null)
            {
                panelDesktopPane.Controls.Remove(_activeControl);
                _activeControl.Dispose();
            }

            _activeControl = childControl;
            childControl.Dock = DockStyle.Fill;
            panelDesktopPane.Controls.Add(childControl);
            lblTitle.Text = title;
        }

        private void BtnWards_Click(object sender, EventArgs e)
        {
            OpenChildControl(new UcWards(), "ВОСПИТАННИКИ");
        }
        
        private void BtnDepartments_Click(object sender, EventArgs e)
        {
            OpenChildControl(new UcDepartments(), "ОТДЕЛЕНИЯ");
        }

        private void BtnStaff_Click(object sender, EventArgs e)
        {
            OpenChildControl(new UcStaff(), "ПЕРСОНАЛ УЧРЕЖДЕНИЯ");
        }

        private void BtnRehab_Click(object sender, EventArgs e)
        {
            OpenChildControl(new UcRehab(), "ПРОГРАММЫ РЕАБИЛИТАЦИИ (ИПР)");
        }

        private void BtnHealth_Click(object sender, EventArgs e)
        {
            OpenChildControl(new UcHealthLog(), "МЕДИЦИНСКИЙ ЖУРНАЛ (ОСМОТРЫ)");
        }
    }
}