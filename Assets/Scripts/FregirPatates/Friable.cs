using System.Collections;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Sliceable))]
public class Friable : MonoBehaviour
{
    [Header("Tiempo (segundos)")]
    [Tooltip("Tiempo que el objeto tarda en freirse")]
    public float FryTime = 3f;
    [SerializeField] private UnityEvent onTimerFinished;

    [SerializeField] GameObject fried;   // modelo de las tiras fritas

    Sliceable sliceable;
    bool isFrying;

    public bool IsFried { get; private set; }

    void Awake()
    {
        sliceable = GetComponent<Sliceable>();
        fried.SetActive(false);
    }

    public void Fry()
    {
        if (IsFried || isFrying) return;
        if (!sliceable.IsFullySliced) return;   // solo se fríen las tiras

        StartCoroutine(FryRoutine());   // aquí empieza el timer
    }

    IEnumerator FryRoutine()
    {
        isFrying = true;
        yield return new WaitForSeconds(FryTime);   // espera FryTime segundos
        isFrying = false;

        IsFried = true;
        sliceable.HideAllStages();
        fried.SetActive(true);

        // Solo cuenta como patatas para el cliente una vez fritas
        if (GetComponent<ExtraProduct>() == null)
            gameObject.AddComponent<ExtraProduct>().type = ExtraType.Patatas;

        onTimerFinished?.Invoke();
    }
}