using UnityEngine;

public class CarneGiratoria : MonoBehaviour
{
    public float velocidad = 45f;
    public Vector3 eje = Vector3.up;

    void Update()
    {
        transform.Rotate(eje * velocidad * Time.deltaTime);
    }

}
