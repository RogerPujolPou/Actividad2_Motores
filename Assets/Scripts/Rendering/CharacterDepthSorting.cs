using UnityEngine;

public class CharacterDepthSorting : MonoBehaviour
{
    [Header("Depth References")]
    [SerializeField] Transform feetPoint;
    [SerializeField] SpriteRenderer spriteRenderer;

    [Header("Sorting Settings")]
    [SerializeField] int baseOrder = 10000;
    [SerializeField] int sortingPrecision = 100;

    private void LateUpdate()
    {
        if (feetPoint == null || spriteRenderer == null)
            return;

        int sortingOrder = baseOrder -
            Mathf.RoundToInt(feetPoint.position.y * sortingPrecision);

        spriteRenderer.sortingOrder =
            Mathf.Clamp(sortingOrder, 3, 32767);
    }
}
