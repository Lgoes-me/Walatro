using UnityEngine;

public interface IPrize
{
    string Id { get; }

    BasePrizeController InstantiateButtonPrefab(Transform parent);
    void AddPrize();
}