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
        playButton.gameObject.SetActive(false);

        playButton.onClick.AddListener(() =>
        {
            if (selectedButton != null)
                selectedButton.LaunchGame();
        });
        if (GameManager.Instance != null && GameManager.Instance.gamesList.Count > 0)
        {
            Debug.Log("Games already loaded — calling PopulateButtons directly");
            PopulateButtons(GameManager.Instance.gamesList);
        }
    }

    void PopulateButtons(List<GameEntry> games)
    {
        Debug.Log($"PopulateButtons called with {games.Count} games");
        foreach (GameEntry entry in games)
        {
            GameObject go = Instantiate(gameButtonPrefab, gridParent);
            GameButtonUI ui = go.GetComponent<GameButtonUI>();
            ui.Setup(entry, this);
            Debug.Log($"Spawned {gridParent.childCount} game buttons");
        }
    }


    public void OnGameSelected(GameButtonUI button)
    {
        selectedButton = button;
        sidebarUI.Display(button.Game);
        playButton.gameObject.SetActive(true);
        playButton.interactable = true;
    }
}
