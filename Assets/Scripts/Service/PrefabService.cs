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

    public GameDiscController InstantiateGameDisc(GameDisc gameDisc, Transform pivot, Transform parent)
    {
        return Instantiate(
            GameDisc, 
            pivot.position, 
            Quaternion.identity, 
            parent).Init(gameDisc);
    }

    public GameDiscPrizeController InstantiateGameDiscPrize(GameDisc gameDisc, Transform pivot, Transform parent)
    {
        return Instantiate(
            GameDiscPrize, 
            pivot.position, 
            Quaternion.identity, 
            parent).Init(gameDisc);
    }
    
    public TagPrizeController InstantiateTagPrize(Tag tag, Transform parent)
    {
        return Instantiate(
            TagPrize, 
            parent.position, 
            Quaternion.identity, 
            parent).Init(tag);
    }

    public DecalPrizeController InstantiateModifierPrize(Modifier modifier, Transform parent)
    {
        return Instantiate(
            DecalPrize, 
            parent.position, 
            Quaternion.identity, 
            parent).Init(modifier);
    }
}