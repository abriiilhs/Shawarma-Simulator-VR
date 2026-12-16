using UnityEngine;

public class KnifeBlade : MonoBehaviour
{
    [SerializeField] float minCutSpeed = 0.8f; // m/s

    Vector3 lastPos;
    Vector3 velocity;

    void Start() => lastPos = transform.position;

    void FixedUpdate()
    {
        velocity = (transform.position - lastPos) / Time.fixedDeltaTime;
        lastPos = transform.position;
    }

    void OnTriggerEnter(Collider other)
    {
        Sliceable sliceable = other.GetComponentInParent<Sliceable>();
        if (sliceable == null) return;

        if (velocity.magnitude < minCutSpeed) return; // evita cortar al apoyar el cuchillo

        sliceable.Slice(velocity);
    }
}