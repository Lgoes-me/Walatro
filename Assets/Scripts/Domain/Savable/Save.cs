using System;
using System.Collections.Generic;

[Serializable]
public class Save : ISavable
{
    public Metadata Metadata { get; set; }
    public string BaseSeed { get; set; }
    public List<string> Events { get; set; }
    public List<ModifierModel> Modifiers { get; set; }
    public int CurrentLevel { get; set; }
    public int CurrentBind { get; set; }
    public List<GameDiscModel> Games { get; set; }
    public Dictionary<GameTag, int> GameLevels { get; set; }
    public Stats Stats { get; set; }
    public List<ItemModel> Items { get; set; }

    public Save()
    {
        Metadata = new Metadata().CreateNewDynamicFile(".json");
        BaseSeed = Guid.NewGuid().ToString();
        Events = new List<string>();
        Modifiers = new List<ModifierModel>();
        CurrentLevel = 1;
        CurrentBind = 0;
        Games = new List<GameDiscModel>();
        GameLevels = new Dictionary<GameTag, int>(); 
        Stats = new Stats(); 
        Items = new List<ItemModel>();
    }
}