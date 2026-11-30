using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerService : IService, IPreparable, IStartable, IOnGameOver
{
    public List<Modifier> PlayerModifiers { get; private set; }
    public Dictionary<GameTag, int> GameLevels { get; private set; }

    private GameSaveService GameSaveService { get; set; }
    private ContentService ContentService { get; set; }
    
    public UniTask Prepare()
    {
        var application = Application.Instance;
        GameSaveService = application.GetService<GameSaveService>();
        ContentService = application.GetService<ContentService>();
        
        return UniTask.CompletedTask;
    }
    
    public UniTask StartSave()
    {
        //todo nao deveria vir do save
        /*

        foreach (var modifierModel in GameSaveService.Save.Modifiers)
        {
            var modifier = await ContentService.GetModifierFromModel(modifierModel);
            PlayerModifiers.Add(modifier);
        }*/
        
        GameLevels = GameSaveService.Save.GameLevels;

        return UniTask.CompletedTask;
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

    public UniTask OnGameOver()
    {
        //PlayerModifiers.Clear();
        return UniTask.CompletedTask;
    }
}
