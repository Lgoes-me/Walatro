using Cysharp.Threading.Tasks;
using UnityEngine;

public class Modifier : IPrize, IBaseEventData, IInfoDescriptor
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public Texture Texture { get; private set; }
    public Rarity Rarity { get; private set; }

    public BaseEventListener[] Events { get; }
    private string Description { get; set; }
    
    public event IBaseEventData.EventTriggered ModifierTriggered;

    public Modifier(
        string id, 
        string name,
        Texture texture, 
        Rarity rarity, 
        BaseEventListener[] events, 
        string description)
    {
        Id = id;
        Name = name;
        Texture = texture;
        Rarity = rarity;
        Events = events;
        Description = description;
    }

    public BasePrizeController InstantiateButtonPrefab(Transform parent)
    {
        return Application.Instance.GetService<PrefabService>().InstantiateModifierPrize(this, parent);
    }
    
    public async UniTask AddPrize()
    {
        await Application.Instance.GetService<ModifierService>().AddModifier(this);
    }

    public async UniTask DoCreatedEvent()
    {
        foreach (var listener in Events)
        {
            if (listener is not CreatedListener eventListener)
                continue;

            TriggerEventDelegate();
            await eventListener.Invoke(Rarity);
        }
    }
    
    public void TriggerEventDelegate()
    {
        ModifierTriggered?.Invoke();
    }

    public string GetDescription() => string.Format(Description ?? string.Empty, (this as IBaseEventData).GetTextParams(Rarity));
}