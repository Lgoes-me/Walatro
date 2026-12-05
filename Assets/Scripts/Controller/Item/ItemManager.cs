using System.Collections.Generic;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    [field: SerializeField] public Dictionary<ItemData, ItemController> Items { get; set; }

    private Dictionary<string, ItemController> items { get; set; }

    private void Awake()
    {
        items = new Dictionary<string, ItemController>();

        foreach((var itemData, var item) in Items)
        {
            items.Add(itemData.Id, item);
        }
    }

    public void ShowItem(Item item)
    {
        if(items.TryGetValue(item.Id, out var itemController))
        {
            itemController.Show(item);
        }
    }

    public void HideAll()
    {
        foreach((var _, var item)  in items)
        {
            if (!item.gameObject.activeInHierarchy)
                continue;

            item.Hide();
        }
    }
}
