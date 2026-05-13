using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using RetailStore.Helpers;
using RetailStore.Views.Pages;

namespace RetailStore.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SetupByRole();
            NavigateDefault();
        }

        private void SetupByRole()
        {
            string role = SessionHelper.CurrentUser?.Role ?? "";
            string name = SessionHelper.CurrentUser?.FullName ?? "";

            lblUser.Text = name;
            lblRole.Text = role.ToUpper();

            switch (role)
            {
                case "Admin":
                    roleBadge.Background = new SolidColorBrush(Color.FromRgb(183, 28, 28));
                    lblRole.Foreground = Brushes.White;
                    break;
                case "Manager":
                    roleBadge.Background = new SolidColorBrush(Color.FromRgb(230, 81, 0));
                    lblRole.Foreground = Brushes.White;
                    break;
                case "Cashier":
                    roleBadge.Background = new SolidColorBrush(Color.FromRgb(27, 94, 32));
                    lblRole.Foreground = Brushes.White;
                    break;
            }

            if (role == "Admin")
            {
                btnDashboard.Visibility = Visibility.Visible;
                btnProducts.Visibility = Visibility.Visible;
                btnSales.Visibility = Visibility.Visible;
                btnSuppliers.Visibility = Visibility.Visible;
                btnInventory.Visibility = Visibility.Visible;
                btnEmployees.Visibility = Visibility.Visible;
                btnReports.Visibility = Visibility.Visible;
            }
            else if (role == "Manager")
            {
                btnDashboard.Visibility = Visibility.Visible;
                btnProducts.Visibility = Visibility.Visible;
                btnSales.Visibility = Visibility.Visible;
                btnSuppliers.Visibility = Visibility.Visible;
                btnInventory.Visibility = Visibility.Visible;
                btnEmployees.Visibility = Visibility.Collapsed;
                btnReports.Visibility = Visibility.Visible;
            }
            else if (role == "Cashier")
            {
                btnDashboard.Visibility = Visibility.Collapsed;
                btnProducts.Visibility = Visibility.Collapsed;
                btnSales.Visibility = Visibility.Visible;
                btnSuppliers.Visibility = Visibility.Collapsed;
                btnInventory.Visibility = Visibility.Collapsed;
                btnEmployees.Visibility = Visibility.Collapsed;
                btnReports.Visibility = Visibility.Collapsed;
            }
        }

        private void NavigateDefault()
        {
            string role = SessionHelper.CurrentUser?.Role ?? "";

            if (role == "Cashier")
                MainFrame.Navigate(new SalesPage());
            else
                MainFrame.Navigate(new DashboardPage());
        }

        private void NavButton_Click(object sender, RoutedEventArgs e)
        {
            string tag = ((Button)sender).Tag.ToString();

            if (!SessionHelper.CanAccess(tag))
            {
                MessageBox.Show("You do not have permission to access this page.",
                    "Access Denied", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            switch (tag)
            {
                case "Dashboard": MainFrame.Navigate(new DashboardPage()); break;
                case "Products": MainFrame.Navigate(new ProductsPage()); break;
                case "Sales": MainFrame.Navigate(new SalesPage()); break;
                case "Suppliers": MainFrame.Navigate(new SuppliersPage()); break;
                case "Inventory": MainFrame.Navigate(new InventoryPage()); break;
                case "Employees": MainFrame.Navigate(new EmployeesPage()); break;
                case "Reports": MainFrame.Navigate(new ReportsPage()); break;
            }
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            SessionHelper.Logout();
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}