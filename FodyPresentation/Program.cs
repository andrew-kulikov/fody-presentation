using System;

var game = await Game.Run();

game.MarshalAsync(() =>
{
    ControllerBase controller = args[0] switch
    {
        "sync" => new SomeControllerSync(),
        "async" => new SomeControllerAsync(),
        "unknown" => new SomeControllerUnknown(),
        _ => throw new ArgumentException("Unknown sample")
    };
    controller.Start();
});

Console.ReadLine();
Game.Instance.Stop();
