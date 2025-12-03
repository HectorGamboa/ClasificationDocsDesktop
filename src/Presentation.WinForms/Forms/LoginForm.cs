using Application.UseCases.Login;

namespace Presentation.WinForms.Forms
{
    public partial class LoginForm : Form
    {
        private readonly LoginUserHandler _loginUserHandler;
        private readonly Func<DashboardForm> _dashboardFormFactory;

        public LoginForm(LoginUserHandler loginUserHandler, Func<DashboardForm> dashboardFormFactory)
        {
            InitializeComponent();
            _loginUserHandler = loginUserHandler;
            _dashboardFormFactory = dashboardFormFactory;
        }

        private async void loginButton_Click(object sender, EventArgs e)
        {
            var command = new LoginUserCommand
            {
                Username = usernameTextBox.Text,
                Password = passwordTextBox.Text
            };

            var isAuthenticated = await _loginUserHandler.Handle(command);

            if (isAuthenticated)
            {
                var dashboardForm = _dashboardFormFactory();
                dashboardForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
