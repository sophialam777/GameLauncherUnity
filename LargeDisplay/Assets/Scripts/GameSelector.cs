using UnityEngine;
using UnityEngine.UI;

public class GameSelector : MonoBehaviour
{
    // UI Buttons to represent the games in the launcher
    public Button[] gameButtons;

    // Colors to show selected and default (unselected) state
    public Color selectedColor = new Color32(76, 175, 80, 255);   // Green
    public Color defaultColor = new Color32(211, 211, 211, 255);  // Light Gray

    // Tracks which button is currently selected
    private Button currentlySelectedButton = null;

    void Start()
    {
        // Set up each button's click behavior and reset to default color
        foreach (Button btn in gameButtons)
        {
            // Attach event handler to each button
            btn.onClick.AddListener(() => OnButtonClicked(btn));

            // Ensure button starts with default color
            btn.GetComponent<Image>().color = defaultColor;
        }
    }

    // Called when any game button is clicked
    void OnButtonClicked(Button clickedButton)
    {
        // Reset all buttons to default color
        foreach (Button btn in gameButtons)
        {
            btn.GetComponent<Image>().color = defaultColor;
        }

        // Highlight the clicked button
        clickedButton.GetComponent<Image>().color = selectedColor;
        currentlySelectedButton = clickedButton;
    }
}


