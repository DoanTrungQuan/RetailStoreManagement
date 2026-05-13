using RetailStore.Helpers;
using RetailStore.Models;
using System.Linq;
using System.Windows;

namespace RetailStore
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            using (var db = new RetailStoreDbContext())
            {
                var admin = db.Users.FirstOrDefault(u => u.Username == "admin");
                if (admin != null && admin.PasswordHash == "$2a$11$PLACEHOLDER")
                {
                    admin.PasswordHash = PasswordHelper.Hash("Admin@123");
                    db.SaveChanges();
                }
            }
        }
        public App()
        {
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender,
            System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(e.Exception.ToString());

            e.Handled = true;
        }
    }
}