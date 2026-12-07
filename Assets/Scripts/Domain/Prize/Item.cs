using UnityEngine;
using Cysharp.Threading.Tasks;

public class Item : IPrize, IInfoDescriptor
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public Stats Stats { get; private set; }
    public ItemPrizeController Prefab { get; private set; }
    private string Description { get; set; }

    public Item(string id, string name, Stats stats, ItemPrizeController prefab, string description)
    {
        Id = id;
        Name = name;
        Stats = stats;
        Prefab = prefab;
        Description = description;
    }

    public BasePrizeController InstantiateButtonPrefab(Transform parent)
    {
        return Application.Instance.GetService<PrefabService>().InstantiateItemPrize(this, parent);
    }

    public UniTask AddPrize()
    {
        Application.Instance.GetService<PlayerService>().AddItem(this);
        return UniTask.CompletedTask;
    }

    public string GetDescription() => Description;
}