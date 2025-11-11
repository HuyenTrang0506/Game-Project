using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject instructionsPanel;   
    public void PlayGame()
    {
   
        SceneManager.LoadScene("Gameplay");
    }

    public void ShowInstructions()
    {
        
        instructionsPanel.SetActive(true);  
    }

    public void HideInstructions()
    {
        instructionsPanel.SetActive(false); 
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}