using System;
using UnityEngine;

[Serializable]
public class GameEntry
{
    public string id;
    public string gameName;
    public string gameDescription;
    public string gameIcon;
    public string filepath;
    public bool keyboardRequired;
    public bool joystickRequired;

    public GameEntry(string id, string gameName, string gameDescription, string gameIcon, string filepath, bool keyboardRequired, bool joystickRequired)
    {
        this.id = id;
        this.gameName = gameName;
        this.gameDescription = gameDescription;
        this.gameIcon = gameIcon;
        this.filepath = filepath;
        this.keyboardRequired = keyboardRequired;
        this.joystickRequired = joystickRequired;
    }
}