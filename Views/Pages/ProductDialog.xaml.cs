using System.Linq;
using System.Windows;
using RetailStore.Models;

namespace RetailStore.Views.Pages
{
    public partial class ProductDialog : Window
    {
        RetailStoreDbContext context = new RetailStoreDbContext();
        private Product _product;
        private bool _isEdit = false;

        public ProductDialog()
        {
            InitializeComponent();
            _product = new Product();
            _isEdit = false;
            lblTitle.Text = "Add Product";
            LoadComboBoxes();
        }

        public ProductDialog(Product product)
        {
            InitializeComponent();
            _product = product;
            _isEdit = true;
            lblTitle.Text = "Edit Product";
            LoadComboBoxes();
            FillForm();
        }

        private void LoadComboBoxes()
        {
            cbCategory.ItemsSource = context.Categories.ToList();
            cbSupplier.ItemsSource = context.Suppliers.ToList();
        }

        private void FillForm()
        {
            txtName.Text = _product.ProductName;
            txtPrice.Text = _product.Price.ToString();
            txtStock.Text = _product.StockQuantity.ToString();
            txtBarcode.Text = _product.Barcode;
            cbCategory.SelectedValue = _product.CategoryId;
            cbSupplier.SelectedValue = _product.SupplierId;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { MessageBox.Show("Product name is required.", "Validation"); return; }

            if (cbCategory.SelectedValue == null)
            { MessageBox.Show("Please select a category.", "Validation"); return; }

            if (cbSupplier.SelectedValue == null)
            { MessageBox.Show("Please select a supplier.", "Validation"); return; }

            if (string.IsNullOrWhiteSpace(txtPrice.Text))
            { MessageBox.Show("Price is required.", "Validation"); return; }

            if (string.IsNullOrWhiteSpace(txtStock.Text))
            { MessageBox.Show("Stock quantity is required.", "Validation"); return; }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            { MessageBox.Show("Price must be a valid number.", "Validation"); return; }

            if (!int.TryParse(txtStock.Text, out int stock))
            { MessageBox.Show("Stock quantity must be a whole number.", "Validation"); return; }

            if (price <= 0)
            { MessageBox.Show("Price must be greater than 0.", "Validation"); return; }

            if (stock < 0)
            { MessageBox.Show("Stock quantity cannot be negative.", "Validation"); return; }

            string nameInput = txtName.Text.Trim().ToLower();
            bool isDuplicate = context.Products.Any(p =>
                p.ProductName.ToLower() == nameInput &&
                p.IsActive == true &&
                p.ProductId != _product.ProductId);

            if (isDuplicate)
            { MessageBox.Show("A product with this name already exists.", "Duplicate"); return; }

            _product.ProductName = txtName.Text.Trim();
            _product.CategoryId = (int)cbCategory.SelectedValue;
            _product.SupplierId = (int)cbSupplier.SelectedValue;
            _product.Price = price;
            _product.StockQuantity = stock;
            _product.Barcode = txtBarcode.Text.Trim();
            _product.IsActive = true;

            if (_isEdit)
            {
                Product productInDb = context.Products
                    .FirstOrDefault(p => p.ProductId == _product.ProductId);

                if (productInDb != null)
                {
                    productInDb.ProductName = txtName.Text.Trim();
                    productInDb.CategoryId = (int)cbCategory.SelectedValue;
                    productInDb.SupplierId = (int)cbSupplier.SelectedValue;
                    productInDb.Price = price;
                    productInDb.StockQuantity = stock;
                    productInDb.Barcode = txtBarcode.Text.Trim();
                }
            }
            else
            {
                _product.ProductName = txtName.Text.Trim();
                _product.CategoryId = (int)cbCategory.SelectedValue;
                _product.SupplierId = (int)cbSupplier.SelectedValue;
                _product.Price = price;
                _product.StockQuantity = stock;
                _product.Barcode = txtBarcode.Text.Trim();
                _product.IsActive = true;

                context.Products.Add(_product);
            }

            context.SaveChanges();
            MessageBox.Show("Product saved successfully!");
            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}