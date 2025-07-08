using UnityEngine;

public class LetterboxController : MonoBehaviour
{
    public RectTransform leftBar;
    public RectTransform rightBar;
    public RectTransform gameContainer;

    public float targetAspectRatio = 16f / 9f;

    void Start()
    {
        UpdateLetterbox();
    }

    void Update()
    {
        UpdateLetterbox(); // constantly check if window size changes
    }

    void UpdateLetterbox()
    {
        float currentAspect = (float)Screen.width / Screen.height;
        float scaleFactor = currentAspect / targetAspectRatio;

        if (scaleFactor >= 1f)
        {
            // Too wide: show bars on the sides
            float totalWidth = gameContainer.rect.height * targetAspectRatio;
            float sideWidth = (Screen.width - totalWidth) / 2f;

            leftBar.sizeDelta = new Vector2(sideWidth, leftBar.sizeDelta.y);
            rightBar.sizeDelta = new Vector2(sideWidth, rightBar.sizeDelta.y);
        }
        else
        {
            // Too tall: hide side bars (could also handle top/bottom bars if needed)
            leftBar.sizeDelta = new Vector2(0, leftBar.sizeDelta.y);
            rightBar.sizeDelta = new Vector2(0, rightBar.sizeDelta.y);
        }
    }
}

