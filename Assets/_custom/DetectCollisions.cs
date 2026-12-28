using UnityEngine;

public class DetectColllisions : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Projectile"))
        {
            return;
        }

        Destroy(other.gameObject);
        Destroy(gameObject);

    }
}