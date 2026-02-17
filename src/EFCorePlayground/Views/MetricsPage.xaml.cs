using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using EFCorePlayground.Services;
using System;
using System.Linq;

namespace EFCorePlayground.Views;

public sealed partial class MetricsPage : Page
{
    private EFCoreService? _efCoreService;
    private MetricsService? _metricsService;

    public MetricsPage()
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
            if (_metricsService != null)
            {
                _metricsService.MetricRecorded += OnMetricRecorded;
            }
        }
        UpdateMetrics();
    }

    private void OnMetricRecorded(object? sender, OperationMetrics metric)
    {
        DispatcherQueue.TryEnqueue(() => UpdateMetrics());
    }

    private void UpdateMetrics()
    {
        if (_metricsService == null) return;

        var metrics = _metricsService.Metrics.ToList();
        MetricsListView.ItemsSource = metrics;
        
        TotalOpsText.Text = metrics.Count.ToString("N0");
        
        if (metrics.Any())
        {
            var avgTime = metrics.Average(m => m.ExecutionTimeMs);
            AvgTimeText.Text = $"{avgTime:F2} ms";
            
            var totalRecords = metrics.Sum(m => m.RecordsAffected);
            TotalRecordsText.Text = totalRecords.ToString("N0");
        }
    }

    private void ClearMetrics_Click(object sender, RoutedEventArgs e)
    {
        _metricsService?.ClearMetrics();
        UpdateMetrics();
    }

    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        UpdateMetrics();
    }
}
