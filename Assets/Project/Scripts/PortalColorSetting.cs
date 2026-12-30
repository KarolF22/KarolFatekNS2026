using UnityEngine;

public class PortalColorSetting : MonoBehaviour
{
    [SerializeField] private Color portalColor;
    [SerializeField] private GameObject[] portalEffectArray;
    
    private static readonly int OuterColor = Shader.PropertyToID("_OuterColor");
    private static readonly int OuterGlowColor = Shader.PropertyToID("_OuterGlowColor");
    

    private void Start()
    {
        foreach (var portal in portalEffectArray)
        {
            portal.GetComponent<MeshRenderer>().material.SetColor(OuterColor, portalColor);
            portal.GetComponent<MeshRenderer>().material.SetColor(OuterGlowColor, portalColor);
        }
    }
}
