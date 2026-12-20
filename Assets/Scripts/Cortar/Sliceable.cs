using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Sliceable : MonoBehaviour
{
    [SerializeField] GameObject whole;
    [SerializeField] GameObject half;
    [SerializeField] GameObject sliced;   // las tiras crudas
    [SerializeField] float cutCooldown = 0.3f;

    [Header("Opcional")]
    [Tooltip("Interaction Layer que se añade al terminar de cortar (ej. Patata). Vacío = no hace nada")]
    [SerializeField] string layerWhenFullySliced = "";

    int stage; // 0 = entero, 1 = medio, 2 = cortado en tiras
    float lastCutTime = -10f;
    bool locked;

    public bool IsFullySliced => stage >= 2;

    void Awake() => ShowStage(0);

    public bool Slice(Vector3 knifeVelocity)
    {
        if (locked || stage >= 2) return false;
        if (Time.time - lastCutTime < cutCooldown) return false;

        lastCutTime = Time.time;
        stage++;
        ShowStage(stage);

        if (stage >= 2) OnFullySliced();
        return true;
    }

    // Lo llama Friable: oculta todas las etapas y ya no deja cortar más
    public void HideAllStages()
    {
        locked = true;
        whole.SetActive(false);
        half.SetActive(false);
        sliced.SetActive(false);
    }

    void OnFullySliced()
    {
        if (string.IsNullOrEmpty(layerWhenFullySliced)) return;

        XRGrabInteractable grab = GetComponentInChildren<XRGrabInteractable>();
        if (grab == null) return;

        int layer = InteractionLayerMask.NameToLayer(layerWhenFullySliced);
        if (layer < 0)
        {
            Debug.LogWarning($"No existe la Interaction Layer '{layerWhenFullySliced}'", this);
            return;
        }

        // Conserva las capas que ya tenía y añade la nueva
        grab.interactionLayers = grab.interactionLayers.value | (1 << layer);
    }

    void ShowStage(int s)
    {
        whole.SetActive(s == 0);
        half.SetActive(s == 1);
        sliced.SetActive(s == 2);
    }
}