using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using EFCorePlayground.Services;
using System;

namespace EFCorePlayground.Views;

public sealed partial class PerformancePage : Page
{
    private EFCoreService? _efCoreService;
    private MetricsService? _metricsService;
    private long _trackingTime;
    private long _noTrackingTime;
    private long _trackingMemory;
    private long _noTrackingMemory;

    public PerformancePage()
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

    private async void WithTracking_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;
        try
        {
            var (customers, time) = await _efCoreService.GetAllCustomersAsync();
            _trackingTime = time;
            var lastMetric = _metricsService?.GetLastMetric();
            _trackingMemory = lastMetric?.MemoryUsedBytes ?? 0;
            TrackingTimeText.Text = $"Time: {_trackingTime}ms";
            TrackingMemoryText.Text = $"Memory: {_trackingMemory / 1024:N0} KB";
            StatusText.Text = $"Loaded {customers.Count} customers with tracking in {time}ms";
        }
        catch (Exception ex) { StatusText.Text = $"Error: {ex.Message}"; }
    }

    private async void NoTracking_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;
        try
        {
            var (customers, time) = await _efCoreService.GetCustomersNoTrackingAsync();
            _noTrackingTime = time;
            var lastMetric = _metricsService?.GetLastMetric();
            _noTrackingMemory = lastMetric?.MemoryUsedBytes ?? 0;
            NoTrackingTimeText.Text = $"Time: {_noTrackingTime}ms";
            NoTrackingMemoryText.Text = $"Memory: {_noTrackingMemory / 1024:N0} KB";
            StatusText.Text = $"Loaded {customers.Count} customers with no tracking in {time}ms";
        }
        catch (Exception ex) { StatusText.Text = $"Error: {ex.Message}"; }
    }

    private async void CompareBoth_Click(object sender, RoutedEventArgs e)
    {
        if (_efCoreService == null) return;
        try
        {
            var (customers1, time1) = await _efCoreService.GetAllCustomersAsync();
            _trackingTime = time1;
            var metric1 = _metricsService?.GetLastMetric();
            _trackingMemory = metric1?.MemoryUsedBytes ?? 0;
            
            var (customers2, time2) = await _efCoreService.GetCustomersNoTrackingAsync();
            _noTrackingTime = time2;
            var metric2 = _metricsService?.GetLastMetric();
            _noTrackingMemory = metric2?.MemoryUsedBytes ?? 0;

            TrackingTimeText.Text = $"Time: {_trackingTime}ms";
            TrackingMemoryText.Text = $"Memory: {_trackingMemory / 1024:N0} KB";
            NoTrackingTimeText.Text = $"Time: {_noTrackingTime}ms";
            NoTrackingMemoryText.Text = $"Memory: {_noTrackingMemory / 1024:N0} KB";

            var timeDiff = ((double)_trackingTime / _noTrackingTime);
            ComparisonText.Text = $"No Tracking is {timeDiff:F2}x faster!";
            StatusText.Text = "Comparison completed successfully";
        }
        catch (Exception ex) { StatusText.Text = $"Error: {ex.Message}"; }
    }
}
