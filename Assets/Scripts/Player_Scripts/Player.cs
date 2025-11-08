using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour, IShopCustomer
{
    public float moveSpeed = 5f;
    public HealthSystem playerHealthSystem;
    public Transform playerpfHealthBar;
    public Transform playerCameraFollow;

    private event EventHandler OnGoldAmountChanged;
    [SerializeField] private SpriteRenderer _playerSpriteRenderer;
    [SerializeField] private SpriteRenderer[] _weaponSpriteRenderer;
    [SerializeField] private Animator _animator;
    [SerializeField] private CoinSystem _coinSystem;
    [SerializeField] private SurvivalTimer survivalTimer;
    [SerializeField] private ScoreSystem scoreSystem;
    

    private UI_WeaponSystem UI_WeaponSystem;
    





    private void Start()
    {
        UI_WeaponSystem UI_WeaponSystem = GetComponent<UI_WeaponSystem>();
        playerHealthSystem = new HealthSystem(100);
        playerHealth();

    }
    //Update is called once per frame
    void Update()
    {
        HandleMovement();
        

        playerHeal();
        playerDamage();
        //FlipAccoringToMouse();
        playerDie();
    }

    void HandleMovement()
    {
        Vector2 inputVector = new Vector2(0, 0);


        if (Input.GetKey(KeyCode.W))
        {
            inputVector.y = +1;
            
            
        }
        if (Input.GetKey(KeyCode.A))
        {
            inputVector.x = -1;
            FlipPlayer(false);
            //FlipWeapons(false);
        }
        if (Input.GetKey(KeyCode.S))
        {
            inputVector.y = -1;
        }
        if (Input.GetKey(KeyCode.D))
        {
            inputVector.x = +1;
            FlipPlayer(true);
            //FlipWeapons(true);
        }

        inputVector = inputVector.normalized;
        Vector3 moveDir = new Vector3(inputVector.x, inputVector.y, 0f);
        transform.position += moveDir * moveSpeed * Time.deltaTime;


        bool playerIsRunning = inputVector != Vector2.zero;
        _animator.SetBool("playerIsRunning", playerIsRunning);



        //    public float moveSpeed = 5f; // Player movement speed

        //void Update()
        //{
        //    // Get input
        //    float moveX = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right
        //    float moveY = Input.GetAxisRaw("Vertical");   // W/S or Up/Down

        //    // Create movement vector
        //    Vector3 move = new Vector3(moveX, moveY, 0f).normalized;

        //    // Move player
        //    transform.Translate(move * moveSpeed * Time.deltaTime);
        //}

    }

    // Makes the player look toward the mouse position

   

    private void FlipPlayer(bool facingRight)
    {
        _playerSpriteRenderer.flipX = !facingRight; 
    }

    //private void FlipWeapons(bool facingRight)
    //{
    //    for (int i = 0; i < _weaponSpriteRenderer.Length; i++)
    //    {
    //        _weaponSpriteRenderer[i].flipX = !facingRight;
    //    }
    //}


    private void FlipAccoringToMouse()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        bool mouseFaceRight = mousePos.x > transform.position.x;

        _playerSpriteRenderer.flipX = !mouseFaceRight;

        for (int i = 0; i < _weaponSpriteRenderer.Length; i++)
        {
            _weaponSpriteRenderer[i].flipX = !mouseFaceRight;
        }
    }
    private void playerHealth()
    {
        Transform playerHealthBarTransform = Instantiate(playerpfHealthBar, new Vector3(-9, 5, -1), Quaternion.identity);


        playerHealthBarTransform.SetParent(playerCameraFollow);

        HealthBar playerHealthBar = playerHealthBarTransform.GetComponent<HealthBar>();
        playerHealthBar.SetUp(playerHealthSystem);

        Debug.Log("Player Health is " + playerHealthSystem.GetHealthPercent());

        
    }

    private void playerDie()
    {
        if (playerHealthSystem.GetHealth() <= 0)
        {
            //Debug.Log("Player Died." + "Final time is: " + survivalTimer.GetFinalTime());

            survivalTimer.StopTimer();
            GameStatsScript.survivalTime = survivalTimer.GetFinalTime();
            GameStatsScript.totalKills = scoreSystem.GetFinalScore();
            Destroy(gameObject);


            //UI_WeaponSystem.ChangePlayerWeapon(UI_WeaponSystem.GetSpriteRender, UI_WeaponSystem.GetWeaponTransform);
            //GameStatsScript.survivalTime = 
            SceneManager.LoadScene("GameOverScreen");
            

        }
    }
    
    public void playerHeal()
    {
        playerHealthSystem.Heal(10);
        
    }

    public void playerDamage()
    {
        playerHealthSystem.Damage(10);
        
    }

    public int GetPlayerHealth()
    {
        return playerHealthSystem.GetHealth();
    }

    public void BoughtItem(Item.ItemType itemType)
    {
        Debug.Log("Bought item" + itemType);
    }

    public bool TrySpendGoldAmount(int spendGoldAmount)
    {
        if(_coinSystem.PlayerCoin >= spendGoldAmount)
        {
            
            Debug.Log($"[BeforeSpend] PlayerCoin={_coinSystem.PlayerCoin}. Spending={spendGoldAmount}");
            _coinSystem.PlayerCoin -= spendGoldAmount;
            Debug.Log($"[AfterSpend] PlayerCoin={_coinSystem.PlayerCoin}");

            OnGoldAmountChanged?.Invoke(this, EventArgs.Empty);
            return true;
        } else
        {
            return false;
        }
    }
}


