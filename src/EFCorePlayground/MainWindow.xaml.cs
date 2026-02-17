using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using EFCorePlayground.Data;
using EFCorePlayground.Services;
using EFCorePlayground.Views;
using System;
using Microsoft.UI.Dispatching;

namespace EFCorePlayground;

public sealed partial class MainWindow : Window
{
    private readonly AppDbContext _dbContext;
    private readonly MetricsService _metricsService;
    private readonly EFCoreService _efCoreService;
    private readonly DispatcherQueueTimer _timer;

    public MainWindow()
    {
        this.InitializeComponent();
        
        // Initialize services
        _dbContext = new AppDbContext();
        _metricsService = new MetricsService();
        _efCoreService = new EFCoreService(_dbContext, _metricsService);

        // Setup metrics event handler
        _metricsService.MetricRecorded += OnMetricRecorded;

        // Setup timer for UI updates
        _timer = DispatcherQueue.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += Timer_Tick;
        _timer.Start();

        // Navigate to Dashboard by default
        ContentFrame.Navigate(typeof(DashboardPage), new object[] { _efCoreService, _metricsService });
        MainNavigationView.SelectedItem = MainNavigationView.MenuItems[0];

        // Initialize database
        InitializeDatabase();
    }

    private async void InitializeDatabase()
    {
        try
        {
            var (success, message) = await _efCoreService.InitializeDatabaseAsync();
            StatusText.Text = success ? "Database initialized successfully" : message;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Database initialization error: {ex.Message}";
        }
    }

    private void Timer_Tick(DispatcherQueueTimer sender, object args)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            TimeText.Text = DateTime.Now.ToString("HH:mm:ss");
            var memoryMB = GC.GetTotalMemory(false) / 1024 / 1024;
            MemoryText.Text = $"Memory: {memoryMB:N0} MB";
        });
    }

    private void OnMetricRecorded(object? sender, OperationMetrics metric)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            MetricsBadge.Value = _metricsService.Metrics.Count;
            StatusText.Text = $"Last operation: {metric.OperationName} - {metric.ExecutionTimeMs}ms";
        });
    }

    private void MainNavigationView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is NavigationViewItem item)
        {
            var tag = item.Tag?.ToString();
            Type? pageType = tag switch
            {
                "Dashboard" => typeof(DashboardPage),
                "Crud" => typeof(CrudPage),
                "Queries" => typeof(QueriesPage),
                "Bulk" => typeof(BulkOperationsPage),
                "Performance" => typeof(PerformancePage),
                "Metrics" => typeof(MetricsPage),
                _ => null
            };

            if (pageType != null)
            {
                ContentFrame.Navigate(pageType, new object[] { _efCoreService, _metricsService });
                StatusText.Text = $"Navigated to {item.Content}";
            }
        }
    }

    private async void InitializeButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            StatusText.Text = "Initializing database...";
            var (success, message) = await _efCoreService.InitializeDatabaseAsync();
            StatusText.Text = message;
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }

    private async void ClearButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var dialog = new ContentDialog
            {
                Title = "Clear Database",
                Content = "Are you sure you want to clear all data from the database?",
                PrimaryButtonText = "Yes, Clear",
                CloseButtonText = "Cancel",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.Content.XamlRoot
            };

            var result = await dialog.ShowAsync();
            
            if (result == ContentDialogResult.Primary)
            {
                StatusText.Text = "Clearing database...";
                var (success, message) = await _efCoreService.ClearDatabaseAsync();
                StatusText.Text = message;
                _metricsService.ClearMetrics();
                MetricsBadge.Value = 0;
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Error: {ex.Message}";
        }
    }
}
