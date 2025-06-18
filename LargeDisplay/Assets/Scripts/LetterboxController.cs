using UnityEngine;

public class LetterboxController : MonoBehaviour
{
    // References to the black bar panels and center panel
    public RectTransform leftBar;
    public RectTransform rightBar;
    public RectTransform gameContainer;

    // The desired aspect ratio (16:9)
    public float targetAspectRatio = 16f / 9f;

    // Cache previous screen dimensions to detect changes
    private int lastWidth, lastHeight;

    void Start()
    {
        // Initialize layout on start
        UpdateLayout();
    }

    void Update()
    {
        // Only recalculate layout if screen size changes
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            UpdateLayout();
            lastWidth = Screen.width;
            lastHeight = Screen.height;
        }
    }

    void UpdateLayout()
    {
        // Current screen's aspect ratio
        float currentAspect = (float)Screen.width / Screen.height;

        // Calculate desired width for the game container based on target aspect
        float containerWidth = Screen.height * targetAspectRatio;

        // Calculate width for the side bars
        float sideBarWidth = (Screen.width - containerWidth) / 2f;

        // Prevent negative side bar width if screen is narrower than 16:9
        sideBarWidth = Mathf.Max(0, sideBarWidth);

        // Resize the center game container
        if (gameContainer)
            gameContainer.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, containerWidth);

        // Resize left and right bars to fill the extra space on the sides
        if (leftBar)
            leftBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, sideBarWidth);

        if (rightBar)
            rightBar.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, sideBarWidth);
    }
}

