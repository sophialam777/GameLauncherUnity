using System;
using System.Collections.Generic;
using UnityEngine;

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
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        LoadGamesFromJson();
    }
    void LoadGamesFromJson()
    {
        try
        {
            TextAsset jsonFile = Resources.Load<TextAsset>("games");

            if (jsonFile != null)
            {
                GameDatabase gameDatabase = JsonUtility.FromJson<GameDatabase>(jsonFile.text);

                gamesList = gameDatabase.games;

                Debug.Log($"Successfully loaded {gamesList.Count} games from JSON");


                OnGamesLoaded?.Invoke(gamesList);
                foreach (GameEntry game in gamesList)
                {
                    Debug.Log($"Game: {game.gameName} | ID: {game.id} | Input: {game.keyboardRequired || game.joystickRequired}");
                }
            }
            else
            {
                Debug.LogError("games.json file not found in Resources folder! Make sure it's placed in Assets/Resources/");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Error loading games.json: {e.Message}");
        }
    }

    // Helper methods to get a games by certain criteria
    public GameEntry GetGameById(string gameId)
    {
        return gamesList.Find(game => game.id == gameId);
    }

    public List<GameEntry> GetKeyboardGames()
    {
        return gamesList.FindAll(game => game.keyboardRequired);
    }

    public List<GameEntry> GetJoystickGames()
    {
        return gamesList.FindAll(game => game.joystickRequired);
    }

    public List<GameEntry> SearchGamesByName(string searchTerm)
    {
        searchTerm = searchTerm.ToLower();
        return gamesList.FindAll(game =>
            game.gameName.ToLower().Contains(searchTerm) ||
            game.gameDescription.ToLower().Contains(searchTerm));
    }

    // Method to launch a game
    public void LaunchGame(GameEntry game)
    {
        try
        {
            if (System.IO.File.Exists(game.filepath))
            {
                string unityEditorPath = GetUnityEditorPath();

                if (!string.IsNullOrEmpty(unityEditorPath))
                {
                    System.Diagnostics.ProcessStartInfo startInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = unityEditorPath,
                        Arguments = $"-projectPath \"{game.filepath}\"",
                        UseShellExecute = false
                    };
                    System.Diagnostics.Process.Start(startInfo);
                    Debug.Log($"Opening Unity project: {game.gameName}");
                }
                else
                {
                    Debug.LogError("Unity Editor not found! Please check Unity installation.");
                }
            }
            else
            {
                Debug.LogError($"Game project folder not found: {game.filepath}");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to launch game {game.gameName}: {e.Message}");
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