using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private Rigidbody2D rig;
    private PlayerItems items;

    public bool isPaused;

    private float initialSpeed;
    [SerializeField] private float speed;
    [SerializeField] private float runSpeed;

    private int _handlingObj;

    private bool _isRunning;
    private bool _isRolling;
    private bool _isCutting;
    private bool _isDigging;
    private bool _isWatering;
    private bool _isAttacking;
    private Vector2 _direction;

    private HUDController HUD;

    public Vector2 direction
    {
        get { return _direction; }
        set { _direction = value; }
    }
    public bool isRunning
    {
        get { return _isRunning; }
        set { _isRunning = value; }
    }
    public bool isRolling
    {
        get { return _isRolling; }
        set { _isRolling = value; }
    } 
    public bool isCutting
    {
        get { return _isCutting; }
        set { _isCutting = value; }
    }
    public bool isDigging
    {
        get { return _isDigging; }
        set { _isDigging = value; }
    }
    public bool isWatering
    {
        get { return _isWatering; }
        set { _isWatering = value; }
    }
    public bool isAttacking
    {
        get { return _isAttacking; }
        set { _isAttacking = value; }
    }
    public int handlingObj
    {
        get { return _handlingObj; }
        set { _handlingObj = value; }
    }

    void Awake()
    {
        rig = GetComponent<Rigidbody2D>();
        items = GetComponent<PlayerItems>();
        HUD = FindObjectOfType<HUDController>();
    }

    private void Start()
    {
        initialSpeed = speed;
    }

    private void Update()
    {
        if (!isPaused)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
                _handlingObj = 0;
            if (Input.GetKeyDown(KeyCode.Alpha2))
                _handlingObj = 1;
            if (Input.GetKeyDown(KeyCode.Alpha3))
                _handlingObj = 2;
            if (Input.GetKeyDown(KeyCode.Alpha4))
                _handlingObj = 3;

            OnInput();

            OnRun();
            OnRolling(); 
            OnCutting();
            OnDig();
            OnWatering();
            OnSword();
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            SceneManager.LoadScene("testDontDestroyOnLoad");
        }
    }

    private void FixedUpdate()
    {
        if (!isPaused)
        {
            OnMove();
        }
    }

    #region Combat
    public void OnSword()
    {
        if (_handlingObj == 3)
        {
            HUD.OnChangeToolsUI();
            if (Input.GetMouseButtonDown(0))
            {
                _isAttacking = true;
            }
            if (Input.GetMouseButtonUp(0))
            {
                _isAttacking = false;
            }
        }
        else
            _isAttacking = false;
    }
    #endregion

    #region Farm
    void OnDig()
    {
        if(_handlingObj == 1)
        {
            HUD.OnChangeToolsUI();
            if (Input.GetMouseButtonDown(0))
            {
                _isDigging = true;
                speed = 0;
            }
            if (Input.GetMouseButtonUp(0))
            {
                _isDigging = false;
                speed = initialSpeed;
            }
        }
        else
            _isDigging = false;
    }

    void OnWatering()
    {
        if (_handlingObj == 2)
        {
            HUD.OnChangeToolsUI();
            if (Input.GetMouseButtonDown(0) && items.curretWater > 0)
            {
                _isWatering = true;
                speed = 0;

            }
            if (Input.GetMouseButtonUp(0) || items.curretWater < 0)
            {
                _isWatering = false;
                speed = initialSpeed;
            }
            if (_isWatering)
                items.curretWater -= 0.03f;
        }
        else
            _isWatering = false;
    }
    #endregion

    #region Crafting
    void OnCutting()
    {
        if (_handlingObj == 0)
        {
            HUD.OnChangeToolsUI();
            if (Input.GetMouseButtonDown(0))
            {
                _isCutting = true;
                speed = 0f;
            }
        
            if (Input.GetMouseButtonUp(0))
            {
                _isCutting = false;
                speed = initialSpeed;
            }
        }
        else
            _isCutting = false;
    }
    #endregion

    #region Movement
    void OnInput() 
    {
        _direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
    }

    void OnMove() 
    {
        rig.MovePosition(rig.position + _direction * speed * Time.fixedDeltaTime);
    }

    void OnRun()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            speed = runSpeed;
            _isRunning = true;
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            speed = initialSpeed;
            _isRunning = false;
        }
    }
    void OnRolling()
    {
        if (Input.GetMouseButtonDown(1))
        {
            speed = runSpeed;
            _isRolling = true;

        }
        if (Input.GetMouseButtonUp(1))
        {
            speed = initialSpeed;
            _isRolling = false;
        }
    }

    #endregion
}
