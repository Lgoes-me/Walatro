using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StatsData
{
    [field: SerializeField] public Dictionary<Stat, int> Stats { get; set; }

    public Stats ToDomain()
    {        
        return new Stats(Stats);
    }
}