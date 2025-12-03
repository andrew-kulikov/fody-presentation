using System;
using System.Threading.Tasks;
using FodyPresentation;

var game = await Game.Run();

game.MarshalAsync(() =>
{
    var controller = new SomeController();
    controller.Start().AvoidOnobserved();
});

Console.ReadLine();

public class SomeController
{
    private SomeView _view;

    public async Task Start()
    {
        _view = new SomeView();
        Log.Info($"Before DoSomething");
        await DoSomethingAsync(true);
        Log.Info($"After DoSomething");
        var dataFromView = _view.GetType().Name;
    }

    private async Task DoSomethingAsync(bool waitSomethingElse)
    {
        Game.Instance.MarshalAsync(() =>
        {
            Log.Info($"Running operation on the next frame");
            _view.Dispose();
            _view = null;
        });
        if (waitSomethingElse) await Task.Delay(20);
        Log.Info("Finished DoSomething");
    }
}

public class SomeControllerUnknown
{
    private SomeView _view;
    private FeatureFlags _featureFlags = new();

    public async Task Start()
    {
        _view = new();
        Log.Info($"Before DoSomething");
        await DoSomethingAsync();
        Log.Info($"After DoSomething");
        var dataFromView = _view.GetType().Name;
    }

    private async Task DoSomethingAsync()
    {
        Game.Instance.MarshalAsync(() =>
        {
            Log.Info($"Running operation on the next frame");
            _view.Dispose();
            _view = null;
        });
        if (_featureFlags.IsEnabled("SendAnalytics"))
        {
            await SendAnalyticsAsync();
        }
        Log.Info("Finished DoSomething");
    }

    private async Task SendAnalyticsAsync()
    {
        await Task.Delay(20);
    }
}

public class SomeView : IDisposable
{
    public void Dispose()
    {
    }
}

public class FeatureFlags
{
    public bool IsEnabled(string name)
    {
        return new Random().Next() % 2 == 0;
    }
}
