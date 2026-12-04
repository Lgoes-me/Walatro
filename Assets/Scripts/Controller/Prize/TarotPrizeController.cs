using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;
using DG.Tweening;

public class TarotPrizeController : BasePrizeController<Tarot>
{
    private Tarot Tarot { get; set; }
    
    public override BasePrizeController<Tarot> Show(Tarot tarot)
    {
        Tarot = tarot;
        gameObject.SetActive(true);

        return this;
    }

    public override void Hide()
    {
        Tarot = null;
        
        Destroy(this.gameObject);
    }
}
