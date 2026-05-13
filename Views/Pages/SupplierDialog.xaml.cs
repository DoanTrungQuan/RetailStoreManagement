using System.Linq;
using System.Windows;
using RetailStore.Helpers;
using RetailStore.Models;

namespace RetailStore.Views.Pages
{
    public partial class SupplierDialog : Window
    {
        RetailStoreDbContext context = new RetailStoreDbContext();
        private Supplier _supplier;
        private bool _isEdit = false;

        public SupplierDialog()
        {
            InitializeComponent();
            _supplier = new Supplier();
            _isEdit = false;
            lblTitle.Text = "Add Supplier";
        }

        public SupplierDialog(Supplier supplier)
        {
            InitializeComponent();
            _supplier = supplier;
            _isEdit = true;
            lblTitle.Text = "Edit Supplier";
            FillForm();
        }

        private void FillForm()
        {
            txtName.Text = _supplier.SupplierName;
            txtPhone.Text = _supplier.Phone;
            txtEmail.Text = _supplier.Email;
            txtAddress.Text = _supplier.Address;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { MessageBox.Show("Supplier name is required.", "Validation"); return; }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            { MessageBox.Show("Phone number is required.", "Validation"); return; }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            { MessageBox.Show("Email is required.", "Validation"); return; }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            { MessageBox.Show("Address is required.", "Validation"); return; }

            if (!ValidationHelper.IsValidPhone(txtPhone.Text.Trim()))
            { MessageBox.Show("Phone number must be exactly 10 digits.", "Validation"); return; }

            if (!ValidationHelper.IsValidEmail(txtEmail.Text.Trim()))
            { MessageBox.Show("Email must be a valid format (e.g. example@gmail.com).", "Validation"); return; }

            bool nameDuplicate = context.Suppliers.Any(s =>
                s.SupplierName.ToLower() == txtName.Text.Trim().ToLower() &&
                s.SupplierId != _supplier.SupplierId);

            if (nameDuplicate)
            { MessageBox.Show("A supplier with this name already exists.", "Duplicate"); return; }

            bool phoneDuplicate = context.Suppliers.Any(s =>
                s.Phone == txtPhone.Text.Trim() &&
                s.SupplierId != _supplier.SupplierId);

            if (phoneDuplicate)
            { MessageBox.Show("A supplier with this phone number already exists.", "Duplicate"); return; }

            bool emailDuplicate = context.Suppliers.Any(s =>
                s.Email.ToLower() == txtEmail.Text.Trim().ToLower() &&
                s.SupplierId != _supplier.SupplierId);

            if (emailDuplicate)
            { MessageBox.Show("A supplier with this email already exists.", "Duplicate"); return; }

            _supplier.SupplierName = txtName.Text.Trim();
            _supplier.Phone = txtPhone.Text.Trim();
            _supplier.Email = txtEmail.Text.Trim();
            _supplier.Address = txtAddress.Text.Trim();

            if (_isEdit)
                context.Suppliers.Update(_supplier);
            else
                context.Suppliers.Add(_supplier);

            context.SaveChanges();
            MessageBox.Show("Supplier saved successfully!");
            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}