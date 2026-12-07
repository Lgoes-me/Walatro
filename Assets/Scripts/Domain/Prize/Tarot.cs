using UnityEngine;
using Cysharp.Threading.Tasks;

public class Tarot : IPrize
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public Texture Texture { get; private set; }
    public ITarotBehaviour TarotBehaviour { get; private set; }
    public ITarotAction TarotAction { get; private set; }
    private string Description { get; set; }

    public Tarot(string id, string name, Texture texture, ITarotBehaviour tarotBehaviour, ITarotAction tarotAction, string description)
    {
        Id = id;
        Name = name;
        Texture = texture;
        TarotBehaviour = tarotBehaviour;
        TarotAction = tarotAction;
        Description = description;
    }

    public BasePrizeController InstantiateButtonPrefab(Transform parent)
    {
        return Application.Instance.GetService<PrefabService>().InstantiateTarotPrize(this, parent);
    }

    public UniTask AddPrize()
    {
        return UniTask.CompletedTask;
    }
    
    public string GetDescription(Rarity rarity) => string.Format(Description ?? string.Empty, (this as IBaseEventData).GetTextParams(rarity));
}