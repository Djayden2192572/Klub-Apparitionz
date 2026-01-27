using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuButtons : MonoBehaviour
{
    // Scene names for buttons
    public string playScene = "GameScene";
    public string galleryScene = "GalleryScene";

    // Called when Play button is clicked
    public void PlayGame()
    {
        SceneManager.LoadScene(playScene);
    }

    // Called when Gallery button is clicked
    public void OpenGallery()
    {
        SceneManager.LoadScene(galleryScene);
    }

    // Called when Quit button is clicked
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stops play mode in editor
#else
        Application.Quit(); // Quits the build
#endif
    }
}
