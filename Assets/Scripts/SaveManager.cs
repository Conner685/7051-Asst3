using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;
using System.IO;

public class SaveManager : MonoBehaviour
{
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private Transform playerPosition;
    [SerializeField] private Transform enemyPosition;
    private string saveFilePath => Path.Combine(Application.persistentDataPath, "save.json");
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.f5Key.wasPressedThisFrame)
        {
            SaveGame();
        }

        if (Keyboard.current != null &&
         Keyboard.current.f9Key.wasPressedThisFrame)
        {
            LoadGame();
        }
    }

    private void SaveGame()
    {
        SaveData saveData = new SaveData();
        saveData.scoreValue = scoreManager.GetScore();
        saveData.playerPosition = playerPosition.position;
        saveData.enemyPosition = enemyPosition.position;

        string json = JsonUtility.ToJson(saveData);
        File.WriteAllText(saveFilePath, json);
        Debug.Log($"Game saved to {saveFilePath}");
    }

    private void LoadGame()
    {
        if (File.Exists(saveFilePath))
        {
            string json = File.ReadAllText(saveFilePath);
            SaveData saveData = JsonUtility.FromJson<SaveData>(json);

            scoreManager.SetScore(saveData.scoreValue);
            playerPosition.position = saveData.playerPosition;
            enemyPosition.GetComponent<NavMeshAgent>().Warp(saveData.enemyPosition);
            Debug.Log($"Game loaded from {saveFilePath}");
        }
        else
        {
            Debug.LogWarning($"No save file found at {saveFilePath}");
        }
    }
}



[System.Serializable] 
public class SaveData
{
    public int scoreValue;
    public Vector3 playerPosition;
    public Vector3 enemyPosition;
}
