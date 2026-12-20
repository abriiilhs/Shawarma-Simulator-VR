using UnityEngine;

[RequireComponent(typeof(Sliceable))]
public class Friable : MonoBehaviour
{
    [SerializeField] GameObject fried;   // modelo de las tiras fritas

    Sliceable sliceable;

    public bool IsFried { get; private set; }

    void Awake()
    {
        sliceable = GetComponent<Sliceable>();
        fried.SetActive(false);
    }

    public void Fry()
    {
        if (IsFried) return;
        if (!sliceable.IsFullySliced) return;   // solo se fríen las tiras

        IsFried = true;
        sliceable.HideAllStages();
        fried.SetActive(true);

        // Solo cuenta como patatas para el cliente una vez fritas
        if (GetComponent<ExtraProduct>() == null)
            gameObject.AddComponent<ExtraProduct>().type = ExtraType.Patatas;
    }
}
