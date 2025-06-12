using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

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

    [Header("Selection Colors")]
    public Color selectedColor = new Color32(76, 175, 80, 255);  // Green
    public Color defaultColor = new Color32(211, 211, 211, 255);  // Light Gray

    [Header("Game Data")]
    public GameData[] allGames;

    private GameData currentSelectedGame;
    private bool isDetailsOpen = false;
    private float detailsPanelWidth = 580f;
    private Button currentlySelectedButton = null;


    private void Start()
    {
        detailsPanel.sizeDelta = new Vector2(0, detailsPanel.sizeDelta.y);
        detailsPanel.gameObject.SetActive(false);
        PopulateGameGrid();
    }

    void PopulateGameGrid()
{
    foreach (GameData game in allGames)
    {
        // Instantiate the icon
        GameObject newIcon = Instantiate(gameIconPrefab, gamesGridContent);
        
        // Set visual elements
        Image iconImage = newIcon.GetComponent<Image>();
        TextMeshProUGUI iconText = newIcon.GetComponentInChildren<TextMeshProUGUI>();
        
        if (iconImage != null) 
        {
            iconImage.sprite = game.thumbnail;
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
            btn.onClick.AddListener(() => {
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

    void ShowGameDetails(GameData game)
    {
        Debug.Log("Button clicked! Game: " + game.gameName); 
        currentSelectedGame = game;
        gameTitleText.text = game.gameName;
        developerText.text = game.developer;
        descriptionText.text = game.description;
        
        
        playButton.onClick.RemoveAllListeners();
        playButton.onClick.AddListener(() => LoadGame(game.sceneToLoad));

        if (!isDetailsOpen)
        {
            detailsPanel.gameObject.SetActive(true);
            detailsPanel.DOSizeDelta(
                new Vector2(detailsPanelWidth, detailsPanel.sizeDelta.y), 
                0.3f).SetEase(Ease.OutBack);
            isDetailsOpen = true;
        }
    }


    void LoadGame(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
    }
}