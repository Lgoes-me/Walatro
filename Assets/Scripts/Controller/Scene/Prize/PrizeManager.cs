using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PrizeManager : MonoBehaviour
{
    [field: SerializeField] private List<PrizeItemController> Items { get; set; }
    [field: SerializeField] private WorldButtonController RerollButton { get; set; }

    private GameSaveService GameSaveService { get; set; }
    private PrizeService PrizeService { get; set; }
    private InterfaceService InterfaceService { get; set; }

    private BoosterPack BoosterPack { get; set; }
    private Action RerollItemsAction { get; set; }

    public void Show(BoosterPack boosterPack, Action rerollItems)
    {
        GameSaveService = Application.Instance.GetService<GameSaveService>();
        PrizeService = Application.Instance.GetService<PrizeService>();
        InterfaceService = Application.Instance.GetService<InterfaceService>();

        BoosterPack = boosterPack;
        RerollItemsAction = rerollItems;

        InterfaceService.ScreenMouseDetector.Disable();
        
        for (int i = 0; i < Items.Count && i < BoosterPack.Prizes.Count; i++)
        {
            var index = i;
            var item = Items[index];

            item.Init(BoosterPack.Prizes[index], () => SelectItem(index).Forget());

            var size = Mathf.Min(BoosterPack.Size, BoosterPack.Prizes.Count) - 1;

            item.transform.position = new Vector3(
                -8 + ((16/(float)(size != 0 ? size : 1) * index)), 
                item.transform.position.y, 
                item.transform.position.z);

            if(index >= BoosterPack.Size)
            {
                item.gameObject.SetActive(false);
            }
        }

        RerollButton.Init(RerollItems);
        RerollButton.gameObject.SetActive(BoosterPack.HasReroll);

        gameObject.SetActive(true);
    }
    
    private async UniTask SelectItem(int i)
    {
        gameObject.SetActive(false);
        
        //feedback visual
        await BoosterPack.Prizes[i].AddPrize();
        
        //desativa outros botoes
        InterfaceService.ScreenMouseDetector.Enable();
    }

    private void RerollItems()
    {
        //feedback visual
        //load desativando botões
        gameObject.SetActive(false);
        RerollItemsAction.Invoke();
    }
}
