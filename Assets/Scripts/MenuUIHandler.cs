using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuUIHandler : MonoBehaviour
{
    public GameObject inputNameField;
    public TextMeshProUGUI bestScoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bestScoreText.text = GameManager.Instance.ReturnBestScoreText();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif

        GameManager.Instance.SaveBestScore();
    }
    public void StartNew()
    {
        GameManager.Instance.currentName = inputNameField.GetComponent<TMP_InputField>().text;
        SceneManager.LoadScene(1);
    }

    
}
