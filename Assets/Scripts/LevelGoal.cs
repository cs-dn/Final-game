using UnityEngine;

public class LevelGoal : MonoBehaviour
{
    [SerializeField] private LevelCompleteMenu levelCompleteMenu;

    private void OnTriggerEnter(Collider other)
    {
        CharacterController playerController =
            other.GetComponentInParent<CharacterController>();

        if (playerController == null ||
            !playerController.CompareTag("Player"))
        {
            return;
        }

        if (levelCompleteMenu == null)
        {
            Debug.LogError(
                "LevelGoal: Assign the LevelCompleteMenu object in the Inspector.",
                this
            );
            return;
        }

        levelCompleteMenu.ShowCompletionMenu();
    }
}