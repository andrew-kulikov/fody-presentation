using System.Threading.Tasks;

public class SomeControllerUnknown : ControllerBase
{
    private SomeView _view;
    private FeatureFlags _featureFlags = new();

    protected override async Task OnStartAsync()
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
            _view.Dispose();
            _view = null;
            Log.Info($"Disposed view on the next frame");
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
