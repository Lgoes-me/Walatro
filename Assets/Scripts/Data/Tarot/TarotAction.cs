using System;
using UnityEngine;
using Cysharp.Threading.Tasks;

public interface ITarotAction : IComponentData
{
    UniTask Invoke(GameDisc gameDisc);
}

[Serializable]
public class DeleteGame : ITarotAction
{
    public UniTask Invoke(GameDisc gameDisc)
    {
        return UniTask.CompletedTask;
    }
}

[Serializable]
public class DuplicateGame : ITarotAction
{
    public UniTask Invoke(GameDisc gameDisc)
    {
        Application.Instance.GetService<GameDiscService>().ReceiveNewDisc(gameDisc.Clone());
        return UniTask.CompletedTask;
    }
}