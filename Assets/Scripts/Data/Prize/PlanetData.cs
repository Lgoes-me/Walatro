using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class TagData : PrizeData<Tag>
{
    [field: SerializeField] public GameTag GameTag { get; private set; }
    [field: SerializeField] public Texture Texture { get; private set; }
    [field: SerializeField] [field: TextArea(5,5)] private string Description { get; set; }

    public override Tag ToDomain(bool specialPrize)
    {
        return new Tag(Id, name, Texture, GameTag, Description);
    }   
}