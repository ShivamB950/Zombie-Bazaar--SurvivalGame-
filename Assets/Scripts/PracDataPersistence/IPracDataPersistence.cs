using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPracDataPersistence
{
    

    public void LoadPracData(PracGameData pracGameData);    
    public void SavePracData(ref PracGameData pracGameData);


}
