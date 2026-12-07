using System;
using UnityEngine;

public interface ITarotAction : IComponentData
{
    
}

[Serializable]
public class DeleteGame : ITarotAction
{
    
}

[Serializable]
public class DuplicateGame : ITarotAction
{
    
}