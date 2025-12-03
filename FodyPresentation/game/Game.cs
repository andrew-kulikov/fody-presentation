using System;
using System.Threading;
using System.Threading.Tasks;
using FodyPresentation;

public class Game
{
    public static Game Instance { get; private set; }

    public int FrameId { get; private set; }
    public SynchronizationContext SyncContext { get; private set; }
    public TaskCompletionSource Started { get; private set; } = new();
    public bool Running { get; private set; }

    public void Start()
    {
        var context = new ThreadSyncContext(false);
        context.AssignThread();
        SyncContext = context;
        SynchronizationContext.SetSynchronizationContext(context);
        Started.TrySetResult();
        Running = true;

        try
        {
            while (Running)
            {
                FrameId++;
                context.Process();
                Thread.Sleep(16);
            }
        }
        catch (Exception ex)
        {
            Log.Info("Game crashed");
            Log.Info(ex.ToString());
        }
    }

    public void Stop()
    {
        Running = false;
    }

    public void MarshalAsync(Action action)
    {
        SyncContext.Post(_ => action(), null);
    }

    public static async Task<Game> Run()
    {
        var game = new Game();
        Instance = game;
        var gameThread = new Thread(game.Start);
        Console.WriteLine($"Game thread: {gameThread.ManagedThreadId}");
        gameThread.Start();
        await game.Started.Task;
        return Instance;
    }
}
