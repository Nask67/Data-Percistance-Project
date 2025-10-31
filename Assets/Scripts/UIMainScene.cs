using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIMainScene : MonoBehaviour
{
    public GameObject bestScoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateBestScoreText();
    }

    public void UpdateBestScoreText()
    {
        bestScoreText.GetComponent<Text>().text = GameManager.Instance.ReturnBestScoreText();
    }
    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene(0);
    }


}
