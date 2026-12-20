using UnityEngine;

public class FryerOil : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        FryBasket basket = other.GetComponentInParent<FryBasket>();
        if (basket != null) basket.FryContents();
    }
}
