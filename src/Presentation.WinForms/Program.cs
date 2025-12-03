using Application.Interfaces;
using Application.UseCases.Login;
using Application.UseCases.Users;
using Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Presentation.WinForms.Forms;
using System;
using System.Windows.Forms;

namespace Presentation.WinForms
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var services = new ServiceCollection();
            ConfigureServices(services);

            using (var serviceProvider = services.BuildServiceProvider())
            {
                var loginForm = serviceProvider.GetRequiredService<LoginForm>();
                Application.Run(loginForm);
            }
        }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IUserRepository, UserRepository>();
            services.AddTransient<LoginUserHandler>();
            services.AddTransient<GetAllUsersHandler>();
            services.AddTransient<LoginForm>();
            services.AddTransient<DashboardForm>();
            services.AddTransient<UsersUserControl>();
        }
    }
}
