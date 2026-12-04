using UnityEngine;

public interface IPrize
{
    BasePrizeController InstantiateButtonPrefab(Transform parent);
    void AddPrize();
}