using UnityEngine;

public class Bomb : MonoBehaviour
{
    bool touched = false;

    public AudioClip badSound;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something touched bomb");

        if(other.CompareTag("Player") && !touched)
        {
            touched = true;

            Debug.Log("Bomb Activated");

            if(badSound != null)
            {
                AudioSource.PlayClipAtPoint(
                    badSound,
                    transform.position
                );
            }

            ScoreManager.instance.AddScore(-5);
        }
    }
}