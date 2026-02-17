using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EFCorePlayground.Services;
using System.Collections.ObjectModel;

namespace EFCorePlayground.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly MetricsService _metricsService;

    [ObservableProperty]
    private string _currentView = "Dashboard";

    [ObservableProperty]
    private ObservableCollection<OperationMetrics> _recentMetrics = new();

    [ObservableProperty]
    private string _statusMessage = "Ready";

    [ObservableProperty]
    private long _totalMemoryUsedMB = 0;

    [ObservableProperty]
    private int _totalOperations = 0;

    public MainViewModel(MetricsService metricsService)
    {
        _metricsService = metricsService;
        _metricsService.MetricRecorded += OnMetricRecorded;
        
        UpdateSystemMetrics();
    }

    private void OnMetricRecorded(object? sender, OperationMetrics metric)
    {
        RecentMetrics.Insert(0, metric);
        
        // Keep only last 50 metrics
        while (RecentMetrics.Count > 50)
        {
            RecentMetrics.RemoveAt(RecentMetrics.Count - 1);
        }

        TotalOperations = _metricsService.Metrics.Count;
        UpdateSystemMetrics();
    }

    [RelayCommand]
    private void NavigateTo(string view)
    {
        CurrentView = view;
        StatusMessage = $"Navigated to {view}";
    }

    [RelayCommand]
    private void ClearMetrics()
    {
        _metricsService.ClearMetrics();
        RecentMetrics.Clear();
        TotalOperations = 0;
        StatusMessage = "Metrics cleared";
    }

    private void UpdateSystemMetrics()
    {
        TotalMemoryUsedMB = GC.GetTotalMemory(false) / 1024 / 1024;
    }
}
