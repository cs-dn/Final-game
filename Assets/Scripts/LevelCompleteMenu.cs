using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompleteMenu : MonoBehaviour
{
    [SerializeField] private GameObject completionPanel;
    [SerializeField] private string menuSceneName = "Menu";
    [SerializeField] private string nextLevelSceneName = "Level2";

    private bool levelComplete;

    private void Start()
    {
        if (completionPanel != null)
            completionPanel.SetActive(false);
    }

    public void ShowCompletionMenu()
    {
        if (levelComplete)
            return;

        levelComplete = true;

        if (completionPanel != null)
            completionPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;

        if (Application.CanStreamedLevelBeLoaded(nextLevelSceneName))
            SceneManager.LoadScene(nextLevelSceneName);
        else
            Debug.LogError("Next level is not in the Build Profile Scene List: " + nextLevelSceneName);
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;

        if (Application.CanStreamedLevelBeLoaded(menuSceneName))
            SceneManager.LoadScene(menuSceneName);
        else
            Debug.LogError("Menu scene is not in the Build Profile Scene List: " + menuSceneName);
    }
}