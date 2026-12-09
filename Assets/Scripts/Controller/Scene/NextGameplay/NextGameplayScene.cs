using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NextGameplayScene : BaseScene<NextGameplaySceneData>
{
    [field: SerializeField] private GameObject Spinner { get; set; }
    [field: SerializeField] private GameObject Info { get; set; }

    [field: SerializeField] private TMP_Text EasyScoreText { get; set; }
    [field: SerializeField] private TMP_Text HardScoreText { get; set; }

    [field: SerializeField] private TMP_Text EasyPrizeText { get; set; }
    [field: SerializeField] private TMP_Text HardPrizeText { get; set; }

    [field: SerializeField] private Button EasyNextButton { get; set; }
    [field: SerializeField] private Button HardNextButton { get; set; }

    protected override async void Init()
    {
        Info.SetActive(false);
        Spinner.SetActive(true);
        
        if (Data.BoosterPack != null)
        {
            await Application.Instance.GetService<EnvironmentService>().GivePrize(Data.BoosterPack);
        }

        await Application.Instance.OnShopEnter();

        Info.SetActive(true);
        Spinner.SetActive(false);

        var easyBoosterPack = await Application.Instance.GetService<PrizeService>().CreateBoosterPack(false);
        var hardBoosterPack = await Application.Instance.GetService<PrizeService>().CreateBoosterPack(true);

        EasyScoreText.text = $"Score: {Application.Instance.GetService<GameplayService>().GetNextScore(false)}";
        EasyPrizeText.text = $"Prize: \n{(easyBoosterPack.Size < 4 ? "Small" : "Big")} {easyBoosterPack.PrizeType} Pack";

        HardScoreText.text = $"Score: {Application.Instance.GetService<GameplayService>().GetNextScore(true)}";
        HardPrizeText.text = $"Prize: \n{(hardBoosterPack.Size < 4 ? "Small" : "Big")} {hardBoosterPack.PrizeType} Pack";

        EasyNextButton.onClick.RemoveAllListeners();
        EasyNextButton.onClick.AddListener(() => Next(easyBoosterPack, false).Forget());

        HardNextButton.onClick.RemoveAllListeners();
        HardNextButton.onClick.AddListener(() => Next(hardBoosterPack, true).Forget());
    }

    private async UniTask Next(BoosterPack bootsterPack, bool challengeMode)
    {
        await Application.GetService<SceneService>().OpenScene(new GameplaySceneData(bootsterPack, challengeMode));
    }
}

public class NextGameplaySceneData : BaseSceneData
{
    public override string SceneName => "NextGameplay";

    public BoosterPack BoosterPack { get; set; }

    public NextGameplaySceneData(BoosterPack boosterPack)
    {
        BoosterPack = boosterPack;
    }
}