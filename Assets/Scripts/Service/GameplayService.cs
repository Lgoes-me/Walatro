using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class GameplayService : IService, IPreparable, IStartable
{
    public List<int> Levels = new List<int>()
    {
        100,
        200, //300, 
        400, //800,
        1500,//2000,
        3000,//5000,
        8000,//11000,
        12000,//20000,
        20000,//35000,
        50000,
    };

    public int CurrentLevel { get; set; }
    
    public int CurrentBind { get; set; }

    public Gameplay Gameplay { get; set; }

    private GameSaveService GameSaveService { get; set; }

    public UniTask Prepare()
    {
        var application = Application.Instance;
        GameSaveService = application.GetService<GameSaveService>();

        return UniTask.CompletedTask;
    }

    [CallbackOrderAttribute(0)]
    public UniTask StartSave()
    {
        CurrentLevel = GameSaveService.Save.CurrentLevel;
        CurrentBind = GameSaveService.Save.CurrentBind;
        
        return UniTask.CompletedTask;
    }

    public int GetNextScore(bool challengeMode)
    {
        return (int) (Levels[CurrentLevel] * ModificadorDeScore(CurrentBind + (challengeMode ? 1 : 0)));
    }

    public Gameplay CreateGameplay(bool challengeMode)
    {
        Gameplay = new Gameplay(GetNextScore(challengeMode));
        
        return Gameplay;
    }

    public void NextGameplay()
    {
        CurrentBind ++;

        if (CurrentBind == 3)
        {
            CurrentLevel ++;
            CurrentBind = 0;
        }
    }

    private float ModificadorDeScore(int bind)
    {
        return bind switch
        {
            -1 => 0.75f,
            0 => 1f,
            1 => 1.5f,
            2 => 2,
            3 => 4,
            _ => 0,
        };
    }
}