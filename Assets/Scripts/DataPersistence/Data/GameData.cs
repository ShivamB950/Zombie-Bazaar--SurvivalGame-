using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class GameData
{
    public int killCount;


    // These values are the default start values.
    // The game starts from here when there is no saved data.

    public GameData()
    {
        this.killCount = 0;
    }


}
