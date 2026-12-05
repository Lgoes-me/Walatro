using UnityEngine;

[CreateAssetMenu]
public class ItemData : PrizeData<Item>
{
    [field: SerializeField] public StatsData Stats { get; private set; }

    public Item ToDomain(ItemModel itemModel)
    {
        return new Item();
    }

    public override Item ToDomain()
    {
        return new Item();
    }
}