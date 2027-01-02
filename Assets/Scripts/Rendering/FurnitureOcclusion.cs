using UnityEngine;

// Ajusta la oclusión de los muebles 3D respecto al jugador comparando sus posiciones Y.
public class FurnitureOcclusion : MonoBehaviour
{
    // feetPoint representa los pies del jugador y depthPoint la referencia de profundidad del mueble.
    [Header("Depth References")]
    [SerializeField] Transform feetPoint;
    [SerializeField] Transform depthPoint;

    // Índices de las capas normales y de oclusión que utiliza la configuración del renderer.
    int defaultLayer;
    int occlusionLayer;

    // Guardamos las mallas del mueble para cambiar la capa de todas ellas juntas.
    MeshRenderer[] meshRenderers;

    private void Awake()
    {
        // Obtenemos los índices de las capas a partir de sus nombres en Unity.
        defaultLayer = LayerMask.NameToLayer("Default");
        occlusionLayer = LayerMask.NameToLayer("Furniture_Occlusion");

        // Buscamos los MeshRenderer del objeto y de sus hijos activos.
        meshRenderers = GetComponentsInChildren<MeshRenderer>();

        // Localizamos automáticamente el punto de los pies mediante el tag PlayerFeet.
        GameObject playerFeet = GameObject.FindWithTag("PlayerFeet");

        if (playerFeet != null)
        {
            feetPoint = playerFeet.transform;
        }
        else
        {
            Debug.LogError("No se ha encontrado el PlayerFeet.");
        }
    }

    // Revisamos la profundidad después de que se haya actualizado el movimiento del jugador.
    private void LateUpdate()
    {
        // No podemos comparar posiciones si alguna referencia no está asignada.
        if (feetPoint == null || depthPoint == null)
            return;

        int targetLayer;

        // Si el jugador está más arriba que el punto del mueble, este pasa a la capa de oclusión; si no, vuelve a Default.
        if (feetPoint.position.y > depthPoint.position.y)
        {
            targetLayer = occlusionLayer;
        }
        else
        {
            targetLayer = defaultLayer;
        }

        // Aplicamos la capa a cada malla solo cuando es distinta, sin modificar la posición del objeto ni sus materiales.
        foreach (MeshRenderer meshRenderer in meshRenderers)
        {
            if (meshRenderer.gameObject.layer != targetLayer)
            {
                meshRenderer.gameObject.layer = targetLayer;
            }
        }


    }
}
