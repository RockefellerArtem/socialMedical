namespace socialMedical
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Панели для верстки
        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.Panel panelTitleBar;
        private System.Windows.Forms.Panel panelDesktopPane;

        // Кнопки меню
        private System.Windows.Forms.Button btnHealth;
        private System.Windows.Forms.Button btnRehab;
        private System.Windows.Forms.Button btnStaff;
        private System.Windows.Forms.Button btnDepartments;
        private System.Windows.Forms.Button btnWards;
        
        // НОВАЯ КНОПКА ВЫХОДА
        private System.Windows.Forms.Button btnLogout; 
        
        // Заголовок
        private System.Windows.Forms.Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnHealth = new System.Windows.Forms.Button();
            this.btnRehab = new System.Windows.Forms.Button();
            this.btnStaff = new System.Windows.Forms.Button();
            this.btnDepartments = new System.Windows.Forms.Button();
            this.btnWards = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelLogo = new System.Windows.Forms.Panel();
            this.panelTitleBar = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelDesktopPane = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            this.panelTitleBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(51)))), ((int)(((byte)(76)))));
            this.panelSidebar.Controls.Add(this.btnHealth);
            this.panelSidebar.Controls.Add(this.btnRehab);
            this.panelSidebar.Controls.Add(this.btnStaff);
            this.panelSidebar.Controls.Add(this.btnDepartments);
            this.panelSidebar.Controls.Add(this.btnWards);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Controls.Add(this.panelLogo);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelSidebar.Location = new System.Drawing.Point(0, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(220, 561);
            this.panelSidebar.TabIndex = 0;
            // 
            // btnHealth
            // 
            this.btnHealth.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnHealth.FlatAppearance.BorderSize = 0;
            this.btnHealth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHealth.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnHealth.Location = new System.Drawing.Point(0, 320);
            this.btnHealth.Name = "btnHealth";
            this.btnHealth.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnHealth.Size = new System.Drawing.Size(220, 60);
            this.btnHealth.TabIndex = 5;
            this.btnHealth.Text = " Журнал здоровья";
            this.btnHealth.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHealth.UseVisualStyleBackColor = true;
            // 
            // btnRehab
            // 
            this.btnRehab.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRehab.FlatAppearance.BorderSize = 0;
            this.btnRehab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRehab.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnRehab.Location = new System.Drawing.Point(0, 260);
            this.btnRehab.Name = "btnRehab";
            this.btnRehab.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnRehab.Size = new System.Drawing.Size(220, 60);
            this.btnRehab.TabIndex = 4;
            this.btnRehab.Text = " Программы (ИПР)";
            this.btnRehab.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRehab.UseVisualStyleBackColor = true;
            // 
            // btnStaff
            // 
            this.btnStaff.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnStaff.FlatAppearance.BorderSize = 0;
            this.btnStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStaff.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnStaff.Location = new System.Drawing.Point(0, 200);
            this.btnStaff.Name = "btnStaff";
            this.btnStaff.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnStaff.Size = new System.Drawing.Size(220, 60);
            this.btnStaff.TabIndex = 3;
            this.btnStaff.Text = " Сотрудники";
            this.btnStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStaff.UseVisualStyleBackColor = true;
            // 
            // btnDepartments
            // 
            this.btnDepartments.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDepartments.FlatAppearance.BorderSize = 0;
            this.btnDepartments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDepartments.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnDepartments.Location = new System.Drawing.Point(0, 140);
            this.btnDepartments.Name = "btnDepartments";
            this.btnDepartments.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnDepartments.Size = new System.Drawing.Size(220, 60);
            this.btnDepartments.TabIndex = 2;
            this.btnDepartments.Text = " Отделения";
            this.btnDepartments.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDepartments.UseVisualStyleBackColor = true;
            // 
            // btnWards
            // 
            this.btnWards.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnWards.FlatAppearance.BorderSize = 0;
            this.btnWards.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWards.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnWards.Location = new System.Drawing.Point(0, 80);
            this.btnWards.Name = "btnWards";
            this.btnWards.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnWards.Size = new System.Drawing.Size(220, 60);
            this.btnWards.TabIndex = 1;
            this.btnWards.Text = " Воспитанники";
            this.btnWards.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnWards.UseVisualStyleBackColor = true;
            // 
            // btnLogout
            // 
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.ForeColor = System.Drawing.Color.Gainsboro;
            this.btnLogout.Location = new System.Drawing.Point(0, 501);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(220, 60);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = " Выход";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(39)))), ((int)(((byte)(58)))));
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(220, 80);
            this.panelLogo.TabIndex = 0;
            // 
            // panelTitleBar
            // 
            this.panelTitleBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(136)))));
            this.panelTitleBar.Controls.Add(this.lblTitle);
            this.panelTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTitleBar.Location = new System.Drawing.Point(220, 0);
            this.panelTitleBar.Name = "panelTitleBar";
            this.panelTitleBar.Size = new System.Drawing.Size(764, 80);
            this.panelTitleBar.TabIndex = 1;
            // 
            // lblTitle
            // 
            this.lblTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(310, 27);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(117, 26);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ГЛАВНАЯ";
            // 
            // panelDesktopPane
            // 
            this.panelDesktopPane.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelDesktopPane.Location = new System.Drawing.Point(220, 80);
            this.panelDesktopPane.Name = "panelDesktopPane";
            this.panelDesktopPane.Size = new System.Drawing.Size(764, 481);
            this.panelDesktopPane.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.panelDesktopPane);
            this.Controls.Add(this.panelTitleBar);
            this.Controls.Add(this.panelSidebar);
            this.MinimumSize = new System.Drawing.Size(900, 500);
            this.Name = "Form1";
            this.Text = "АИС: Лесная сказка";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelSidebar.ResumeLayout(false);
            this.panelTitleBar.ResumeLayout(false);
            this.panelTitleBar.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}