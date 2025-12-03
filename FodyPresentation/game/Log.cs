using System;
using System.Threading;

public static class Log
{
    public static void Info(string message)
    {
        Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} | Frame {Game.Instance.FrameId} | {message}");
    }
}
