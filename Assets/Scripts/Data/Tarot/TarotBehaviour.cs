using System;
using UnityEngine;

public interface ITarotBehaviour : IComponentData
{
    
}

[Serializable]
public class LookAtDeckAndChooseGame : ITarotBehaviour
{
    
}

[Serializable]
public class RandomGame : ITarotBehaviour
{
    
}

[Serializable]
public class ChooseBetweenXRandomGames : ITarotBehaviour
{
    [field: SerializeField] private int Cards { get; set; }
}

[Serializable]
public class DoEffect : ITarotBehaviour
{

}