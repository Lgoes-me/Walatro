using System.Collections.Generic;

public class BoosterPack
{
    public List<IPrize> Prizes { get; set; }
    public int Size { get; set; }
    public PrizeType PrizeType { get; set; }
    public bool HasReroll { get; set; }
    public bool SpecialEdition { get; set; }
    
    public BoosterPack(int size, PrizeType prizeType, bool hasReroll, bool specialEdition)
    {
        Prizes = new List<IPrize>();
        Size = size;
        PrizeType = prizeType;
        HasReroll = hasReroll;
        SpecialEdition = specialEdition;
    }

    public void SetPrizes(List<IPrize> prizes)
    {
        Prizes = prizes;
    }

    public void UseReroll()
    {
        HasReroll = false;
    }
}

public enum PrizeType
{
    Modifier,
    Item,
    GameDisc,
    Tarot,
    Tag,
    TarotOption
}