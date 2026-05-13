using System.Linq;
using System.Windows;
using RetailStore.Helpers;
using RetailStore.Models;

namespace RetailStore.Views
{
    public partial class LoginWindow : Window
    {
        RetailStoreDbContext context = new RetailStoreDbContext();

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = pwdPassword.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Please enter username and password.";
                lblError.Visibility = Visibility.Visible;
                return;
            }

            User user = context.Users.FirstOrDefault(u => u.Username == username && u.IsActive == true);

            if (user == null || !PasswordHelper.Verify(password, user.PasswordHash))
            {
                lblError.Text = "Invalid username or password.";
                lblError.Visibility = Visibility.Visible;
                return;
            }

            SessionHelper.CurrentUser = user;

            MainWindow main = new MainWindow();
            main.Show();
            this.Close();
        }
    }
}