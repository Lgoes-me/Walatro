using UnityEngine;

[CreateAssetMenu]
public class TarotData : PrizeData<Tarot>
{
    [field: SerializeReference] private ITarotBehaviour Behaviour { get; set; }
    [field: SerializeReference] private ITarotAction Action { get; set; }

    public override Tarot ToDomain()
    {
        return new Tarot();
    }   
}