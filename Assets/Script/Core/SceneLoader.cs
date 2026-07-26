using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneLoader : MonoBehaviour
{
    public GameObject about;
    public int sceneNumber;
    public void LoadGame()
    {
        SceneManager.LoadScene(sceneNumber);
    }
    public void Quit()
    {
        Application.Quit();
    }
    public void About()
    {
        about.SetActive(true);
        
    }
}