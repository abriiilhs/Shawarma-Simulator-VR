using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

[RequireComponent(typeof(XRSocketInteractor))]
public class LockInSocket : MonoBehaviour
{
    XRSocketInteractor socket;

    void Awake() => socket = GetComponent<XRSocketInteractor>();
    void OnEnable() => socket.selectEntered.AddListener(Lock);
    void OnDisable() => socket.selectEntered.RemoveListener(Lock);

    void Lock(SelectEnterEventArgs args)
    {
        if (args.interactableObject is not XRBaseInteractable item) return;

        // Quita solo Default, conservando la capa propia del ingrediente
        item.interactionLayers = item.interactionLayers & ~InteractionLayerMask.GetMask("Default");

        // Evita que el ingrediente empuje al kebab (solo colliders sólidos, no triggers)
        XRGrabInteractable kebab = GetComponentInParent<XRGrabInteractable>();
        if (kebab != null)
        {
            foreach (Collider itemCol in item.GetComponentsInChildren<Collider>())
            {
                if (itemCol.isTrigger) continue;

                foreach (Collider kebabCol in kebab.colliders)
                {
                    if (kebabCol == null || kebabCol.isTrigger) continue;
                    Physics.IgnoreCollision(itemCol, kebabCol);
                }
            }
        }

        Debug.Log($"{name} locked {item.name}", item);
    }
}