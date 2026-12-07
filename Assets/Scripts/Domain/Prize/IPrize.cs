using UnityEngine;
using Cysharp.Threading.Tasks;

public interface IPrize
{
    string Id { get; }

    BasePrizeController InstantiateButtonPrefab(Transform parent);
    UniTask AddPrize();
}