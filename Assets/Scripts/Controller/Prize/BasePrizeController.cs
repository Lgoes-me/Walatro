using UnityEngine;

public abstract class BasePrizeController : MonoBehaviour
{
    public abstract void Hide();
}

public abstract class BasePrizeController<T> : BasePrizeController where T : IPrize
{
    private T Prize { get; set; }
    
    public abstract BasePrizeController<T> Show(T prize);
}
