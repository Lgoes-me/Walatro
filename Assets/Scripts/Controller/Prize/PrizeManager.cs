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
    
    private UniTaskCompletionSource TaskCompletionSource { get; set; }

    public UniTask Show(BoosterPack boosterPack, Action rerollItems)
    {
        foreach(var item in Items)
        {
            item.gameObject.SetActive(true);
        }

        GameSaveService = Application.Instance.GetService<GameSaveService>();
        PrizeService = Application.Instance.GetService<PrizeService>();
        InterfaceService = Application.Instance.GetService<InterfaceService>();

        BoosterPack = boosterPack;
        RerollItemsAction = rerollItems;
        TaskCompletionSource ??= new UniTaskCompletionSource();

        InterfaceService.ScreenMouseDetector.Disable();
        
        for (int i = 0; i < Items.Count && i < BoosterPack.Prizes.Count; i++)
        {
            var index = i;
            var item = Items[index];

            item.Init(BoosterPack.Prizes[index], () => SelectItem(index).Forget());

            var size = Mathf.Min(BoosterPack.Size, BoosterPack.Prizes.Count) - 1;

            item.transform.position = new Vector3(
                size != 0 ? (-8 + (index == 0 ? 0 : (16/(float)(index)))) : 0, 
                item.transform.position.y, 
                item.transform.position.z);

            if(index > size)
            {
                item.gameObject.SetActive(false);
            }
        }

        RerollButton.Init(RerollItems);
        RerollButton.gameObject.SetActive(BoosterPack.HasReroll);

        gameObject.SetActive(true);

        return TaskCompletionSource.Task;
    }
    
    private async UniTask SelectItem(int i)
    {
        foreach(var item in Items)
        {
            item.gameObject.SetActive(false);
        }

        gameObject.SetActive(false);

        //feedback visual
        await BoosterPack.Prizes[i].AddPrize();
        
        //desativa outros botoes
        CloseModal();
        InterfaceService.ScreenMouseDetector.Enable();
    }

    private void RerollItems()
    {
        //feedback visual
        //load desativando botões
        gameObject.SetActive(false);
        RerollItemsAction?.Invoke();
    }
    
    protected void CloseModal()
    {
        TaskCompletionSource?.TrySetResult();
        TaskCompletionSource = null;
    }
}
