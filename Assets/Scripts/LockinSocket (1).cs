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

        // Remove only Default, keeping the ingredient's own layer
        item.interactionLayers = item.interactionLayers & ~InteractionLayerMask.GetMask("Default");

        // Stop the ingredient physically pushing against the kebab
        var kebab = GetComponentInParent<XRGrabInteractable>();
        if (kebab != null)
        {
            foreach (var itemCol in item.GetComponentsInChildren<Collider>())
                foreach (var kebabCol in kebab.colliders)
                    Physics.IgnoreCollision(itemCol, kebabCol);
        }

        Debug.Log($"{name} locked {item.name}", item);
    }
}
