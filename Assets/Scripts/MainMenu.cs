using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string easyScene = "EasyScene";
    public string mediumScene = "MediumScene";
    public string hardScene = "HardScenee";
    
    public void PlayEasy()
    {
        SceneManager.LoadScene(easyScene);
    }

    public void PlayMedium()
    {
        SceneManager.LoadScene(mediumScene);
    }

    public void PlayHard()
    {
        SceneManager.LoadScene(hardScene);
    }
}
