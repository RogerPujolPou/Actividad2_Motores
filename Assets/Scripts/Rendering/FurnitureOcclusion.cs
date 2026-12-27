using UnityEngine;

public class FurnitureOcclusion : MonoBehaviour
{
    [Header("Depth References")]
    [SerializeField] Transform feetPoint;
    [SerializeField] Transform depthPoint;

    int defaultLayer;
    int occlusionLayer;

    MeshRenderer[] meshRenderers;

    private void Awake()
    {
        defaultLayer = LayerMask.NameToLayer("Default");
        occlusionLayer = LayerMask.NameToLayer("Furniture_Occlusion");

        meshRenderers = GetComponentsInChildren<MeshRenderer>();
    }

    private void LateUpdate()
    {
        if (feetPoint == null || depthPoint == null)
            return;

        int targetLayer;

        if (feetPoint.position.y > depthPoint.position.y)
        {
            targetLayer = occlusionLayer;
        }
        else
        {
            targetLayer = defaultLayer;
        }

        foreach (MeshRenderer meshRenderer in meshRenderers)
        {
            if (meshRenderer.gameObject.layer != targetLayer)
            {
                meshRenderer.gameObject.layer = targetLayer;
            }
        }
    }
}
