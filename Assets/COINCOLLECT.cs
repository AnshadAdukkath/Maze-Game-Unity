using UnityEngine;

public class COINCOLLECT : MonoBehaviour
{
    public int coinValue = 5;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("Coin Collected");

            Destroy(gameObject);
        }
    }
}