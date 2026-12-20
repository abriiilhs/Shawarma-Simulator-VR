using System.Collections.Generic;
using UnityEngine;

public class MeatRoll : MonoBehaviour
{
    [SerializeField] GameObject meatPiecePrefab;      // prefab del trozo de carne
    [SerializeField] Transform spawnPoint;            // dónde aparecen los trozos
    [SerializeField, Min(1)] int piecesPerCut = 1;
    [SerializeField] float cutCooldown = 0.5f;        // segundos entre cortes
    [SerializeField] float ejectForce = 0.3f;         // empujoncito al salir
    [SerializeField, Min(1)] int maxPiecesAlive = 10; // límite de trozos a la vez

    float lastCutTime = -10f;
    readonly List<GameObject> alive = new List<GameObject>();

    // Devuelve true si el corte ha contado
    public bool Cut(Vector3 knifeVelocity)
    {
        if (meatPiecePrefab == null || spawnPoint == null)
        {
            Debug.LogWarning("MeatRoll sin prefab o spawnPoint", this);
            return false;
        }

        if (Time.time - lastCutTime < cutCooldown) return false;

        alive.RemoveAll(p => p == null);
        int free = maxPiecesAlive - alive.Count;
        if (free <= 0) return false;

        lastCutTime = Time.time;

        // Nunca crea más trozos de los que caben
        int toSpawn = Mathf.Min(piecesPerCut, free);
        for (int i = 0; i < toSpawn; i++)
        {
            Vector3 offset = Random.insideUnitSphere * 0.03f;
            GameObject piece = Instantiate(meatPiecePrefab, spawnPoint.position + offset, spawnPoint.rotation);
            alive.Add(piece);

            if (piece.TryGetComponent(out Rigidbody rb))
                rb.AddForce(spawnPoint.forward * ejectForce, ForceMode.Impulse);
        }

        Debug.Log($"{name}: corte, {alive.Count}/{maxPiecesAlive} trozos", this);
        return true;
    }
}
