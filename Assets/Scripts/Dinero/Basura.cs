using UnityEngine;
using UnityEngine.UI;

public class Basura : MonoBehaviour
{
  
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Deletable"))
        {
            Destroy(other.gameObject);
        }
        
    }

}
