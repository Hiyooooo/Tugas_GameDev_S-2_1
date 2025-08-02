
using UnityEngine;

public class Collectible : MonoBehaviour
{
private void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player"))
    {
        // Beritahu GameManager untuk menambah skor
        GameManager.instance.AddScore(1);
        Destroy(gameObject);
    }
}
}