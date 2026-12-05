using UnityEngine;

[CreateAssetMenu]
public class ItemData : PrizeData<Item>
{
    public Item ToDomain(ItemModel itemModel)
    {
        return new Item();
    }

    public override Item ToDomain()
    {
        return new Item();
    }
}