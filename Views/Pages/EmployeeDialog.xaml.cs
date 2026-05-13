using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RetailStore.Helpers;
using RetailStore.Models;

namespace RetailStore.Views.Pages
{
    public partial class EmployeeDialog : Window
    {
        RetailStoreDbContext context = new RetailStoreDbContext();
        private Employee _employee;
        private bool _isEdit = false;

        public EmployeeDialog()
        {
            InitializeComponent();
            _employee = new Employee();
            _isEdit = false;
            lblTitle.Text = "Add Employee";
            dpHiredAt.SelectedDate = DateTime.Today;
        }

        public EmployeeDialog(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            _isEdit = true;
            lblTitle.Text = "Edit Employee";

            lblPassword.Visibility = Visibility.Collapsed;
            pwdPassword.Visibility = Visibility.Collapsed;

            FillForm();
        }

        private void FillForm()
        {
            txtFullName.Text = _employee.FullName;
            txtPhone.Text = _employee.Phone;
            txtEmail.Text = _employee.Email;
            dpHiredAt.SelectedDate = _employee.HiredAt ?? DateTime.Today;

            var user = context.Users.FirstOrDefault(u => u.FullName == _employee.FullName);
            if (user != null) txtUsername.Text = user.Username;

            foreach (ComboBoxItem item in cbRole.Items)
            {
                if (item.Content.ToString() == _employee.Role)
                {
                    cbRole.SelectedItem = item;
                    break;
                }
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            { MessageBox.Show("Full name is required.", "Validation"); return; }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            { MessageBox.Show("Phone number is required.", "Validation"); return; }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            { MessageBox.Show("Email is required.", "Validation"); return; }

            if (dpHiredAt.SelectedDate == null)
            { MessageBox.Show("Hired date is required.", "Validation"); return; }

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            { MessageBox.Show("Username is required.", "Validation"); return; }

            if (!_isEdit && string.IsNullOrWhiteSpace(pwdPassword.Password))
            { MessageBox.Show("Password is required.", "Validation"); return; }

            if (!ValidationHelper.IsValidPhone(txtPhone.Text.Trim()))
            { MessageBox.Show("Phone must be exactly 10 digits.", "Validation"); return; }

            if (!ValidationHelper.IsValidEmail(txtEmail.Text.Trim()))
            { MessageBox.Show("Email must be a valid format (e.g. example@gmail.com).", "Validation"); return; }

            if (!_isEdit && pwdPassword.Password.Length < 6)
            { MessageBox.Show("Password must be at least 6 characters.", "Validation"); return; }

            string role = ((ComboBoxItem)cbRole.SelectedItem).Content.ToString();

            bool phoneDuplicate = context.Employees.Any(emp =>
                emp.Phone == txtPhone.Text.Trim() &&
                emp.EmployeeId != _employee.EmployeeId);
            if (phoneDuplicate)
            { MessageBox.Show("An employee with this phone number already exists.", "Duplicate"); return; }

            bool emailDuplicate = context.Employees.Any(emp =>
                emp.Email.ToLower() == txtEmail.Text.Trim().ToLower() &&
                emp.EmployeeId != _employee.EmployeeId);
            if (emailDuplicate)
            { MessageBox.Show("An employee with this email already exists.", "Duplicate"); return; }

            bool usernameDuplicate = context.Users.Any(u =>
                u.Username.ToLower() == txtUsername.Text.Trim().ToLower() &&
                (_isEdit == false || u.Username != txtUsername.Text.Trim()));
            if (usernameDuplicate)
            { MessageBox.Show("This username is already taken.", "Duplicate"); return; }

            _employee.FullName = txtFullName.Text.Trim();
            _employee.Phone = txtPhone.Text.Trim();
            _employee.Email = txtEmail.Text.Trim();
            _employee.Role = role;
            _employee.HiredAt = dpHiredAt.SelectedDate;

            if (_isEdit)
            {
                context.Employees.Update(_employee);
            }
            else
            {
                context.Employees.Add(_employee);
            }

            if (!_isEdit)
            {
                User newUser = new User
                {
                    Username = txtUsername.Text.Trim(),
                    PasswordHash = PasswordHelper.Hash(pwdPassword.Password),
                    Role = role,
                    FullName = txtFullName.Text.Trim(),
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };
                context.Users.Add(newUser);
            }
            else
            {
                var linkedUser = context.Users.FirstOrDefault(u =>
                    u.Username == txtUsername.Text.Trim());
                if (linkedUser != null)
                {
                    linkedUser.Role = role;
                    linkedUser.FullName = txtFullName.Text.Trim();
                    context.Users.Update(linkedUser);
                }
            }

            context.SaveChanges();
            MessageBox.Show("Employee saved and login account created successfully!\n\n" +
                            "Username: " + txtUsername.Text.Trim() + "\n" +
                            "Role: " + role + "\n\n" +
                            "They can now log in with these credentials.");
            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}