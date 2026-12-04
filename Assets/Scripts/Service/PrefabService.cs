using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PrefabService : MonoBehaviour, IService
{
    [field: SerializeField] private GameDiscController GameDisc { get; set; }
    [field: SerializeField] private GameDiscPrizeController GameDiscPrize { get; set; }
    [field: SerializeField] private DecalPrizeController DecalPrize { get; set; }
    [field: SerializeField] private TagPrizeController TagPrize { get; set; }
    [field: SerializeField] private TarotPrizeController TarotPrize { get; set; }
    [field: SerializeField] private ItemPrizeController ItemPrize { get; set; }

    public GameDiscController InstantiateGameDisc(GameDisc gameDisc, Transform pivot, Transform parent)
    {
        return Instantiate(
            GameDisc, 
            pivot.position, 
            Quaternion.identity, 
            parent).Init(gameDisc);
    }

    public BasePrizeController<GameDisc> InstantiateGameDiscPrize(GameDisc gameDisc, Transform pivot, Transform parent)
    {
        return Instantiate(
            GameDiscPrize, 
            pivot.position, 
            Quaternion.identity, 
            parent).Show(gameDisc);
    }
    
    public BasePrizeController<Tag> InstantiateTagPrize(Tag tag, Transform parent)
    {
        return Instantiate(
            TagPrize, 
            parent.position, 
            Quaternion.identity, 
            parent).Show(tag);
    }

    public BasePrizeController<Modifier> InstantiateModifierPrize(Modifier modifier, Transform parent)
    {
        return Instantiate(
            DecalPrize, 
            parent.position, 
            Quaternion.identity, 
            parent).Show(modifier);
    }
    

    public BasePrizeController<Item> InstantiateItemPrize(Item item, Transform parent)
    {
        return Instantiate(
            ItemPrize, 
            parent.position, 
            Quaternion.identity, 
            parent).Show(item);
    }

    public BasePrizeController<Tarot> InstantiateTarotPrize(Tarot tarot, Transform parent)
    {
        return Instantiate(
            TarotPrize, 
            parent.position, 
            Quaternion.identity, 
            parent).Show(tarot);
    }
}