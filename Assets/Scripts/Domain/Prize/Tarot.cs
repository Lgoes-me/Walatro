using UnityEngine;
using Cysharp.Threading.Tasks;

public class Tarot : IPrize
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public Texture Texture { get; private set; }
    public ITarotBehaviour Behaviour { get; private set; }
    public ITarotAction Action { get; private set; }
    private string Description { get; set; }

    public Tarot(string id, string name, Texture texture, ITarotBehaviour behaviour, ITarotAction action, string description)
    {
        Id = id;
        Name = name;
        Texture = texture;
        Behaviour = behaviour;
        Action = action;
        Description = description;
    }

    public BasePrizeController InstantiateButtonPrefab(Transform parent)
    {
        return Application.Instance.GetService<PrefabService>().InstantiateTarotPrize(this, parent);
    }

    public async UniTask AddPrize()
    {
        await Behaviour.Invoke(this);
    }
    
    public string GetDescription(Rarity rarity) => string.Format(Description ?? string.Empty, (this as IBaseEventData).GetTextParams(rarity));
}