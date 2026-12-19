using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;
using Cysharp.Threading.Tasks;

public class EnvironmentService: MonoBehaviour, IService, IOnGameOver
{
    [field: SerializeField]
    private PrizeManager PrizeManager { get; set; }

    [field: SerializeField] 
    public DecalManager DecalManager { get; set; }

    [field: SerializeField] 
    public ItemManager ItemManager { get; set; }

    [field: SerializeField] 
    public TagManager TagManager { get; set; }

    [field: SerializeField] 
    public GameDiscManager GameDiscManager { get; set; }

    public UniTask OnGameOver()
    {
        GameDiscManager.HideAll();
        DecalManager.HideAll();
        ItemManager.HideAll();
        TagManager.HideAll();
        return UniTask.CompletedTask;
    }

    public async UniTask GivePrize(BoosterPack boosterPack)
    {
        await PrizeManager.Show(boosterPack, RerollItems);

        async void RerollItems()
        {
            var prizes = await Application.Instance.GetService<PrizeService>().GetPrizeItems(boosterPack.PrizeType, boosterPack.SpecialEdition);
            boosterPack.SetPrizes(prizes);
            boosterPack.UseReroll();
            await PrizeManager.Show(boosterPack, RerollItems);
        }
    }
    
    public async UniTask ShowTarotOptions(BoosterPack boosterPack, Tarot tarot)
    {
        await PrizeManager.Show(boosterPack, RerollItems);

        async void RerollItems()
        {
            var prizes = new List<IPrize>();

            var games = Application.Instance.GetService<RandomService>().RandomNonRepeatingList(Application.Instance.GetService<GameDiscService>().Games, 6, boosterPack.SpecialEdition);
            boosterPack.SetPrizes(prizes);

            foreach (var game in games)
            {
                prizes.Add(new OwnedGameDisc(game, tarot));
            }

            boosterPack.SetPrizes(prizes);
            boosterPack.UseReroll();
            await PrizeManager.Show(boosterPack, RerollItems);
        }
    }
}