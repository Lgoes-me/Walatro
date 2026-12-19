using UnityEngine;

[CreateAssetMenu]
public class ItemData : PrizeData<Item>
{
    [field: SerializeField] public StatsData Stats { get; private set; }
    [field: SerializeField] public ItemPrizeController Prefab { get; private set; }
    [field: SerializeField] [field: TextArea(5,5)] private string Description { get; set; }

    public Item ToDomain(ItemModel itemModel)
    {
        return new Item(Id, name, Stats.ToDomain(), Prefab, Description);
    }

    public override Item ToDomain(bool specialPrize)
    {
        return new Item(Id, name, Stats.ToDomain(), Prefab, Description);
    }
}