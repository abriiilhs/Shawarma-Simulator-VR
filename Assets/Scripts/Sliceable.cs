using UnityEngine;

public class Sliceable : MonoBehaviour
{
    [SerializeField] GameObject whole;
    [SerializeField] GameObject half;
    [SerializeField] GameObject sliced;
    [SerializeField] float cutCooldown = 0.3f; // segundos entre cortes

    int stage; // 0 = entero, 1 = medio, 2 = cortado
    float lastCutTime = -10f;

    void Awake() => ShowStage(0);

    // Devuelve true si el corte ha contado
    public bool Slice(Vector3 knifeVelocity)
    {
        if (stage >= 2) return false;
        if (Time.time - lastCutTime < cutCooldown) return false;

        lastCutTime = Time.time;
        stage++;
        ShowStage(stage);
        return true;
    }

    void ShowStage(int s)
    {
        whole.SetActive(s == 0);
        half.SetActive(s == 1);
        sliced.SetActive(s == 2);
    }
}
