using UnityEngine;

public class FinishGame : MonoBehaviour
{
    public GameObject gameOverText;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            gameOverText.SetActive(true);

            Time.timeScale = 0f;
        }
    }
}