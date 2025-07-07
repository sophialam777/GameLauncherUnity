using System;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Diagnostics;


[Serializable]
public class GameDatabase
{
    public List<GameEntry> games;
}
public class GameManager : MonoBehaviour
{
    public List<GameEntry> gamesList = new List<GameEntry>();
    public static event Action<List<GameEntry>> OnGamesLoaded;

    public static GameManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            UnityEngine.Debug.Log("Destroying duplicate GameManager");
            Destroy(gameObject);
            return;
        }
        UnityEngine.Debug.Log("GameManager Awake called");
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        LoadGamesFromJson();
    }
    void LoadGamesFromJson()
{
        UnityEngine.Debug.Log("Attempting to load games.json from Resources...");
        TextAsset jsonFile = Resources.Load<TextAsset>("games");

        if (jsonFile == null)
    {   
        UnityEngine.Debug.LogError("games.json NOT FOUND in Resources folder!");
        return;
    }

    UnityEngine.Debug.Log("Raw JSON: " + jsonFile.text);

    if (string.IsNullOrWhiteSpace(jsonFile.text))
    {
        UnityEngine.Debug.LogError("games.json is empty!");
        return;
    }

    try
    {
        GameDatabase gameDatabase = JsonUtility.FromJson<GameDatabase>(jsonFile.text);
        if (gameDatabase == null || gameDatabase.games == null)
        {
            UnityEngine.Debug.LogError("Parsed GameDatabase is null.");
            return;
        }
        UnityEngine.Debug.Log("GameDatabase parsed. Game count: " + gameDatabase.games.Count);
        gamesList = gameDatabase.games;
        UnityEngine.Debug.Log($"Loaded {gamesList.Count} games.");
        OnGamesLoaded?.Invoke(gamesList);
    }
    catch (Exception e)
    {
        UnityEngine.Debug.LogError($"JSON parsing failed: {e.Message}");
    }
}
    // Method to launch a game
    public void LaunchGame(GameEntry game)
    {
        string path = game.filepath;

        if (File.Exists(path))
        {
            UnityEngine.Debug.Log($"Launching executable: {path}");
            ProcessStartInfo exeInfo = new ProcessStartInfo
            {
                FileName = path,
                UseShellExecute = true
            };
            Process.Start(exeInfo);
            return;
        }
        try
            {
                if (Directory.Exists(path))
                {
                    string unityEditorPath = GetUnityEditorPath();

                    if (!string.IsNullOrEmpty(unityEditorPath))
                    {
                        System.Diagnostics.ProcessStartInfo startInfo = new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = unityEditorPath,
                            Arguments = $"-projectPath \"{path}\"",
                            UseShellExecute = false
                        };
                        System.Diagnostics.Process.Start(startInfo);
                        UnityEngine.Debug.Log($"Opening Unity project: {game.gameName}");
                    }
                    else
                    {
                        UnityEngine.Debug.LogError("Unity Editor not found! Please check Unity installation.");
                    }
                }
                else
                {
                    UnityEngine.Debug.LogError($"Game project folder not found: {game.filepath}");
                }
            }
            catch (Exception e)
            {
                UnityEngine.Debug.LogError($"Failed to launch game {game.gameName}: {e.Message}");
            }
    }

    // Helper method to find Unity Editor executable
    private string GetUnityEditorPath()
    {
        // Unity paths for games (download new version and add path based on file location)
        string[] possiblePaths = {
            @"C:\Program Files\Unity\Hub\Editor\2022.3.8f1\Editor\Unity.exe",
            @"C:\Program Files\Unity\Hub\Editor\2022.3.20f1\Editor\Unity.exe",
            @"C:\Program Files\Unity\Hub\Editor\2022.3.62f1\Editor\Unity.exe",
            @"C:\Program Files (x86)\Unity\Editor\Unity.exe",
            @"C:\Program Files\Unity\Editor\Unity.exe"
        };

        foreach (string path in possiblePaths)
        {
            if (System.IO.File.Exists(path))
            {
                return path;
            }
        }

        return null;
    }

}