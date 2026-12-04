using UnityEngine;
using Cysharp.Threading.Tasks;

public interface IPrize
{
    BasePrizeController InstantiateButtonPrefab(Transform parent);
    void AddPrize();
}