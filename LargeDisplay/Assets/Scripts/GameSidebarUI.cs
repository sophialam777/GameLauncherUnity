using UnityEngine;
using UnityEngine.UI;

public class GameSidebarUI : MonoBehaviour
{
    public Text descriptionText;
    public Image thumbnailImage;

    public void Display(GameEntry game)
    {
        descriptionText.text = game.gameDescription;

        Sprite thumb = Resources.Load<Sprite>(game.gameIcon);
        if (thumb != null) thumbnailImage.sprite = thumb;
    }
}
