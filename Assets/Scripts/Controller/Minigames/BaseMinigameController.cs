using System;
using System.Collections;
using UnityEngine;

public abstract class BaseMinigameController : MonoBehaviour
{
    protected abstract Sprite Mouse { get; set; }

    protected MinigameSceneResult MinigameSceneResult { get; set; }

    protected GameDisc GameDisc { get; set; }

    protected MinigameScene MinigameScene { get; set; }

    protected Gameplay Gameplay { get; set; }
    
    protected int BasePoints { get; set; }
    
    protected float BaseMult { get; set; }
    
    private Action MouseReturn { get; set; }

    public virtual void Init(MinigameScene minigameScene, GameDisc gameDisc)
    {
        MinigameScene = minigameScene;
        GameDisc = gameDisc;

        Application.Instance.GetService<InterfaceService>().MudarMouse(Mouse);
        Gameplay = Application.Instance.GetService<GameplayService>().Gameplay;
        
        BasePoints = 0;
        BaseMult = 0f;

        foreach(var gameTag in GameDisc.Tags)
        {
            var levelValue = Application.Instance.GetService<PlayerService>().GetLevelValue(gameTag);

            BasePoints += levelValue.points;
            BaseMult += levelValue.mult;
        }
    }

    public void CompleteAnimationCallback()
    {
        if (MinigameSceneResult == null)
            return;

        MinigameScene.EndMinigame(MinigameSceneResult);
    }

    public abstract void ScoreMinigame(int points);
    
    public void FailMinigame()
    {
        if (MinigameSceneResult != null)
            return;
            
        MinigameSceneResult = new MinigameSceneResult(false);
    }

    private void OnDestroy()
    {
       Application.Instance.GetService<InterfaceService>().ResetMouse();
    }
}