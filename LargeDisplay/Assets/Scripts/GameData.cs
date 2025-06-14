using UnityEngine;

[System.Serializable]
public class GameData
{
    public string gameName;
    public string developer;
    [TextArea(3, 5)] public string description;
    public Sprite thumbnail;
    public string sceneToLoad;
}