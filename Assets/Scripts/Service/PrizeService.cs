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
    
    public async UniTask<BoosterPack> CreateBoosterPack(bool challengeMode)
    {
        var sizeRarities = new Dictionary<int, int>()
        {
            { 3, 70 },
            { 5, 10 * (challengeMode ? 3 : 1) },
        };
        
        var prizeTypeRarities = new Dictionary<PrizeType, int>()
        {
            { PrizeType.Modifier, 60 * (challengeMode ? 2 : 1)},
            { PrizeType.Item, 30 * (challengeMode ? 2 : 1) },
            { PrizeType.GameDisc, 40 },
            { PrizeType.Tarot, 40 },
            { PrizeType.Tag, 20 },
        };

        var boosterPack = new BoosterPack(
            RandomService.RandomWeightedValue<int>(sizeRarities) + PlayerService.GetStat(Stat.ExtraBoosterSize),
            RandomService.RandomWeightedValue<PrizeType>(prizeTypeRarities),
            PlayerService.GetStat(Stat.Reroll) > 0 
        );

        var prize = await GetPrizeItems(boosterPack.PrizeType);

        boosterPack.SetPrizes(prize);

        return boosterPack;
    }

    public BoosterPack CreateTarotOptions(int size, Tarot tarot)
    {
        var prizes = new List<IPrize>();

        var boosterPack = new BoosterPack(
            size,
            PrizeType.TarotOption,
            PlayerService.GetStat(Stat.Reroll) > 0 
        );

        var games = RandomService.RandomNonRepeatingList(GameDiscService.Games, 6);

        foreach (var game in games)
        {
            prizes.Add(new OwnedGameDisc(game, tarot));
        }

        boosterPack.SetPrizes(prizes);

        return boosterPack;
    }
    
    public async UniTask<List<IPrize>> GetPrizeItems(PrizeType prizeType)
    {
        return prizeType switch
        {
            PrizeType.Modifier => await GetPrizes<ModifierDataAssetReference, ModifierData, Modifier>(ContentService.Modifiers, ModifierService.Modifiers),
            PrizeType.Item => await GetPrizes<ItemDataAssetReference, ItemData, Item>(ContentService.Items, PlayerService.Items),
            PrizeType.GameDisc => await GetPrizes<GameDiscDataAssetReference, GameDiscData, GameDisc>(ContentService.GameDiscs, new List<GameDisc>()),
            PrizeType.Tarot => await GetPrizes<TarotDataAssetReference, TarotData, Tarot>(ContentService.Tarots, new List<Tarot>()),
            PrizeType.Tag => await GetPrizes<TagDataAssetReference, TagData, Tag>(ContentService.Tags, new List<Tag>()),
            _ => new List<IPrize>(),
        };
    }

    private async UniTask<List<IPrize>> GetPrizes<T1, T2, T3>(List<T1> contentList, List<T3> toRemove) 
        where T1 : BasePrizeDataAssetReference<T2, T3>
        where T2 : PrizeData<T3>
        where T3 : IPrize
    {
        var prizeList = new List<T1>(contentList);
        var contentToRemove = new List<T1>();
        var prizeTasks = new List<UniTask<T2>>();
        var prizes = new List<IPrize>();

        foreach (var item in prizeList)
        {
            foreach (var prize in toRemove)
            {
                if (prize.Id != item.PrizeId)
                    continue;

                contentToRemove.Add(item);
                break;      
            }
        }

        foreach (var element in contentToRemove)
        {
            prizeList.Remove(element);
        }

        var prizeDataAssets = RandomService.RandomNonRepeatingList(prizeList, 6);

        foreach (var prizeDataAsset in prizeDataAssets)
        {
            prizeTasks.Add(prizeDataAsset.LoadAssetAsyncIfValid());
        }

        var loadedDatas = await UniTask.WhenAll(prizeTasks);
        
        foreach (var prizeData in loadedDatas)
        {
            if (prizeData == null)
                continue;

            var prize = prizeData.ToDomain();
            prizes.Add(prize);
        }

        return prizes;
    }
}