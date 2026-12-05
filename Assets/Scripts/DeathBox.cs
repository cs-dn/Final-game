using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathBox : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;

    private void OnTriggerEnter(Collider other) // Use OnTriggerEnter2D(Collider2D other) for 2D
    {
        if (other.CompareTag("Player"))
        {
            // Option A: Teleport player to respawn point
            if (respawnPoint != null)
            {
                // If using CharacterController, temporarily disable it to move position
                CharacterController cc = other.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;

                other.transform.position = respawnPoint.position;

                if (cc != null) cc.enabled = true;
            }
            else
            {
                // Option B: Reload the scene if no specific point is set
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}
