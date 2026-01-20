using System.Collections.Concurrent;

namespace TotalCommander.App.FileOperations;

public class FileOperationQueue
{
    private readonly ConcurrentQueue<IFileOperation> _queue = new();
    private readonly ConcurrentQueue<FileOperationContext> _contexts = new();
    private IFileOperation? _currentOperation;
    private FileOperationContext? _currentContext;
    private System.Threading.CancellationTokenSource? _currentCancellationSource;
    private bool _isRunning;
    private System.Threading.CancellationTokenSource? _queueCancellationSource;

    public event EventHandler<FileOperationProgress>? ProgressUpdated;
    public event EventHandler<FileOperationResult>? OperationCompleted;

    public void Enqueue(IFileOperation operation, FileOperationContext context)
    {
        _queue.Enqueue(operation);
        
        // Create cancellation source for this operation
        var cts = new System.Threading.CancellationTokenSource();
        context.CancellationToken = cts.Token;
        
        _contexts.Enqueue(context);
        
        if (!_isRunning)
        {
            _queueCancellationSource = new System.Threading.CancellationTokenSource();
            _ = ProcessQueueAsync();
        }
    }

    public void CancelCurrent()
    {
        _currentCancellationSource?.Cancel();
    }

    public void Clear()
    {
        CancelCurrent();
        while (_queue.TryDequeue(out _)) { }
        while (_contexts.TryDequeue(out _)) { }
    }

    private async Task ProcessQueueAsync()
    {
        _isRunning = true;

        try
        {
            while (_queue.TryDequeue(out var operation) && _contexts.TryDequeue(out var context))
            {
                _currentOperation = operation;
                _currentContext = context;
                _currentCancellationSource = new System.Threading.CancellationTokenSource();
                
                var combinedToken = System.Threading.CancellationTokenSource.CreateLinkedTokenSource(
                    context.CancellationToken,
                    _currentCancellationSource.Token).Token;

                context.CancellationToken = combinedToken;

                // Create progress reporter that raises events
                var progress = new Progress<FileOperationProgress>(p =>
                {
                    ProgressUpdated?.Invoke(this, p);
                    context.Progress?.Report(p);
                });

                context.Progress = progress;

                try
                {
                    var result = await operation.ExecuteAsync(context);
                    OperationCompleted?.Invoke(this, result);
                }
                catch (OperationCanceledException)
                {
                    var cancelResult = FileOperationResult.FailureResult("Operation cancelled");
                    OperationCompleted?.Invoke(this, cancelResult);
                }

                _currentOperation = null;
                _currentContext = null;
                _currentCancellationSource?.Dispose();
                _currentCancellationSource = null;
            }
        }
        finally
        {
            _isRunning = false;
        }
    }

    public bool IsRunning => _isRunning;
    public IFileOperation? CurrentOperation => _currentOperation;
}
