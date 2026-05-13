using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RetailStore.Models;

namespace RetailStore.Views.Pages
{
    public partial class EmployeesPage : Page
    {
        RetailStoreDbContext context = new RetailStoreDbContext();

        public EmployeesPage()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            dgEmployees.ItemsSource = context.Employees.ToList();
            lblStatus.Text = context.Employees.Count() + " employees.";
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            dgEmployees.ItemsSource = context.Employees
                .Where(emp => emp.FullName.ToLower().Contains(keyword) ||
                              emp.Role.ToLower().Contains(keyword))
                .ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            EmployeeDialog dlg = new EmployeeDialog();
            dlg.ShowDialog();
            context = new RetailStoreDbContext();
            LoadEmployees();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            Employee emp = context.Employees.Find(id);
            if (emp != null)
            {
                EmployeeDialog dlg = new EmployeeDialog(emp);
                dlg.ShowDialog();
                context = new RetailStoreDbContext();
                LoadEmployees();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            Employee emp = context.Employees.Find(id);
            if (emp == null) return;

            if (MessageBox.Show("Delete employee: " + emp.FullName + "?",
                "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                context.Employees.Remove(emp);
                context.SaveChanges();
                LoadEmployees();
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            context = new RetailStoreDbContext();
            txtSearch.Text = "";
            LoadEmployees();
        }
    }
}