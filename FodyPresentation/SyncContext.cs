using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace FodyPresentation;

public interface ISynchronizationContextState
{
    WorkItem CurrentExecutingWorkItem { get; }
}

public class WorkItem
{
    public readonly SendOrPostCallback Callback;
    public readonly object State;

    public WorkItem(SendOrPostCallback callback, object state)
    {
        Callback = callback ?? throw new ArgumentNullException(nameof(callback));
        State = state;
    }

    public virtual void Execute()
    {
        Callback(State);
    }
}

public class WaitableWorkItem : WorkItem, IDisposable
{
    private readonly ManualResetEventSlim _reset;

    private ExceptionDispatchInfo _exceptionDispatchInfo;

    public WaitableWorkItem(SendOrPostCallback callback, object state)
        : base(callback, state)
    {
        _reset = new ManualResetEventSlim();
    }

    public override void Execute()
    {
        try
        {
            base.Execute();
        }
        catch (Exception e)
        {
            _exceptionDispatchInfo = ExceptionDispatchInfo.Capture(e);
        }
        _reset.Set();
    }

    public void Wait()
    {
        _reset.Wait();
        _exceptionDispatchInfo?.Throw();
    }

    public void Dispose()
    {
        _reset.Dispose();
    }
}

public class ThreadSyncContext : SynchronizationContext, ISynchronizationContextState
{
    private readonly Queue<WorkItem> _executedItems = new Queue<WorkItem>(10);
    private readonly ConcurrentQueue<WorkItem> _workItems = new ConcurrentQueue<WorkItem>();
    private int _executingThreadId;

    protected bool _createNewSyncContextOnCopy;

    public ThreadSyncContext(bool createNewSyncContextOnCopy)
    {
        _createNewSyncContextOnCopy = createNewSyncContextOnCopy;
        AssignThread();
    }

    public WorkItem CurrentExecutingWorkItem { get; protected set; }

    public void AssignThread()
    {
        _executingThreadId = Environment.CurrentManagedThreadId;
    }

    private void VerifyThread()
    {
        if (_executingThreadId != Environment.CurrentManagedThreadId)
            throw new InvalidOperationException("Invalid thread");
    }

    public override SynchronizationContext CreateCopy()
    {
        if (_createNewSyncContextOnCopy)
        {
            return new ThreadSyncContext(_createNewSyncContextOnCopy);
        }

        return this;
    }

    private void ProcessQueue(WorkItem breakingItem)
    {
        WorkItem executedWorkItem;
        do
        {
            executedWorkItem = Dequeue();
            if (executedWorkItem != null)
                _executedItems.Enqueue(executedWorkItem);

        } while (executedWorkItem != breakingItem);

        try
        {
            while (_executedItems.Count > 0)
            {
                executedWorkItem = _executedItems.Dequeue();

                CurrentExecutingWorkItem = executedWorkItem;
                executedWorkItem.Execute();
                CurrentExecutingWorkItem = null;
            }
        }
        finally
        {
            CurrentExecutingWorkItem = null;
        }
    }

    protected WorkItem Dequeue()
    {
        WorkItem currentItem;
        _workItems.TryDequeue(out currentItem);
        return currentItem;
    }

    protected virtual void Enqueue(WorkItem workItem)
    {
        _workItems.Enqueue(workItem);
    }

    public void Process()
    {
        VerifyThread();
        ProcessQueue(null);
    }

    public override void Post(SendOrPostCallback d, object state)
    {
        Enqueue(new WorkItem(d, state));
    }

    public override void Send(SendOrPostCallback d, object state)
    {
        if (_executingThreadId < 0)
            throw new InvalidOperationException("working thread not initialized");

        if (Environment.CurrentManagedThreadId == _executingThreadId)
        {
            WorkItem workItem = new WorkItem(d, state);
            Enqueue(workItem);
            ProcessQueue(workItem);
        }
        else
        {
            using (WaitableWorkItem workItem = new WaitableWorkItem(d, state))
            {
                Enqueue(workItem);
                workItem.Wait();
            }
        }
    }
}

public static class TaskExtensions
{
    public static void AvoidOnobserved(this Task t)
    {
        t.ContinueWith(t =>
        {
            if (t.IsFaulted)
            {
                Game.Instance.MarshalAsync(() =>
                {
                    throw t.Exception;
                });
            }
        });
    }
}