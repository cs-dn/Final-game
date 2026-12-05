using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyDoor : MonoBehaviour
{
    public enum DoorAction
    {
        Play,
        Quit
    }

    [Header("Door Action")]
    [SerializeField] private DoorAction action;
    [SerializeField] private string levelSceneName = "Level1";

    private void OnTriggerEnter(Collider other)
    {
        CharacterController playerController =
            other.GetComponentInParent<CharacterController>();

        if (playerController == null ||
            !playerController.CompareTag("Player"))
        {
            return;
        }

        Debug.Log("Player entered trigger: " + gameObject.name);

        if (action == DoorAction.Play)
        {
            if (Application.CanStreamedLevelBeLoaded(levelSceneName))
            {
                SceneManager.LoadScene(levelSceneName);
            }
            else
            {
                Debug.LogError(
                    "Can't load scene '" + levelSceneName +
                    "'. Check its name and add it to the Build Profile's Scene List."
                );
            }
        }
        else
        {
            Debug.Log("Quit selected. Application.Quit works in a built game.");
            Application.Quit();
        }
    }
}