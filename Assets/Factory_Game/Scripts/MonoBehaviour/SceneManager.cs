using UnityEngine;


public class SceneManager : MonoBehaviour
{
    public void LoadScene(string SceneName) => UnityEngine.SceneManagement.SceneManager.LoadScene(SceneName);
    
    public void QuitApplication() {
        Application.Quit();
    }
}
