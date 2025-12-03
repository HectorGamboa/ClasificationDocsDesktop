using Application.UseCases.Users;
using System.Windows.Forms;

namespace Presentation.WinForms.UserControls
{
    public partial class UsersUserControl : UserControl
    {
        private readonly GetAllUsersHandler _getAllUsersHandler;

        public UsersUserControl(GetAllUsersHandler getAllUsersHandler)
        {
            InitializeComponent();
            _getAllUsersHandler = getAllUsersHandler;
            LoadUsers();
        }

        private async void LoadUsers()
        {
            var query = new GetAllUsersQuery();
            var users = await _getAllUsersHandler.Handle(query);
            usersDataGridView.DataSource = users;
        }
    }
}
