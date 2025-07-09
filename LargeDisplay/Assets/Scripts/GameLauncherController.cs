using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;
using System.Collections;



public class GameLauncherController : MonoBehaviour
{
    [Header("References")]
    public GameObject gameIconPrefab;
    public Transform gamesGridContent;

    [Header("Details Panel")]
    public RectTransform detailsPanel;
    public TextMeshProUGUI gameTitleText;
    public TextMeshProUGUI developerText;
    public TextMeshProUGUI descriptionText;
    public Button playButton;
    public Image thumbnailImage;

    [Header("Selection Colors")]
    public Color selectedColor = new Color32(76, 175, 80, 255);  // Green
    public Color defaultColor = new Color32(211, 211, 211, 255);  // Light Gray

    [Header("Game Data")]
    public List<GameEntry> allGames;

    private GameEntry currentSelectedGame;
    private bool isDetailsOpen = false;
    private float detailsPanelWidth = 580f;
    private Button currentlySelectedButton = null;


    private IEnumerator Start()
    {
        // Ensure details panel is hidden initially
        detailsPanel.gameObject.SetActive(false);
        isDetailsOpen = false;
        yield return new WaitForSeconds(0.1f); // Let GameManager finish Start()
        
        Debug.Log("GameLauncherController Start() running");

        if (GameManager.Instance != null)
        {
            allGames = GameManager.Instance.gamesList;
            Debug.Log($"Fetched {allGames.Count} games from GameManager.");
            PopulateGameGrid();
        }
    }



    void PopulateGameGrid()
    {
        Debug.Log($"PopulateGameGrid called with {allGames.Count} games");
        foreach (GameEntry game in allGames)
        {
            Debug.Log($"Instantiating button for: {game.gameName}");
            // Instantiate the icon
            GameObject newIcon = Instantiate(gameIconPrefab, gamesGridContent);
            if (newIcon == null)
            {
                Debug.LogError("Failed to instantiate gameIconPrefab!");
                continue;
            }

            var iconImage = newIcon.GetComponent<Image>();
            var iconText = newIcon.GetComponentInChildren<TMPro.TextMeshProUGUI>();
            var button = newIcon.GetComponent<Button>();
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(gamesGridContent.GetComponent<RectTransform>());

            Debug.Log($"Button instantiated at: {newIcon.transform.position}");
            if (iconImage != null)
            {
                Sprite icon = Resources.Load<Sprite>(game.gameIcon);
                if (icon != null)
                {
                    iconImage.sprite = icon;
                }
                else
                {
                    Debug.LogWarning("Missing icon for: " + game.gameIcon);
                }
                iconImage.color = defaultColor;
            }

            if (iconText != null) iconText.text = game.gameName;

            // Get the Button component
            Button btn = newIcon.GetComponent<Button>();
            if (btn != null)
            {
                // Remove any existing listeners (clean slate)
                btn.onClick.RemoveAllListeners();

                // Add new listener with the current game data
                btn.onClick.AddListener(() =>
                {
                    Debug.Log($"Clicked: {game.gameName}"); // Verify click
                    HighlightSelectedButton(btn);
                    ShowGameDetails(game);
                });
            }
            else
            {
                Debug.LogError("Button missing!");
            }
        }
    }

    void HighlightSelectedButton(Button clickedButton)
    {
        // Reset previous
        if (currentlySelectedButton != null)
            currentlySelectedButton.GetComponent<Image>().color = defaultColor;

        // Highlight current
        clickedButton.GetComponent<Image>().color = selectedColor;
        currentlySelectedButton = clickedButton;
    }

    void ShowGameDetails(GameEntry game)
    {
        Debug.Log("Button clicked! Game: " + game.gameName);
        currentSelectedGame = game;
        gameTitleText.text = game.gameName;
        developerText.text = game.id;
        descriptionText.text = game.gameDescription;
        
        Sprite thumb = Resources.Load<Sprite>(game.gameIcon);
        if (thumb != null) thumbnailImage.sprite = thumb;

        playButton.onClick.RemoveAllListeners();
        playButton.onClick.AddListener(() => GameManager.Instance.LaunchGame(game));

         if (!isDetailsOpen)
        {
            detailsPanel.gameObject.SetActive(true);
            detailsPanel.localScale = Vector3.zero; // Start hidden
            detailsPanel.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        }
        isDetailsOpen = true;
    }

}