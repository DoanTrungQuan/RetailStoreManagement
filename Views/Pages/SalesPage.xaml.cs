using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using RetailStore.Helpers;
using RetailStore.Models;

namespace RetailStore.Views.Pages
{
    public partial class SalesPage : Page
    {
        RetailStoreDbContext context = new RetailStoreDbContext();
        List<CartItem> cartItems = new List<CartItem>();

        public SalesPage()
        {
            InitializeComponent();
            RefreshCart();
        }

        private void txtBarcode_TextChanged(object sender, TextChangedEventArgs e)
        {
            string keyword = txtBarcode.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(keyword))
            {
                lstSuggestions.Visibility = Visibility.Collapsed;
                return;
            }

            var products = context.Products
                .Where(p =>
                    p.IsActive == true &&
                    (
                        p.ProductName.ToLower().Contains(keyword) ||
                        p.Barcode.Contains(keyword) ||
                        p.ProductId.ToString().Contains(keyword)
                    ))
                .Take(10)
                .ToList();

            lstSuggestions.ItemsSource = products;
            lstSuggestions.Visibility = products.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        private void lstSuggestions_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Product selected = lstSuggestions.SelectedItem as Product;
            if (selected == null) return;

            lstSuggestions.Visibility = Visibility.Collapsed;
            txtBarcode.Text = "";
            AddProductToCart(selected);
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                AddToCart();
            }
        }

        private void btnAddToCart_Click(object sender, RoutedEventArgs e)
        {
            AddToCart();
        }

        private void AddToCart()
        {
            string keyword = txtBarcode.Text.Trim();
            if (string.IsNullOrWhiteSpace(keyword)) return;

            Product product = context.Products
                .FirstOrDefault(p =>
                    p.IsActive == true &&
                    (
                        p.ProductName.ToLower().Contains(keyword.ToLower()) ||
                        p.Barcode == keyword ||
                        p.ProductId.ToString() == keyword
                    ));

            if (product == null)
            {
                MessageBox.Show("Product not found.", "Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            AddProductToCart(product);
        }

        private void AddProductToCart(Product product)
        {
            if (product.StockQuantity <= 0)
            {
                MessageBox.Show("Product is out of stock.", "Out of Stock", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            CartItem existing = cartItems.FirstOrDefault(c => c.ProductId == product.ProductId);

            if (existing != null)
            {
                if (existing.Quantity >= product.StockQuantity)
                {
                    MessageBox.Show("Only " + product.StockQuantity + " left.", "Stock Limit", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                existing.Quantity++;
            }
            else
            {
                cartItems.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    UnitPrice = product.Price,
                    Quantity = 1
                });
            }

            RefreshCart();
        }

        private void RefreshCart()
        {
            foreach (var item in cartItems)
            {
                if (item.Quantity < 1) item.Quantity = 1;
            }

            dgCart.ItemsSource = null;
            dgCart.ItemsSource = cartItems;
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            decimal total = cartItems.Sum(c => c.Subtotal);
            lblTotal.Text = total.ToString("N0") + " VND";
            lblFinal.Text = total.ToString("N0") + " VND";
        }

        private void dgCart_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            if (e.Column.DisplayIndex != 2) return;

            TextBox tb = e.EditingElement as TextBox;
            if (tb == null) return;

            if (!int.TryParse(tb.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Quantity must be greater than 0.");
                tb.Text = "1";
                qty = 1;
            }

            CartItem item = e.Row.Item as CartItem;
            if (item == null) return;

            Product product = context.Products.Find(item.ProductId);
            if (product != null && qty > product.StockQuantity)
            {
                MessageBox.Show("Only " + product.StockQuantity + " items left in stock.");
                qty = (int)product.StockQuantity;
            }

            item.Quantity = qty;
            RefreshCart();
        }

        private void btnRemoveItem_Click(object sender, RoutedEventArgs e)
        {
            int productId = (int)((Button)sender).Tag;
            CartItem item = cartItems.FirstOrDefault(c => c.ProductId == productId);

            if (item != null)
            {
                cartItems.Remove(item);
                RefreshCart();
            }
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            cartItems.Clear();
            RefreshCart();
        }

        private void btnCheckout_Click(object sender, RoutedEventArgs e)
        {
            if (cartItems.Count == 0)
            {
                MessageBox.Show("Cart is empty.", "Empty Cart", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal total = cartItems.Sum(c => c.Subtotal);
            foreach (CartItem item in cartItems)
            {
                Product p = context.Products.Find(item.ProductId);
                if (p == null)
                {
                    MessageBox.Show("Product no longer exists.");
                    return;
                }
                if (item.Quantity > p.StockQuantity)
                {
                    MessageBox.Show(p.ProductName + " only has " + p.StockQuantity + " items left.");
                    return;
                }
            }

            Sale sale = new Sale
            {
                UserId = SessionHelper.CurrentUser.UserId,
                SaleDate = System.DateTime.Now,
                TotalAmount = total,
                DiscountAmount = 0,
                FinalAmount = total,
                PaymentMethod = ((ComboBoxItem)cbPayment.SelectedItem).Content.ToString()
            };

            context.Sales.Add(sale);
            context.SaveChanges();

            foreach (CartItem item in cartItems)
            {
                context.SaleDetails.Add(new SaleDetail
                {
                    SaleId = sale.SaleId,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice
                });

                Product product = context.Products.Find(item.ProductId);
                if (product != null)
                {
                    product.StockQuantity -= item.Quantity;
                }
            }

            context.SaveChanges();

            MessageBox.Show(
                "Sale completed!\n\n" +
                "Sale ID: #" + sale.SaleId + "\n" +
                "Total: " + total.ToString("N0") + " VND",
                "Checkout Complete",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            cartItems.Clear();
            context = new RetailStoreDbContext();
            RefreshCart();
        }
    }
}