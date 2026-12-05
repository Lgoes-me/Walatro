using UnityEngine;
using Cysharp.Threading.Tasks;

public class Item : IPrize
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public Stats Stats { get; private set; }
    public Texture Texture { get; private set; }
    private string Description { get; set; }

    public Item()
    {
    }

    public BasePrizeController InstantiateButtonPrefab(Transform parent)
    {
        return Application.Instance.GetService<PrefabService>().InstantiateItemPrize(this, parent);
    }

    public void AddPrize()
    {
        
    }

    public string GetDescription(Rarity rarity) => string.Format(Description ?? string.Empty, (this as IBaseEventData).GetTextParams(rarity));
}