using System;
using System.Collections.Generic;

[Serializable]
public class Stats
{
    private Dictionary<Stat, int> Data { get; set; }

    public Stats()
    {
        Data = new Dictionary<Stat, int>();
    }

    public Stats(Dictionary<Stat, int> data) : this()
    {
        Data = new Dictionary<Stat, int>(data);
    }

    public Stats(Stats stats) : this()
    {
        Data = new Dictionary<Stat, int>(stats.Data);
    }

    public int GetData(Stat data)
    {
        return Data.GetValueOrDefault(data, 0);
    }   

    public void Add(Stat stat, int value)
    {
        Add(new Dictionary<Stat, int>() {{stat, value}});
    }
    
    public void Add(Stats stats)
    {
        Add(stats.Data);
    }

    public void Add(Dictionary<Stat, int> other)
    {
        var newData = new Dictionary<Stat, int>();

        foreach (var (key, aValue) in Data)
        {
            newData.Add(key, aValue);
        }

        foreach (var (key, bValue) in other)
        {
            if (newData.TryGetValue(key, out var value))
            {
                newData[key] = value + bValue;
                continue;
            }

            newData.Add(key, bValue);
        }
        
        Data = newData;
    }
}

public enum Stat
{
    Unknown = 0,
    VidasExtras = 1,
    Reroll = 2,
    ExtraBoosterSize = 3,
}