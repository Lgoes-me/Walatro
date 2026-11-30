using System;
using System.Collections;
using UnityEngine;

public class KickTheBall : BaseMouseInputMinigameController
{
    [field: SerializeField]
    private Animator Animator { get; set; }

    [field: SerializeField]
    private ClickDetectorController BallClickDetector { get; set; }

    public override void Init(MinigameScene minigameScene, GameDisc gameDisc)
    {
        base.Init(minigameScene, gameDisc);

        BallClickDetector.Init(() => ScoreMinigame(50));
    }

    //Good score
    public override void ScoreMinigame(int points)
    {
        if (MinigameSceneResult != null)
            return;

        Animator.Play("KickTheBall_Positive");
        
        Gameplay.SetPoints(BasePoints + points);
        Gameplay.SetMult(BaseMult + MinigameScene.Minigame.RemainingTime);

        MinigameSceneResult = new MinigameSceneResult(true);
    }
}
