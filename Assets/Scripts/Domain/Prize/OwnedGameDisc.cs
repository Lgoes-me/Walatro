using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class OwnedGameDisc: IInfoDescriptor, IPrize
{
    public string Id => GameDisc.Id;
    public string Name => GameDisc.Name;
    
    public GameDisc GameDisc { get; private set; }
    public Tarot Tarot { get; private set; }

    public OwnedGameDisc(GameDisc gameDisc, Tarot tarot)
    {
        GameDisc = gameDisc;
        Tarot = tarot;
    }

    public BasePrizeController InstantiateButtonPrefab(Transform parent)
    {
        var disc = Application.Instance.GetService<PrefabService>().InstantiateGameDiscPrize(GameDisc, parent, parent);
        disc.transform.rotation = Quaternion.Euler(80, -178, 9);
        disc.transform.localScale *= 0.75f;

        return null;
    }

    public async UniTask AddPrize()
    {
        await Tarot.Action.Invoke(GameDisc);
    }

    public string GetDescription() => GameDisc.GetDescription();
}