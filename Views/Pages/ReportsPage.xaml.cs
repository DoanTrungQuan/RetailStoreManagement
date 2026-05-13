using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using RetailStore.Models;

namespace RetailStore.Views.Pages
{
    public partial class ReportsPage : Page
    {
        RetailStoreDbContext context = new RetailStoreDbContext();

        public ReportsPage()
        {
            InitializeComponent();
            dpFrom.SelectedDate = DateTime.Today.AddDays(-7);
            dpTo.SelectedDate = DateTime.Today;
            LoadReport();
        }

        private void btnFilter_Click(object sender, RoutedEventArgs e)
        {
            LoadReport();
        }

        private void btnToday_Click(object sender, RoutedEventArgs e)
        {
            dpFrom.SelectedDate = DateTime.Today;
            dpTo.SelectedDate = DateTime.Today;
            LoadReport();
        }

        private void btnThisMonth_Click(object sender, RoutedEventArgs e)
        {
            dpFrom.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dpTo.SelectedDate = DateTime.Today;
            LoadReport();
        }

        private void LoadReport()
        {
            if (dpFrom.SelectedDate == null || dpTo.SelectedDate == null) return;

            DateTime from = dpFrom.SelectedDate.Value.Date;
            DateTime to = dpTo.SelectedDate.Value.Date.AddDays(1);

            var sales = context.Sales
                .Where(s => s.SaleDate >= from && s.SaleDate < to)
                .ToList();

            decimal totalRevenue = sales.Sum(s => s.FinalAmount ?? 0);
            int totalOrders = sales.Count;
            decimal avgOrder = totalOrders > 0 ? totalRevenue / totalOrders : 0;

            lblTotalRevenue.Text = totalRevenue.ToString("N0") + " VND";
            lblTotalOrders.Text = totalOrders.ToString();
            lblAvgOrder.Text = avgOrder.ToString("N0") + " VND";

            dgSales.ItemsSource = context.Sales
                .Where(s => s.SaleDate >= from && s.SaleDate < to)
                .OrderByDescending(s => s.SaleDate)
                .Select(s => new
                {
                    s.SaleId,
                    s.SaleDate,
                    s.TotalAmount,
                    s.DiscountAmount,
                    s.FinalAmount,
                    s.PaymentMethod
                }).ToList();

            dgBestSellers.ItemsSource = context.SaleDetails
                .Where(d => d.Sale.SaleDate >= from && d.Sale.SaleDate < to)
                .GroupBy(d => d.Product.ProductName)
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalQty = g.Sum(d => d.Quantity),
                    TotalRevenue = g.Sum(d => d.UnitPrice * d.Quantity)
                })
                .OrderByDescending(x => x.TotalQty)
                .Take(10)
                .ToList();
        }
    }
}