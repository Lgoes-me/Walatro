using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

[Serializable]
public class GameBoxDataAssetReference : AssetReferenceT<GameBoxData>
{
    public GameBoxDataAssetReference(string guid) : base(guid) { }
}

[Serializable]
public abstract class BasePrizeDataAssetReference<T, T1> : AssetReferenceT<T> 
    where T : PrizeData<T1>
    where T1 : IPrize
{
    [field: SerializeField]
    public string PrizeId { get; set; }

    public BasePrizeDataAssetReference(string guid, string prizeId) : base(guid)
    {
        PrizeId = prizeId;        
    }
}

[Serializable]
public class ModifierDataAssetReference : BasePrizeDataAssetReference<ModifierData, Modifier>
{
    public ModifierDataAssetReference(string guid, string prizeId) : base(guid, prizeId) { }
}

[Serializable]
public class GameDiscDataAssetReference : BasePrizeDataAssetReference<GameDiscData, GameDisc>
{
    public GameDiscDataAssetReference(string guid, string prizeId) : base(guid, prizeId) { }
}

[Serializable]
public class ItemDataAssetReference : BasePrizeDataAssetReference<ItemData, Item>
{
    public ItemDataAssetReference(string guid, string prizeId) : base(guid, prizeId) { }
}

[Serializable]
public class TarotDataAssetReference : BasePrizeDataAssetReference<TarotData, Tarot>
{
    public TarotDataAssetReference(string guid, string prizeId) : base(guid, prizeId) { }
}

[Serializable]
public class TagDataAssetReference : BasePrizeDataAssetReference<TagData, Tag>
{
    public TagDataAssetReference(string guid, string prizeId) : base(guid, prizeId) { }
}