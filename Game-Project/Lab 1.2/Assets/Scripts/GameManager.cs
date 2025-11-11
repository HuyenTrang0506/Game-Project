using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("Popup References")]
    public Canvas GameMenu;           
    public TMP_Text Title;            
    public TMP_Text Message;          
    public Button ContinueButton;     
    public Button RestartButton;

    [SerializeField] private bool isShowingMenu = false;
    

    void Start()
    {
        
        if (GameMenu != null) GameMenu.enabled = isShowingMenu;

        if (Title)   Title.text = "Welcome to Unity!";
        if (Message) Message.text = "Do you want continue?";

        if (ContinueButton)
            ContinueButton.GetComponentInChildren<TMP_Text>().text = "Enter";
        if (RestartButton)
            RestartButton.GetComponentInChildren<TMP_Text>().text = "Restart";
    }

    public void NextScene()
    {
        SceneManager.LoadScene("_Scene_1");   
    }

    public void RestartScene()
    {
        SceneManager.LoadScene("_Scene_3_2"); 
    }

    public void ShowMenu(bool show = true)
    {
        if (GameMenu) GameMenu.enabled = show;
    }
}
