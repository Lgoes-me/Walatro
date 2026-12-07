using System;
using UnityEngine;
using Cysharp.Threading.Tasks;

public interface ITarotBehaviour : IComponentData
{
    UniTask Invoke(Tarot tarot);
}

[Serializable]
public class LookAtDeckAndChooseGame : ITarotBehaviour
{
    public UniTask Invoke(Tarot tarot)
    {
        return UniTask.CompletedTask;
    }
}

[Serializable]
public class RandomGame : ITarotBehaviour
{
    public UniTask Invoke(Tarot tarot)
    {
        return UniTask.CompletedTask;
    }
}

[Serializable]
public class ChooseBetweenXRandomGames : ITarotBehaviour
{
    [field: SerializeField] private int Cards { get; set; }

    public async UniTask Invoke(Tarot tarot)
    {
        var resultBooster = Application.Instance.GetService<PrizeService>().CreateTarotOptions(Cards, tarot);
        await Application.Instance.GetService<EnvironmentService>().ShowTarotOptions(resultBooster, tarot);
    }
}

[Serializable]
public class DoEffect : ITarotBehaviour
{
    public UniTask Invoke(Tarot tarot)
    {
        return UniTask.CompletedTask;
    }
}