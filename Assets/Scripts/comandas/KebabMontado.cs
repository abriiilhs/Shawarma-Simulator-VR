using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Va en el objeto KebabMuntat.
// Detecta los ingredientes colocados en los XRSocketInteractor de sus hijos.
public class KebabMontado : MonoBehaviour
{
    [Tooltip("Une como hijos los ingredientes que entren en el trigger. Desactívalo si usas sockets")]
    public bool autoAttach = false;

    public bool Consumed { get; private set; }

    // Devuelve los ingredientes de los sockets y los unidos como hijos
    public List<Ingredient> GetIngredients()
    {
        var list = new List<Ingredient>();
        foreach (var item in GetItems())
        {
            if (item.data != null) list.Add(item.data);
        }
        return list;
    }

    HashSet<IngredientItem> GetItems()
    {
        // HashSet para no contar dos veces el mismo ingrediente
        var items = new HashSet<IngredientItem>(GetComponentsInChildren<IngredientItem>());

        foreach (var socket in GetComponentsInChildren<XRSocketInteractor>())
        {
            foreach (var selected in socket.interactablesSelected)
            {
                var item = selected.transform.GetComponentInChildren<IngredientItem>();
                if (item != null) items.Add(item);
            }
        }
        return items;
    }

    // Se llama cuando el cliente lo acepta
    public void Consume()
    {
        if (Consumed) return;
        Consumed = true;

        // Los objetos de los sockets no son hijos: hay que destruirlos aparte
        foreach (var item in GetItems())
            Destroy(item.gameObject);

        Destroy(gameObject);
    }

    // --- Unión automática de ingredientes ---
    void OnTriggerEnter(Collider other) { TryAttach(other.gameObject); }
    void OnTriggerEnter2D(Collider2D other) { TryAttach(other.gameObject); }

    void TryAttach(GameObject go)
    {
        if (!autoAttach || Consumed) return;

        var item = go.GetComponentInParent<IngredientItem>();
        if (item == null || item.transform.IsChildOf(transform)) return;

        item.AttachTo(transform);
    }
}