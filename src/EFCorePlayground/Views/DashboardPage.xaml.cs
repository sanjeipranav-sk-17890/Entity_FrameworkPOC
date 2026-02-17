using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using EFCorePlayground.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EFCorePlayground.Views;

public sealed partial class DashboardPage : Page
{
    private EFCoreService? _efCoreService;
    private MetricsService? _metricsService;

    public DashboardPage()
    {
        this.InitializeComponent();
        LoadFeatures();
    }

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        base.OnNavigatedTo(e);
        
        if (e.Parameter is object[] parameters && parameters.Length >= 2)
        {
            _efCoreService = parameters[0] as EFCoreService;
            _metricsService = parameters[1] as MetricsService;
        }

        _ = LoadStatsAsync();
    }

    private void LoadFeatures()
    {
        var features = new List<FeatureItem>
        {
            new FeatureItem 
            { 
                Title = "Basic CRUD Operations",
                Description = "Create, Read, Update, and Delete operations with real-time metrics tracking"
            },
            new FeatureItem 
            { 
                Title = "Advanced Queries",
                Description = "Complex LINQ queries, joins, filtering, and projections with performance monitoring"
            },
            new FeatureItem 
            { 
                Title = "Relationship Mapping",
                Description = "One-to-One, One-to-Many, and Many-to-Many relationships demonstration"
            },
            new FeatureItem 
            { 
                Title = "Bulk Operations",
                Description = "High-performance bulk insert, update, and delete operations with throughput metrics"
            },
            new FeatureItem 
            { 
                Title = "Transaction Management",
                Description = "ACID transactions, rollback scenarios, and concurrency control"
            },
            new FeatureItem 
            { 
                Title = "Performance Optimization",
                Description = "AsNoTracking, compiled queries, and connection pooling demonstrations"
            },
            new FeatureItem 
            { 
                Title = "Raw SQL Queries",
                Description = "Execute raw SQL commands and stored procedures with EF Core"
            },
            new FeatureItem 
            { 
                Title = "Real-time Metrics",
                Description = "Execution time, memory usage, and records affected for every operation"
            },
            new FeatureItem 
            { 
                Title = "Heavy Workload Testing",
                Description = "Simulate enterprise-level operations with thousands of records"
            },
            new FeatureItem 
            { 
                Title = "AOT Compilation Support",
                Description = "Native AOT compilation ready for improved startup time and reduced memory"
            }
        };

        FeaturesRepeater.ItemsSource = features;
    }

    private async Task LoadStatsAsync()
    {
        if (_efCoreService == null) return;

        try
        {
            var (customerCount, _) = await _efCoreService.GetCustomerCountAsync();
            CustomerCountText.Text = customerCount.ToString("N0");

            // Get product count
            var dbContext = new Data.AppDbContext();
            var productCount = await dbContext.Products.CountAsync();
            ProductCountText.Text = productCount.ToString("N0");

            var orderCount = await dbContext.Orders.CountAsync();
            OrderCountText.Text = orderCount.ToString("N0");

            if (_metricsService != null)
            {
                OperationCountText.Text = _metricsService.Metrics.Count.ToString("N0");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading stats: {ex.Message}");
        }
    }

    private async void RefreshStats_Click(object sender, RoutedEventArgs e)
    {
        await LoadStatsAsync();
    }

    private async void QuickTest_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;

        try
        {
            var customer = new Models.Customer
            {
                Name = "Quick Test Customer",
                Email = $"test{DateTime.Now.Ticks}@example.com",
                Phone = "555-TEST",
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            var result = await _efCoreService.CreateCustomerAsync(customer);
            
            var dialog = new ContentDialog
            {
                Title = "Quick Test Result",
                Content = $"{result.Message}\nExecution Time: {result.ExecutionTimeMs}ms",
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };

            await dialog.ShowAsync();
            await LoadStatsAsync();
        }
        catch (Exception ex)
        {
            var dialog = new ContentDialog
            {
                Title = "Error",
                Content = ex.Message,
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot
            };
            await dialog.ShowAsync();
        }
    }

    private void ViewMetrics_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(MetricsPage), new object[] { _efCoreService!, _metricsService! });
    }

    private class FeatureItem
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
