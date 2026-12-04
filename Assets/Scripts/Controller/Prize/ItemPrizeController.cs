using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;
using DG.Tweening;

public class ItemPrizeController : BasePrizeController<Item>
{
    private Item Item { get; set; }
    
    public override BasePrizeController<Item> Show(Item item)
    {
        Item = item;
        gameObject.SetActive(true);

        return this;
    }

    public override void Hide()
    {
        Item = null;
        
        Destroy(this.gameObject);
    }
}
