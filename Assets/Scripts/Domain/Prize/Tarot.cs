using UnityEngine;
using Cysharp.Threading.Tasks;

public class Tarot : IPrize
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public Texture Texture { get; private set; }
    public Rarity Rarity { get; private set; }
    private string Description { get; set; }

    public Tarot()
    {
    }

    public BasePrizeController InstantiateButtonPrefab(Transform parent)
    {
        return Application.Instance.GetService<PrefabService>().InstantiateTarotPrize(this, parent);
    }

    public void AddPrize()
    {
        
    }
    
    public string GetDescription(Rarity rarity) => string.Format(Description ?? string.Empty, (this as IBaseEventData).GetTextParams(rarity));
}