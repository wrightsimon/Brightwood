using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public Button continueButton;
    public AudioManager _audioManager;
    // Start is called before the first frame update
    void Start()
    {
        // if no save file, grey out Continue button.
        continueButton.image.color = Color.gray;
    }

    // NewGame changes the scene to the first playable scene, Willowdale.
    public void NewGame() {
        SceneManager.LoadScene("Willowdale");
    }

    // Options changes the scene to the Options menu.
    public void Options() {
        SceneManager.LoadScene("Options");
    }

    // Exit closes the game.
    public void Exit() {
        Application.Quit();
    }
}
