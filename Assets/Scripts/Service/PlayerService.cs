using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerService : IService, IPreparable, IStartable, IOnGameOver
{
    public List<Item> Items { get; private set; }
    public Dictionary<GameTag, int> GameLevels { get; private set; }
    public Stats BaseStats { get; private set; }
    
    private Stats Stats { get; set; }

    private GameSaveService GameSaveService { get; set; }
    private ContentService ContentService { get; set; }
    private EnvironmentService EnvironmentService { get; set; }
    
    public UniTask Prepare()
    {
        var application = Application.Instance;
        GameSaveService = application.GetService<GameSaveService>();
        ContentService = application.GetService<ContentService>();
        EnvironmentService = application.GetService<EnvironmentService>();
        
        return UniTask.CompletedTask;
    }
    
    public async UniTask StartSave()
    {   
        Items = new List<Item>();
        GameLevels = GameSaveService.Save.GameLevels;
        BaseStats = GameSaveService.Save.Stats;

        Stats = new Stats(BaseStats);

        await LoadItems();
    }

    public async UniTask LoadItems()
    {        
        foreach (var itemModel in GameSaveService.Save.Items)
        {
            var item = await ContentService.GetItemFromModel(itemModel);
            AddItem(item);
        } 
    }

    public void AddItem(Item item)
    {
        Stats.Add(item.Stats);
        Items.Add(item);
        EnvironmentService.ItemManager.ShowItem(item);
    }

    public int GetGameLevel(GameTag game)
    {
        if (GameLevels.TryGetValue(game, out var level))
        {
            return level;
        }

        return 0;
    }

    public void LevelGameUp(GameTag game)
    {
        if (GameLevels.TryGetValue(game, out var level))
        {
            GameLevels[game] = level + 1;
        }

        GameLevels.Add(game, 1);
    }
    
    public (int points, float mult) GetLevelValue(GameTag game)
    {
        var level = GetGameLevel(game);

        return game switch
        {
           GameTag.Acao => (10 * level, 1f * level),
           GameTag.Terror => (10 * level, 1f * level),
           GameTag.Esporte => (10 * level, 1f * level),
           GameTag.Aventura => (10 * level, 1f * level),
           GameTag.Tiro => (10 * level, 1f * level),
           _ =>  (0 , 0f),
        };
    }

    public int GetStat(Stat stat)
    {
        return Stats.GetData(stat);
    }

    public UniTask OnGameOver()
    {
        Stats = new Stats();
        GameLevels.Clear();

        return UniTask.CompletedTask;
    }
}
