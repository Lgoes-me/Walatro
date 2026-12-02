using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;
using DG.Tweening;

public class TagPrizeController : MonoBehaviour
{
    [field: SerializeField] private Material Material { get; set; }
    [field: SerializeField] private MeshRenderer MeshRenderer { get; set; }

    private Tag Tag { get; set; }

    private static readonly int BaseMapID = Shader.PropertyToID("Base_Map");
    
    public TagPrizeController Init(Tag tag)
    {
        Tag = tag;
        
        var instancedDecalMaterial = new Material(Material);
        instancedDecalMaterial.SetTexture(BaseMapID, Tag.Texture); 

        var materials = new Material[1]
         {
            instancedDecalMaterial
        };

        MeshRenderer.materials = materials;

        gameObject.SetActive(true);

        return this;
    }

    public void Hide()
    {
        foreach(var material in MeshRenderer.materials)
        {
            Destroy(material);
        }

        Tag = null;
        
        Destroy(this.gameObject);
    }
}
