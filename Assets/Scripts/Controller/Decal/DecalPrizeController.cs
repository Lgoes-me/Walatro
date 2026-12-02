using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;
using DG.Tweening;

public class DecalPrizeController : MonoBehaviour
{
    [field: SerializeField] private Material Material { get; set; }
    [field: SerializeField] private MeshRenderer MeshRenderer { get; set; }

    private Modifier Modifier { get; set; }

    private static readonly int BaseMapID = Shader.PropertyToID("Base_Map");
    
    public DecalPrizeController Init(Modifier modifier)
    {
        Modifier = modifier;
        
        var instancedDecalMaterial = new Material(Material);
        instancedDecalMaterial.SetTexture(BaseMapID, Modifier.Texture); 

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

        Modifier = null;
        
        Destroy(this.gameObject);
    }
}
