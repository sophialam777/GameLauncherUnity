using System;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class GameButtonUI : MonoBehaviour
{
    public Text displayNameText;
    public Image iconImage;
    public Button button;

    public GameEntry Game { get; private set; }
    private GameGridUI parentGrid;

    public void Setup(GameEntry game, GameGridUI grid)
    {
        Debug.Log("GameButtonUI Setup called for: " + game.gameName);  // Debug

        Game = game;
        parentGrid = grid;

        displayNameText.text = game.gameName;

        // Automatically load icon from Resources
        Sprite icon = Resources.Load<Sprite>(game.gameIcon);
        if (icon != null) iconImage.sprite = icon;
        else Debug.LogWarning("Icon not found at: " + game.gameIcon);

        if (button != null)
            button.onClick.AddListener(() => parentGrid.OnGameSelected(this));
        else
            Debug.LogError("Button reference missing in GameButtonUI prefab!");
    }

    public void LaunchGame()
    {
        if (!string.IsNullOrEmpty(Game.filepath) && File.Exists(Game.filepath))
        {
            try
            {
                System.Diagnostics.Process.Start(Game.filepath);
            }
            catch (Exception e)
            {
                Debug.LogError("Could not start game: " + e.Message);
            }
        }
        else
        {
            Debug.LogWarning("Invalid game path: " + Game.filepath);
        }
    }
}
