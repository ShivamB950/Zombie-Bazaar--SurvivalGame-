using UnityEngine;

public class GameAssets : MonoBehaviour
{
    private static GameAssets _i;

    public static GameAssets i
    {
        get
        {
            if (_i == null)
            {
                _i = Instantiate(Resources.Load<GameAssets>("GameAssets"));
                //Debug.Log("GameAssets loaded: " + _i);
                //Debug.Log("pfDamagePopup reference: " + _i.pfDamagePopup);
            }
            return _i;
        }
    }

    [Header("Prefabs")]
    public Transform pfDamagePopup;
    public Sprite _sniperSprite;
    public Sprite _shotgunSprite;
    public Sprite _assualtRifleSprite;
    public Sprite _pistolSprite;

    // Player Sprites

    public Sprite _samuraiSprite;
    public Sprite _fighterSprite;
    public Sprite _shinobiSprite;



}
