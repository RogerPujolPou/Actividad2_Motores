using UnityEngine;

public class ButtonInteraction : MonoBehaviour, InterfaceInteractable
{
    [Header("Visual Settings")]
    [SerializeField] Renderer buttonRenderer;
    [SerializeField] Color activatedColor = Color.green;

    private bool isActivated = false;

    public void Interact()
    {
        if (isActivated)
            return;

        isActivated = true;

        buttonRenderer.material.color = activatedColor;

        Debug.Log("Botón activado: " + gameObject.name);
    }
}