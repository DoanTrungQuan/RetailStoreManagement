using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RetailStore.Models;

namespace RetailStore.Views.Pages
{
    public partial class SuppliersPage : Page
    {
        RetailStoreDbContext context = new RetailStoreDbContext();

        public SuppliersPage()
        {
            InitializeComponent();
            LoadSuppliers();
        }

        private void LoadSuppliers()
        {
            dgSuppliers.ItemsSource = context.Suppliers.ToList();
            lblStatus.Text = context.Suppliers.Count() + " suppliers.";
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            dgSuppliers.ItemsSource = context.Suppliers
                .Where(s => s.SupplierName.ToLower().Contains(keyword) ||
                            s.Phone.Contains(keyword))
                .ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            SupplierDialog dlg = new SupplierDialog();
            dlg.ShowDialog();
            context = new RetailStoreDbContext();
            LoadSuppliers();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            Supplier supplier = context.Suppliers.Find(id);
            if (supplier != null)
            {
                SupplierDialog dlg = new SupplierDialog(supplier);
                dlg.ShowDialog();
                context = new RetailStoreDbContext();
                LoadSuppliers();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            Supplier supplier = context.Suppliers.Find(id);
            if (supplier == null) return;

            bool hasProducts = context.Products
                .Any(p => p.SupplierId == id && p.IsActive == true);
            if (hasProducts)
            {
                MessageBox.Show("Cannot delete: this supplier has active products linked.",
                    "Cannot Delete", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Delete supplier: " + supplier.SupplierName + "?",
                "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                context.Suppliers.Remove(supplier);
                context.SaveChanges();
                LoadSuppliers();
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            context = new RetailStoreDbContext();
            txtSearch.Text = "";
            LoadSuppliers();
        }
    }
}