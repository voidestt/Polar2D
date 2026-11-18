using UnityEngine;
using UnityEngine.SceneManagement;

public class ScaneManager : MonoBehaviour
{
    public void LoadSceneMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
    public void LoadSceneSetting()
    {
        SceneManager.LoadScene("Setting");
    }

    public void LoadSceneMission()
    {
        SceneManager.LoadScene("Mission");
    }

    public void LoadSceneSampleScene()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void LoadSceneLevelTwo()
    {
        SceneManager.LoadScene("LevelTwo");
    }

    public void LoadSceneLevelThree()
    {
        SceneManager.LoadScene("LevelThree");
    }

    public void LoadSceneLevelFour()
    {
        SceneManager.LoadScene("LevelFour");
    }

    public void LoadSceneLevelFive()
    {
        SceneManager.LoadScene("LevelFive");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}