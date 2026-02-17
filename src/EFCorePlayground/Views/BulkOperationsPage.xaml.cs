using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using EFCorePlayground.Services;
using System;

namespace EFCorePlayground.Views;

public sealed partial class BulkOperationsPage : Page
{
    private EFCoreService? _efCoreService;
    private MetricsService? _metricsService;

    public BulkOperationsPage()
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

    private async void BulkInsertCustomers_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;

        var count = (int)BulkCountNumberBox.Value;
        ProgressBar.Visibility = Visibility.Visible;
        StatusText.Text = $"Bulk inserting {count} customers...";

        try
        {
            var result = await _efCoreService.BulkInsertCustomersAsync(count);
            UpdateMetrics();
            StatusText.Text = result.Message;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
        finally
        {
            ProgressBar.Visibility = Visibility.Collapsed;
        }
    }

    private async void BulkInsertProducts_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;

        var count = (int)BulkCountNumberBox.Value;
        ProgressBar.Visibility = Visibility.Visible;
        StatusText.Text = $"Bulk inserting {count} products...";

        try
        {
            var result = await _efCoreService.BulkInsertProductsAsync(count);
            UpdateMetrics();
            StatusText.Text = result.Message;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
        finally
        {
            ProgressBar.Visibility = Visibility.Collapsed;
        }
    }

    private async void BulkDeleteInactive_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;

        ProgressBar.Visibility = Visibility.Visible;
        StatusText.Text = "Deleting inactive customers...";

        try
        {
            var result = await _efCoreService.BulkDeleteInactiveCustomersAsync();
            UpdateMetrics();
            StatusText.Text = result.Message;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
        finally
        {
            ProgressBar.Visibility = Visibility.Collapsed;
        }
    }

    private void UpdateMetrics()
    {
        if (_metricsService == null) return;

        var lastMetric = _metricsService.GetLastMetric();
        if (lastMetric != null)
        {
            ExecutionTimeText.Text = $"{lastMetric.ExecutionTimeMs}ms ({lastMetric.ExecutionTimeMs / 1000.0:F2}s)";
            RecordsText.Text = $"{lastMetric.RecordsAffected:N0}";
            MemoryText.Text = $"{lastMetric.MemoryUsedBytes / 1024:N0} KB";
            
            if (lastMetric.ExecutionTimeMs > 0)
            {
                var throughput = lastMetric.RecordsAffected / (lastMetric.ExecutionTimeMs / 1000.0);
                ThroughputText.Text = $"{throughput:N0} rec/s";
            }
        }
    }
}
