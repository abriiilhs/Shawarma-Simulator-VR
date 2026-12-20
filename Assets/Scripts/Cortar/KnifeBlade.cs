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
        if (velocity.magnitude < minCutSpeed) return;

        bool cutCounted = false;

        Sliceable sliceable = other.GetComponentInParent<Sliceable>();
        if (sliceable != null)
        {
            cutCounted = sliceable.Slice(velocity);
        }
        else
        {
            MeatRoll roll = other.GetComponentInParent<MeatRoll>();
            if (roll != null) cutCounted = roll.Cut(velocity);
        }
    }

}