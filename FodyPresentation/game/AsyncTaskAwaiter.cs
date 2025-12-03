using System;
using System.Runtime.CompilerServices;
using System.Security;
using System.Threading.Tasks;

namespace FodyPresentation;

public static class TasksSettings
{
    public static TaskScheduler DefaultScheduler = TaskScheduler.Default;
    public static bool RunContinuationsAsync { get; set; } = false;
    public static bool UseConfigureAwaitFalse { get; set; }

    public static AsyncTaskAwaitable ForceYieldAwaiter(this Task task)
    {
        return new AsyncTaskAwaitable(task);
    }

    public static async Task ForceYield(this Task task)
    {
        await Task.Yield();
        await task;
    }
}

public readonly struct AsyncTaskAwaitable(Task task)
{
    public AsyncTaskAwaiter GetAwaiter()
    {
        return new AsyncTaskAwaiter(task);
    }
}

public readonly struct AsyncTaskAwaiter : ICriticalNotifyCompletion
{
    private readonly TaskAwaiter _awaiter;

    public AsyncTaskAwaiter(Task task)
    {
        _awaiter = task.GetAwaiter();
    }

    public bool IsCompleted => false;

    [SecuritySafeCritical]
    public void OnCompleted(Action continuation)
    {
        var awaiter = _awaiter;
        awaiter.OnCompleted(continuation);
    }

    [SecurityCritical]
    public void UnsafeOnCompleted(Action continuation)
    {
        var awaiter = _awaiter;
        awaiter.UnsafeOnCompleted(continuation);
    }

    public void GetResult()
    {
        var awaiter = _awaiter;
        awaiter.GetResult();
    }
}
