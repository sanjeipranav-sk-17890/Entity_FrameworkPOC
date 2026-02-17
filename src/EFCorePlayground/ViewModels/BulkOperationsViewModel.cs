using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EFCorePlayground.Services;

namespace EFCorePlayground.ViewModels;

public partial class BulkOperationsViewModel : ObservableObject
{
    private readonly EFCoreService _efCoreService;

    [ObservableProperty]
    private int _bulkInsertCount = 1000;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private bool _isProcessing = false;

    [ObservableProperty]
    private double _progressValue = 0;

    [ObservableProperty]
    private string _executionTimeText = string.Empty;

    [ObservableProperty]
    private string _recordsAffectedText = string.Empty;

    [ObservableProperty]
    private string _throughputText = string.Empty;

    public BulkOperationsViewModel(EFCoreService efCoreService)
    {
        _efCoreService = efCoreService;
    }

    [RelayCommand]
    private async Task BulkInsertCustomersAsync()
    {
        if (BulkInsertCount <= 0)
        {
            StatusMessage = "Please enter a valid count";
            return;
        }

        IsProcessing = true;
        ProgressValue = 0;
        StatusMessage = $"Bulk inserting {BulkInsertCount} customers...";
        
        try
        {
            var (success, message, recordsAffected, executionTime) = 
                await _efCoreService.BulkInsertCustomersAsync(BulkInsertCount);
            
            ExecutionTimeText = $"Execution Time: {executionTime}ms ({executionTime / 1000.0:F2}s)";
            RecordsAffectedText = $"Records Affected: {recordsAffected:N0}";
            
            if (executionTime > 0)
            {
                var throughput = (recordsAffected / (executionTime / 1000.0));
                ThroughputText = $"Throughput: {throughput:N0} records/sec";
            }

            ProgressValue = 100;
            StatusMessage = success ? message : $"Error: {message}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsProcessing = false;
        }
    }

    [RelayCommand]
    private async Task BulkInsertProductsAsync()
    {
        if (BulkInsertCount <= 0)
        {
            StatusMessage = "Please enter a valid count";
            return;
        }

        IsProcessing = true;
        ProgressValue = 0;
        StatusMessage = $"Bulk inserting {BulkInsertCount} products...";
        
        try
        {
            var (success, message, recordsAffected, executionTime) = 
                await _efCoreService.BulkInsertProductsAsync(BulkInsertCount);
            
            ExecutionTimeText = $"Execution Time: {executionTime}ms ({executionTime / 1000.0:F2}s)";
            RecordsAffectedText = $"Records Affected: {recordsAffected:N0}";
            
            if (executionTime > 0)
            {
                var throughput = (recordsAffected / (executionTime / 1000.0));
                ThroughputText = $"Throughput: {throughput:N0} records/sec";
            }

            ProgressValue = 100;
            StatusMessage = success ? message : $"Error: {message}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsProcessing = false;
        }
    }

    [RelayCommand]
    private async Task BulkDeleteInactiveCustomersAsync()
    {
        IsProcessing = true;
        ProgressValue = 0;
        StatusMessage = "Deleting inactive customers...";
        
        try
        {
            var (success, message, recordsAffected, executionTime) = 
                await _efCoreService.BulkDeleteInactiveCustomersAsync();
            
            ExecutionTimeText = $"Execution Time: {executionTime}ms";
            RecordsAffectedText = $"Records Affected: {recordsAffected:N0}";
            ThroughputText = string.Empty;

            ProgressValue = 100;
            StatusMessage = success ? message : $"Error: {message}";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
        }
        finally
        {
            IsProcessing = false;
        }
    }
}
