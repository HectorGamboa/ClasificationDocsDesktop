using Presentation.WinForms.UserControls;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Presentation.WinForms.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly Func<UsersUserControl> _usersUserControlFactory;

        public DashboardForm(Func<UsersUserControl> usersUserControlFactory)
        {
            InitializeComponent();
            _usersUserControlFactory = usersUserControlFactory;
            LoadUserControl(new HomeUserControl());
        }

        private void homeButton_Click(object sender, EventArgs e)
        {
            LoadUserControl(new HomeUserControl());
        }

        private void usersButton_Click(object sender, EventArgs e)
        {
            LoadUserControl(_usersUserControlFactory());
        }

        private void settingsButton_Click(object sender, EventArgs e)
        {
            LoadUserControl(new SettingsUserControl());
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.OpenForms[0].Show();
        }

        private void LoadUserControl(UserControl userControl)
        {
            mainPanel.Controls.Clear();
            userControl.Dock = DockStyle.Fill;
            mainPanel.Controls.Add(userControl);
        }
    }
}
