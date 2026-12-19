using UnityEngine;

[CreateAssetMenu]
public class TarotData : PrizeData<Tarot>
{
    [field: SerializeField] public Texture Texture { get; private set; }
    [field: SerializeReference] private ITarotBehaviour Behaviour { get; set; }
    [field: SerializeReference] private ITarotAction Action { get; set; }
    [field: SerializeField] [field: TextArea(5,5)] private string Description { get; set; }

    public override Tarot ToDomain(bool specialPrize)
    {
        return new Tarot(Id, name, Texture, Behaviour, Action, Description);
    }   
}