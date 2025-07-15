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

    // --- NEW: INACTIVITY POPUP ---
    [Header("Inactivity Popup")]
    public GameObject inactivityPopup; 
    public Button dismissPopupButton; 
    public const float INACTIVITY_TIMEOUT = 10f; // 3 minutes
    private float inactivityTimer;
    private bool isTimerActive = true; 

    [Header("Game Data")]
    public List<GameEntry> allGames;
    private GameEntry currentSelectedGame;
    private bool isDetailsOpen = false;
    private float detailsPanelWidth = 580f;
    private Button currentlySelectedButton = null;

    private IEnumerator Start()
    {
        detailsPanel.gameObject.SetActive(false);
        isDetailsOpen = false;

        inactivityPopup.SetActive(false); 
        dismissPopupButton.onClick.AddListener(HideInactivityPopup); // Wire up the dismiss button
        ResetInactivityTimer(); // Start the timer 
        yield return new WaitForSeconds(0.1f); 

        Debug.Log("GameLauncherController Start() running");
        if (GameManager.Instance != null)
        {
            allGames = GameManager.Instance.gamesList;
            Debug.Log($"Fetched {allGames.Count} games from GameManager.");
            PopulateGameGrid();
        }
    }

    void Update()
    {
        // Only process the timer if it's active
        if (isTimerActive)
        {
            // Detect any input to reset the timer
            // Input.anyKey works for keyboard, GetMouseButtonDown(0) for clicks/taps
            if (Input.anyKey || Input.GetMouseButtonDown(0))
            {
                ResetInactivityTimer();
            }

            // Countdown the timer
            inactivityTimer -= Time.deltaTime;

            // If the timer runs out, show the popup
            if (inactivityTimer <= 0)
            {
                ShowInactivityPopup();
            }
        }
    }

    void PopulateGameGrid()
    {
        Debug.Log($"PopulateGameGrid called with {allGames.Count} games");
        foreach (GameEntry game in allGames)
        {
            Debug.Log($"Instantiating button for: {game.gameName}");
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
                if (icon != null) iconImage.sprite = icon;
                else Debug.LogWarning("Missing icon for: " + game.gameIcon);
                iconImage.color = defaultColor;
            }

            if (iconText != null) iconText.text = game.gameName;

            Button btn = newIcon.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() =>
                {
                    Debug.Log($"Clicked: {game.gameName}");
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
        if (currentlySelectedButton != null)
            currentlySelectedButton.GetComponent<Image>().color = defaultColor;
        clickedButton.GetComponent<Image>().color = selectedColor;
        currentlySelectedButton = clickedButton;
    }

    void ShowGameDetails(GameEntry game)
    {
        // Check if we're clicking the same game that's already showing
        if (isDetailsOpen && currentSelectedGame == game)
        {
            // Close the panel
            detailsPanel.DOScale(Vector3.zero, 0.2f).SetEase(Ease.InBack)
                .OnComplete(() => {
                    detailsPanel.gameObject.SetActive(false);
                    isDetailsOpen = false;
                    isTimerActive = true; // Resume inactivity timer when closing
                    Debug.Log("Inactivity timer RESUMED.");
                });
            return;
        }

        Debug.Log("Button clicked! Game: " + game.gameName);

        isTimerActive = false;
        Debug.Log("Inactivity timer PAUSED.");

        currentSelectedGame = game;
        gameTitleText.text = game.gameName;
        developerText.text = game.id;
        descriptionText.text = game.gameDescription;

        Sprite thumb = Resources.Load<Sprite>(game.gameIcon);
        if (thumb != null) thumbnailImage.sprite = thumb;
        playButton.onClick.RemoveAllListeners();
        playButton.onClick.AddListener(() =>
        {
            GameManager.Instance.LaunchGame(game);
        });

        if (!isDetailsOpen)
        {
            detailsPanel.gameObject.SetActive(true);
            detailsPanel.localScale = Vector3.zero;
        }
        
        detailsPanel.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
        isDetailsOpen = true;
    }


    private void ResetInactivityTimer()
    {
        inactivityTimer = INACTIVITY_TIMEOUT;
    }

    private void ShowInactivityPopup()
    {
        Debug.Log("Inactivity timeout reached. Showing popup.");
        isTimerActive = false; // Stop the timer from running while popup is shown
        inactivityPopup.SetActive(true);
    }

    public void HideInactivityPopup()
    {
        Debug.Log("Inactivity popup dismissed.");
        inactivityPopup.SetActive(false);
        ResetInactivityTimer(); // Reset the countdown
        isTimerActive = true; // Resume the timer
    }
}