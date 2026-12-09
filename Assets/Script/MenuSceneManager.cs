
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSceneManager : MonoBehaviour
{
    // Ruangan baru 1 Point Lighting
    public void OpenOnePointLighting()
    {
        SceneManager.LoadScene("One Point Lighting 2");
    }

    // Ruangan baru 2 Point Lighting
    public void OpenTwoPointLighting()
    {
        SceneManager.LoadScene("two Point Lighting 3");
    }

    // Ruangan baru 3 Point Lighting
    public void OpenThreePointLighting()
    {
        SceneManager.LoadScene("Three Point Lighting 4");
    }

    // Kembali ke Main Menu
    public void BackToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
