using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameGridUI : MonoBehaviour
{
    public GameObject gameButtonPrefab;
    public Transform gridParent;
    public GameManager gameManager;
    public GameSidebarUI sidebarUI;
    public Button playButton;

    private GameButtonUI selectedButton;

        void Start()
    {
        GameManager.OnGamesLoaded += PopulateButtons;
        playButton.interactable = false;

        playButton.onClick.AddListener(() =>
        {
            if (selectedButton != null)
                selectedButton.LaunchGame();
        });
    }

    void PopulateButtons(List<GameEntry> games)
    {
        foreach (GameEntry entry in games)
        {
        GameObject go = Instantiate(gameButtonPrefab, gridParent);
        GameButtonUI ui = go.GetComponent<GameButtonUI>();
        ui.Setup(entry, this);
        }
    }


    public void OnGameSelected(GameButtonUI button)
    {
        selectedButton = button;
        sidebarUI.Display(button.Game);  // Show thumbnail + description
        playButton.interactable = true;
    }
}
