using System;

public class FeatureFlags
{
    public bool IsEnabled(string name)
    {
        return new Random().Next() % 2 == 0;
    }
}
