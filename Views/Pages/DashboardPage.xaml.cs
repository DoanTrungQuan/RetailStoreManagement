using System;
using System.Linq;
using System.Windows.Controls;
using RetailStore.Models;

namespace RetailStore.Views.Pages
{
    public partial class DashboardPage : Page
    {
        RetailStoreDbContext context = new RetailStoreDbContext();

        public DashboardPage()
        {
            InitializeComponent();
            LoadStats();
        }

        private void LoadStats()
        {
            DateTime today = DateTime.Today;

            decimal todayRevenue = context.Sales
                .Where(s => s.SaleDate >= today)
                .Sum(s => (decimal?)s.FinalAmount) ?? 0;
            lblTodayRevenue.Text = todayRevenue.ToString("N0") + " VND";

            int todayCount = context.Sales
                .Count(s => s.SaleDate >= today);
            lblTodayCount.Text = todayCount.ToString();

            int productCount = context.Products
                .Count(p => p.IsActive == true);
            lblProductCount.Text = productCount.ToString();

            int lowStockCount = context.Products
                .Count(p => p.IsActive == true && p.StockQuantity <= p.LowStockThreshold);
            lblLowStock.Text = lowStockCount.ToString();

            dgRecentSales.ItemsSource = context.Sales
                .OrderByDescending(s => s.SaleDate)
                .Take(10)
                .Select(s => new
                {
                    s.SaleId,
                    s.SaleDate,
                    s.FinalAmount,
                    s.PaymentMethod
                }).ToList();

            dgLowStock.ItemsSource = context.Products
                .Where(p => p.IsActive == true && p.StockQuantity <= p.LowStockThreshold)
                .Select(p => new
                {
                    p.ProductName,
                    p.StockQuantity,
                    p.LowStockThreshold
                }).ToList();
        }
    }
}