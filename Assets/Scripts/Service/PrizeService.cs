using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;

public class PrizeService : IService, IPreparable
{
    private GameSaveService GameSaveService { get; set; }
    private RandomService RandomService { get; set; }
    private ContentService ContentService { get; set; }
    private GameDiscService GameDiscService { get; set; }
    private ModifierService ModifierService { get; set; }
    private PlayerService PlayerService { get; set; }

    public UniTask Prepare()
    {
        var application = Application.Instance;
        GameSaveService = application.GetService<GameSaveService>();
        RandomService = application.GetService<RandomService>();
        ContentService = application.GetService<ContentService>();
        GameDiscService = application.GetService<GameDiscService>();
        ModifierService = application.GetService<ModifierService>();
        PlayerService = application.GetService<PlayerService>();

        return UniTask.CompletedTask;
    }
    
    public async UniTask<BoosterPack> CreateBoosterPack(bool specialPrize)
    {
        var sizeRarities = new Dictionary<int, int>()
        {
            { 3, 70 },
            { 5, specialPrize ? 30 : 10 },
        };
        
        var prizeTypeRarities = new Dictionary<PrizeType, int>()
        {
            { PrizeType.Item, specialPrize ? 20 : 0 },
            { PrizeType.Modifier, specialPrize ? 60 : 20},
            { PrizeType.Tarot, specialPrize ? 40 : 40},
            { PrizeType.GameDisc, specialPrize ? 20 : 40},
            { PrizeType.Tag, specialPrize ? 0 : 20},
        };

        var boosterPack = new BoosterPack(
            RandomService.RandomElement(sizeRarities) + PlayerService.GetStat(Stat.ExtraBoosterSize),
            RandomService.RandomElement(prizeTypeRarities),
            PlayerService.GetStat(Stat.Reroll) > 0,
            specialPrize
        );

        var prize = await GetPrizeItems(boosterPack.PrizeType, specialPrize);

        boosterPack.SetPrizes(prize);

        return boosterPack;
    }

    public BoosterPack CreateTarotOptions(int size, Tarot tarot)
    {
        var prizes = new List<IPrize>();

        var boosterPack = new BoosterPack(
            size,
            PrizeType.TarotOption,
            PlayerService.GetStat(Stat.Reroll) > 0,
            false
        );

        var games = RandomService.RandomNonRepeatingList(GameDiscService.Games, 6);

        foreach (var game in games)
        {
            prizes.Add(new OwnedGameDisc(game, tarot));
        }

        boosterPack.SetPrizes(prizes);

        return boosterPack;
    }
    
    public async UniTask<List<IPrize>> GetPrizeItems(PrizeType prizeType, bool specialPrize)
    {
        return prizeType switch
        {
            PrizeType.Modifier => await GetPrizes<ModifierDataAssetReference, ModifierData, Modifier>(ContentService.Modifiers, ModifierService.Modifiers, specialPrize),
            PrizeType.Item => await GetPrizes<ItemDataAssetReference, ItemData, Item>(ContentService.Items, PlayerService.Items, specialPrize),
            PrizeType.GameDisc => await GetPrizes<GameDiscDataAssetReference, GameDiscData, GameDisc>(ContentService.GameDiscs, new List<GameDisc>(), specialPrize),
            PrizeType.Tarot => await GetPrizes<TarotDataAssetReference, TarotData, Tarot>(ContentService.Tarots, new List<Tarot>(), specialPrize),
            PrizeType.Tag => await GetPrizes<TagDataAssetReference, TagData, Tag>(ContentService.Tags, new List<Tag>(), specialPrize),
            _ => new List<IPrize>(),
        };
    }
    
    private UniTask<List<IPrize>> GetPrizes<T1, T2, T3>(Dictionary<T1, Rarity> contentDict, List<T3> toRemove, bool specialPrize)
        where T1 : BasePrizeDataAssetReference<T2, T3>
        where T2 : PrizeData<T3>
        where T3 : IPrize
    {
        var prizeDict = new Dictionary<T1, Rarity>(contentDict);
        var keysToRemove = new List<T1>();

        foreach (var prize in toRemove)
        {
            foreach (var item in prizeDict)
            {
                if (prize.Id == item.Key.PrizeId)
                {
                    keysToRemove.Add(item.Key);
                    break;
                }
            }
        }

        foreach (var key in keysToRemove)
        {
            prizeDict.Remove(key);
        }

        var selectedAssets = RandomService.RandomNonRepeatingList(prizeDict, 6, specialPrize);
        return LoadPrizesAsync<T1, T2, T3>(selectedAssets, specialPrize);
    }

    private UniTask<List<IPrize>> GetPrizes<T1, T2, T3>(List<T1> contentList, List<T3> toRemove, bool specialPrize)
        where T1 : BasePrizeDataAssetReference<T2, T3>
        where T2 : PrizeData<T3>
        where T3 : IPrize
    {
        var prizeList = new List<T1>(contentList);

        foreach (var prize in toRemove)
        {
            for (int i = prizeList.Count - 1; i >= 0; i--)
            {
                if (prize.Id == prizeList[i].PrizeId)
                {
                    prizeList.RemoveAt(i);
                    break;
                }
            }
        }

        var selectedAssets = RandomService.RandomNonRepeatingList(prizeList, 6, specialPrize);
        
        return LoadPrizesAsync<T1, T2, T3>(selectedAssets, specialPrize);
    }

    private async UniTask<List<IPrize>> LoadPrizesAsync<T1, T2, T3>(IEnumerable<T1> prizeDataAssets, bool specialPrize)
        where T1 : BasePrizeDataAssetReference<T2, T3>
        where T2 : PrizeData<T3>
        where T3 : IPrize
    {
        var prizeTasks = new List<UniTask<T2>>();
        foreach (var prizeDataAsset in prizeDataAssets)
        {
            prizeTasks.Add(prizeDataAsset.LoadAssetAsyncIfValid());
        }

        var loadedDatas = await UniTask.WhenAll(prizeTasks);
        var prizes = new List<IPrize>(loadedDatas.Length);

        foreach (var prizeData in loadedDatas)
        {
            if (prizeData != null)
            {
                prizes.Add(prizeData.ToDomain(specialPrize));
            }
        }

        return prizes;
    }

}