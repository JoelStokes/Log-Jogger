using System.Collections.Generic;

public class SaveState
{
    public int highScore = 0;
    public List<int> lastScores = new List<int>();

    public int wormCount = 0;

    public int skinOwned = 0;
    public int currentSkin = 0;

    public float sfxVolume = .7f;
    public float musicVolume = .7f;
    public bool secretBeaten = false;
}
