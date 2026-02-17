using System.Diagnostics;

namespace EFCorePlayground.Services;

/// <summary>
/// Model to capture operation metrics
/// </summary>
public class OperationMetrics
{
    public string OperationName { get; set; } = string.Empty;
    public long ExecutionTimeMs { get; set; }
    public int RecordsAffected { get; set; }
    public long MemoryUsedBytes { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public Dictionary<string, object> AdditionalData { get; set; } = new();
}

/// <summary>
/// Service to measure and track operation performance
/// </summary>
public class MetricsService
{
    private readonly List<OperationMetrics> _metrics = new();
    private long _initialMemory;

    public IReadOnlyList<OperationMetrics> Metrics => _metrics.AsReadOnly();

    public event EventHandler<OperationMetrics>? MetricRecorded;

    public void StartOperation(string operationName)
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        _initialMemory = GC.GetTotalMemory(false);
    }

    public void RecordOperation(string operationName, long executionTimeMs, int recordsAffected, bool success = true, string? errorMessage = null)
    {
        var finalMemory = GC.GetTotalMemory(false);
        var memoryUsed = Math.Max(0, finalMemory - _initialMemory);

        var metric = new OperationMetrics
        {
            OperationName = operationName,
            ExecutionTimeMs = executionTimeMs,
            RecordsAffected = recordsAffected,
            MemoryUsedBytes = memoryUsed,
            Success = success,
            ErrorMessage = errorMessage
        };

        _metrics.Add(metric);
        MetricRecorded?.Invoke(this, metric);
    }

    public void ClearMetrics()
    {
        _metrics.Clear();
    }

    public OperationMetrics? GetLastMetric()
    {
        return _metrics.LastOrDefault();
    }

    public IEnumerable<OperationMetrics> GetMetricsByOperation(string operationName)
    {
        return _metrics.Where(m => m.OperationName == operationName);
    }

    public double GetAverageExecutionTime(string operationName)
    {
        var ops = GetMetricsByOperation(operationName);
        return ops.Any() ? ops.Average(m => m.ExecutionTimeMs) : 0;
    }
}
