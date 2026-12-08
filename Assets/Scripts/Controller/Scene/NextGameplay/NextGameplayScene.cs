using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class NextGameplayScene : BaseScene<NextGameplaySceneData>
{
    [field: SerializeField] private GameObject Spinner { get; set; }
    [field: SerializeField] private GameObject Info { get; set; }
    [field: SerializeField] private Button NextButton { get; set; }

    protected override async void Init()
    {
        Info.SetActive(false);
        Spinner.SetActive(true);

        await Application.GetService<EnvironmentService>().GivePrize(Data.BoosterPack);

        Info.SetActive(true);
        Spinner.SetActive(false);

        NextButton.onClick.RemoveAllListeners();
        NextButton.onClick.AddListener(() => Next().Forget());
    }

    private async UniTask Next()
    {
        var boosterPack = await Application.Instance.GetService<PrizeService>().CreateBoosterPack();
        await Application.GetService<SceneService>().OpenScene(new GameplaySceneData(boosterPack));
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