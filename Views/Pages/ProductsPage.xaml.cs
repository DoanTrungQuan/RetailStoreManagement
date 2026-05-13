using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RetailStore.Models;

namespace RetailStore.Views.Pages
{
    public partial class ProductsPage : Page
    {
        RetailStoreDbContext context = new RetailStoreDbContext();

        public ProductsPage()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void LoadProducts()
        {
            var products = context.Products
                .Where(p => p.IsActive == true)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.Barcode,
                    Category = p.Category,
                    Supplier = p.Supplier
                })
                .ToList();

            dgProducts.ItemsSource = products;
            lblStatus.Text = products.Count + " products loaded.";
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();

            var products = context.Products
                .Where(p => p.IsActive == true &&
                            (p.ProductName.ToLower().Contains(keyword) ||
                             p.Barcode.Contains(keyword)))
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.Barcode,
                    Category = p.Category,
                    Supplier = p.Supplier
                })
                .ToList();

            dgProducts.ItemsSource = products;
            lblStatus.Text = products.Count + " results found.";
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            ProductDialog dlg = new ProductDialog();
            dlg.ShowDialog();
            LoadProducts();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            Product product = context.Products.Find(id);
            if (product != null)
            {
                ProductDialog dlg = new ProductDialog(product);
                dlg.ShowDialog();

                context = new RetailStoreDbContext();
                LoadProducts();
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            Product product = context.Products.Find(id);
            if (product == null) return;

            MessageBoxResult result = MessageBox.Show(
                "Delete product: " + product.ProductName + "?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                product.IsActive = false; 
                context.SaveChanges();
                LoadProducts();
            }
        }

        private void btnLowStock_Click(object sender, RoutedEventArgs e)
        {
            var products = context.Products
                .Where(p => p.IsActive == true && p.StockQuantity <= p.LowStockThreshold)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.Price,
                    p.StockQuantity,
                    p.Barcode,
                    Category = p.Category,
                    Supplier = p.Supplier
                })
                .ToList();

            dgProducts.ItemsSource = products;
            lblStatus.Text =  products.Count + " low-stock products.";
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            context = new RetailStoreDbContext();
            txtSearch.Text = "";
            LoadProducts();
        }
    }
}