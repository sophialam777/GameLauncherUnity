using UnityEngine;

public class LetterboxController : MonoBehaviour
{
    public RectTransform leftBar;
    public RectTransform rightBar;
    public RectTransform gameContainer;

    public float targetAspectRatio = 16f / 9f;

    private float lastWidth = 0f;
    private float lastHeight = 0f;

    void Start()
    {
        UpdateLetterbox();
    }

    void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            UpdateLetterbox();
            lastWidth = Screen.width;
            lastHeight = Screen.height;
        }
    }

    void UpdateLetterbox()
    {
        if (leftBar == null || rightBar == null || gameContainer == null)
        {
            Debug.LogWarning("LetterboxController: Missing references.");
            return;
        }

        float currentAspect = (float)Screen.width / Screen.height;

        if (currentAspect > targetAspectRatio)
        {
            // Show side bars
            float desiredWidth = Screen.height * targetAspectRatio;
            float totalPadding = Screen.width - desiredWidth;
            float sidePadding = totalPadding / 2f;

            // Use layout element or min width to influence the layout system
            SetBarWidth(leftBar, sidePadding);
            SetBarWidth(rightBar, sidePadding);
        }
        else
        {
            // Hide side bars
            SetBarWidth(leftBar, 0);
            SetBarWidth(rightBar, 0);
        }
    }

    void SetBarWidth(RectTransform bar, float width)
    {
        // Instead of changing sizeDelta (which layout groups ignore), change min width via LayoutElement
        UnityEngine.UI.LayoutElement layout = bar.GetComponent<UnityEngine.UI.LayoutElement>();
        if (layout == null)
        {
            layout = bar.gameObject.AddComponent<UnityEngine.UI.LayoutElement>();
        }

        layout.minWidth = width;
        layout.preferredWidth = width;
    }
}
