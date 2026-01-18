using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class AuthUI : MonoBehaviour
{
    public SQLiteDB db;

    public TMP_InputField userInput;
    public TMP_InputField passInput;

    public GameObject popup;
    public TMP_Text popupText;

    public void Register()
    {
        string msg = db.Register(userInput.text, passInput.text);
        ShowPopup(msg);
    }

    public void Login()
    {
        string msg = db.Login(userInput.text, passInput.text);

        if (msg == "OK")
            SceneManager.LoadScene("MainScene");
        else
            ShowPopup(msg);
    }

    void ShowPopup(string msg)
    {
        popup.SetActive(true);
        popupText.text = msg;
    }

    public void ClosePopup()
    {
        popup.SetActive(false);
    }
}
