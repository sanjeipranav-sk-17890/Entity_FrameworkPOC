using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using EFCorePlayground.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EFCorePlayground.Views;

public sealed partial class QueriesPage : Page
{
    private EFCoreService? _efCoreService;
    private MetricsService? _metricsService;

    public QueriesPage()
    {
        this.InitializeComponent();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        if (e.Parameter is object[] parameters && parameters.Length >= 2)
        {
            _efCoreService = parameters[0] as EFCoreService;
            _metricsService = parameters[1] as MetricsService;
        }
    }

    private async void GetCustomersWithAddresses_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;
        try
        {
            var (customers, time) = await _efCoreService.GetAllCustomersAsync();
            var results = customers.Select(c => $"{c.Name} - {c.Address?.City ?? "No Address"}").ToList();
            ResultsListView.ItemsSource = results;
            StatusText.Text = $"Loaded {customers.Count} customers with addresses";
            UpdateMetrics();
        }
        catch (Exception ex) { StatusText.Text = $"Error: {ex.Message}"; }
    }

    private async void GetProductsWithCategories_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;
        try
        {
            var (products, time) = await _efCoreService.GetProductsWithCategoriesAsync();
            var results = products.Select(p => $"{p.Name} - {string.Join(", ", p.ProductCategories.Select(pc => pc.Category.Name))}").ToList();
            ResultsListView.ItemsSource = results;
            StatusText.Text = $"Loaded {products.Count} products with categories";
            UpdateMetrics();
        }
        catch (Exception ex) { StatusText.Text = $"Error: {ex.Message}"; }
    }

    private async void GetOrdersWithItems_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;
        try
        {
            var (orders, time) = await _efCoreService.GetOrdersWithDetailsAsync();
            var results = orders.Select(o => $"Order {o.OrderNumber} - {o.Customer.Name} - {o.OrderItems.Count} items - ${o.TotalAmount}").ToList();
            ResultsListView.ItemsSource = results;
            StatusText.Text = $"Loaded {orders.Count} orders with details";
            UpdateMetrics();
        }
        catch (Exception ex) { StatusText.Text = $"Error: {ex.Message}"; }
    }

    private async void ExecuteTransaction_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;
        try
        {
            var result = await _efCoreService.ExecuteTransactionAsync();
            StatusText.Text = result.Message;
            ResultsListView.ItemsSource = new List<string> { result.Message };
            UpdateMetrics();
        }
        catch (Exception ex) { StatusText.Text = $"Error: {ex.Message}"; }
    }

    private async void RawSqlQuery_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;
        try
        {
            var (results, time) = await _efCoreService.ExecuteRawSqlQueryAsync();
            StatusText.Text = $"Executed raw SQL query in {time}ms";
            ResultsListView.ItemsSource = results.Select(r => r.ToString()).ToList();
            UpdateMetrics();
        }
        catch (Exception ex) { StatusText.Text = $"Error: {ex.Message}"; }
    }

    private void UpdateMetrics()
    {
        if (_metricsService == null) return;
        var lastMetric = _metricsService.GetLastMetric();
        if (lastMetric != null)
        {
            MetricsText.Text = $"Execution Time: {lastMetric.ExecutionTimeMs}ms | Records: {lastMetric.RecordsAffected} | Memory: {lastMetric.MemoryUsedBytes / 1024:N0} KB";
        }
    }
}
