using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RetailStore.Models;

namespace RetailStore.Views.Pages
{
    public partial class InventoryPage : Page
    {
        RetailStoreDbContext context = new RetailStoreDbContext();

        public InventoryPage()
        {
            InitializeComponent();

            cbProduct.ItemsSource = context.Products
                .Where(p => p.IsActive == true)
                .ToList();

            cbSupplier.ItemsSource = context.Suppliers.ToList();

            LoadProducts();
            LoadImportHistory();
        }

        private void LoadProducts()
        {
            dgProducts.ItemsSource = context.Products
                .Where(p => p.IsActive == true)
                .Select(p => new
                {
                    p.ProductName,
                    p.StockQuantity,
                    p.LowStockThreshold,
                    Status = p.StockQuantity <= p.LowStockThreshold
                        ? "⚠ Low"
                        : "OK"
                })
                .ToList();
        }

        private void LoadImportHistory()
        {
            dgHistory.ItemsSource = context.InventoryImports
                .OrderByDescending(i => i.ImportDate)
                .Select(i => new
                {
                    i.ImportId,
                    ProductName = i.Product.ProductName,
                    SupplierName = i.Supplier.SupplierName,
                    i.Quantity,
                    i.UnitPrice,
                    TotalPrice = i.Quantity * i.UnitPrice,
                    i.ImportDate,
                    i.Note
                })
                .ToList();
        }

        private void btnImport_Click(object sender, RoutedEventArgs e)
        {
            if (cbProduct.SelectedValue == null)
            {
                MessageBox.Show("Please select a product.");
                return;
            }

            if (cbSupplier.SelectedValue == null)
            {
                MessageBox.Show("Please select a supplier.");
                return;
            }

            if (!int.TryParse(txtQty.Text, out int qty))
            {
                MessageBox.Show("Quantity must be a number.");
                return;
            }

            if (qty <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal unitPrice))
            {
                MessageBox.Show("Price must be a number.");
                return;
            }

            if (unitPrice < 0)
            {
                MessageBox.Show("Price cannot be negative.");
                return;
            }

            int productId = (int)cbProduct.SelectedValue;
            int supplierId = (int)cbSupplier.SelectedValue;

            Product product = context.Products.Find(productId);

            if (product == null)
                return;

            int stockBefore = product.StockQuantity ?? 0;

            product.StockQuantity = stockBefore + qty;

            InventoryImport import = new InventoryImport
            {
                ProductId = productId,
                SupplierId = supplierId,
                Quantity = qty,
                UnitPrice = unitPrice,
                ImportDate = DateTime.Now,
                Note = txtNote.Text.Trim()
            };

            context.InventoryImports.Add(import);

            context.SaveChanges();

            decimal totalPrice = qty * unitPrice;

            MessageBox.Show(
                "Import successful!\n\n" +
                "Product: " + product.ProductName + "\n" +
                "Quantity: +" + qty + "\n" +
                "Unit Price: " + unitPrice.ToString("N0") + " VND\n" +
                "Total: " + totalPrice.ToString("N0") + " VND\n" +
                "Stock: " + stockBefore + " → " + product.StockQuantity,
                "Success");

            context = new RetailStoreDbContext();

            cbProduct.ItemsSource = context.Products
                .Where(p => p.IsActive == true)
                .ToList();

            cbSupplier.ItemsSource = context.Suppliers.ToList();

            cbProduct.SelectedIndex = -1;
            cbSupplier.SelectedIndex = -1;

            txtQty.Text = "1";
            txtPrice.Text = "0";
            txtNote.Text = "";

            LoadProducts();
            LoadImportHistory();
        }
    }
}