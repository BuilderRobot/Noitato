using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class InputManager : MonoBehaviour
{
    public static InputManager Instance;

    private EquipmentManager equipmentManager;
    
    //input actions
    public event Action OnBuyItem;
    public event Action OnCastSpell;
    public event Action OnToggleInventory;

    //movement
    Vector3 moveDirection;
    public Transform player;

    private Rigidbody2D rb;
    private Stats stats;

    void Awake()
    {
        //declare the sole input manager to be this script
        Instance = this;
        equipmentManager = GetComponent<EquipmentManager>();

        moveDirection = Vector2.zero;

        //get rb
        rb = gameObject.GetComponent<Rigidbody2D>();

        //get stats
        stats = gameObject.GetComponent<Stats>();
    }

    void Update()
    {
        //movement
        HandleMovement();
        
        //wand casting
        if (Input.GetMouseButton(0) && !EventSystem.current.IsPointerOverGameObject())
        {
            OnCastSpell?.Invoke();
        }

        //shop
        if(Input.GetKeyDown(KeyCode.E))
        {
            OnBuyItem?.Invoke();
        }

        //inventory
        if(Input.GetKeyDown(KeyCode.Tab))
        {
            OnToggleInventory?.Invoke();
        }
    }

    private void HandleMovement()
    {
        float speed = stats.GetSpeed();

        if (Input.GetKeyDown(KeyCode.W)) moveDirection.y += 1;
        else if (Input.GetKeyUp(KeyCode.W)) moveDirection.y -= 1;

        if (Input.GetKeyDown(KeyCode.A)) moveDirection.x -= 1;
        else if (Input.GetKeyUp(KeyCode.A)) moveDirection.x += 1;

        if (Input.GetKeyDown(KeyCode.S)) moveDirection.y -= 1;
        else if (Input.GetKeyUp(KeyCode.S)) moveDirection.y += 1;

        if (Input.GetKeyDown(KeyCode.D)) moveDirection.x += 1;
        else if (Input.GetKeyUp(KeyCode.D)) moveDirection.x -= 1;

        rb.velocity = moveDirection.normalized * speed;

        if (moveDirection.magnitude > 0f)
        {
            equipmentManager.UpdateDistanceMoved(Time.deltaTime * speed);
        }
    }

}
