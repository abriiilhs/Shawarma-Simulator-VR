using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class FryBasket : MonoBehaviour
{
    [SerializeField] XRSocketInteractor[] slots;

    void Awake()
    {
        if (slots == null || slots.Length == 0)
            slots = GetComponentsInChildren<XRSocketInteractor>();
    }

    // Fríe todo lo que haya encajado en los sockets
    public void FryContents()
    {
        foreach (XRSocketInteractor slot in slots)
        {
            foreach (var interactable in slot.interactablesSelected)
            {
                Friable friable = interactable.transform.GetComponentInParent<Friable>();
                if (friable != null) friable.Fry();
            }
        }
    }
}
