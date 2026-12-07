using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class Tag : IPrize, IInfoDescriptor
{
    public string Id { get; private set; }
    public string Name { get; private set; }
    public Texture Texture { get; private set; }
    public GameTag GameTag { get; private set; }
    private string Description { get; set; }

    public Tag(
        string id, 
        string name,
        Texture texture, 
        GameTag gameTag,
        string description)
    {
        Id = id;
        Name = name;
        Texture = texture;
        GameTag = gameTag;
        Description = description;
    }

    public BasePrizeController InstantiateButtonPrefab(Transform parent)
    {
        return Application.Instance.GetService<PrefabService>().InstantiateTagPrize(this, parent);
    }

    public UniTask AddPrize()
    {
        Application.Instance.GetService<PlayerService>().LevelGameUp(GameTag);
        return UniTask.CompletedTask;
    }

    public string GetDescription() => string.Format(Description);
}