using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
   [SerializeField] private float topBound = 30f;
   [SerializeField] private float lowerBound = -10f;
    void Update()
    {
        float z = transform.position.z;
        if(z >  topBound)
        {
            Destroy(gameObject);
        }
        else if(z < lowerBound)
        {
            Debug.Log("Game Over!");
            Destroy(gameObject);
        }
    }
}
