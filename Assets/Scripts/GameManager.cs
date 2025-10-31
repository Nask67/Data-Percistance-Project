using System;
using System.IO;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public string currentName;
    public int currentScore;

    public string bestName;
    public int bestScore;

    public static GameManager Instance;

    void Awake()
    {
        if(Instance != null)
            Destroy(Instance);

        Instance = this;
        DontDestroyOnLoad(Instance);

        LoadBestScore();
    }

    public string ReturnBestScoreText()
    {
        if(currentScore > bestScore)
        {
            bestScore = currentScore;
            bestName = currentName;
        }
            
        return $"Best Score : {bestName} : {bestScore}";
    }

    [Serializable]
    class SaveData
    {
        public string name; 
        public int score;
    }

    public void SaveBestScore()
    {
        SaveData data = new SaveData();
        data.name = bestName;
        data.score = bestScore;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);
    }

    public void LoadBestScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if(File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            bestName = data.name;
            bestScore = data.score;
        }
    }

}
