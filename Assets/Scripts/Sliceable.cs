using UnityEngine;

public class Sliceable : MonoBehaviour
{
    [SerializeField] GameObject[] stages;          // orden: entero, intermedios..., cortado
    [SerializeField, Min(1)] int cutsPerStage = 1; // cortes necesarios para pasar a la siguiente etapa
    [SerializeField] float cutCooldown = 0.3f;     // segundos entre cortes

    int cuts;
    float lastCutTime = -10f;

    int MaxCuts => (stages.Length - 1) * cutsPerStage;

    void Awake() => ShowStage(0);

    // Devuelve true si el corte ha contado
    public bool Slice(Vector3 knifeVelocity)
    {
        if (stages.Length < 2 || cuts >= MaxCuts) return false;
        if (Time.time - lastCutTime < cutCooldown) return false;

        lastCutTime = Time.time;
        cuts++;
        ShowStage(cuts / cutsPerStage);
        return true;
    }

    void ShowStage(int index)
    {
        for (int i = 0; i < stages.Length; i++)
            if (stages[i]) stages[i].SetActive(i == index);
    }
}
