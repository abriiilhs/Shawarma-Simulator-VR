using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[System.Serializable]
public class FoodSlot
{
    public string name;                 // solo para ordenar la lista en el Inspector
    public GameObject prefab;
    public Transform spawnPoint;
    public float respawnDelay = 3f;     // segundos desde que lo coges hasta que sale otro
}

public class FoodSpawnManager : MonoBehaviour
{
    [SerializeField] List<FoodSlot> foods = new List<FoodSlot>();

    void Start()
    {
        foreach (FoodSlot slot in foods)
            Spawn(slot);
    }

    void Spawn(FoodSlot slot)
    {
        if (slot.prefab == null || slot.spawnPoint == null)
        {
            Debug.LogWarning($"FoodSlot '{slot.name}' sin prefab o spawnPoint", this);
            return;
        }

        GameObject food = Instantiate(slot.prefab, slot.spawnPoint.position, slot.spawnPoint.rotation);

        XRGrabInteractable grab = food.GetComponentInChildren<XRGrabInteractable>();
        if (grab == null)
        {
            Debug.LogWarning($"El prefab '{slot.prefab.name}' no tiene XR Grab Interactable", this);
            return;
        }

        // Solo la primera vez que se coge: pide el relevo y se desuscribe
        UnityAction<SelectEnterEventArgs> onGrab = null;
        onGrab = args =>
        {
            grab.selectEntered.RemoveListener(onGrab);
            StartCoroutine(RespawnAfterDelay(slot));
        };
        grab.selectEntered.AddListener(onGrab);
    }

    IEnumerator RespawnAfterDelay(FoodSlot slot)
    {
        yield return new WaitForSeconds(slot.respawnDelay);
        Spawn(slot);
    }
}
