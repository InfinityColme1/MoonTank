using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController: MonoBehaviour
{
    [SerializeField] private int redAmmo = 0;
    [SerializeField] private int greenAmmo = 0;
    [SerializeField] private int blueAmmo = 0;
    [SerializeField] private GameObject redBulletPrefab;
    [SerializeField] private GameObject greenBulletPrefab;
    [SerializeField] private GameObject blueBulletPrefab;

    [SerializeField] private float _movingTime = 0.5f;
    [SerializeField] private int _tileDistance = 1;

    [SerializeField] private IInteractuable item;

    private PlayerInput playerInput;
    private Transform shootPoint;

    private const float ROTATIONSPEED = 0.35f;

    private Vector2 lastDirection;
    private Vector2 direction;
    private bool isMoving = false;
    private bool onCollision = false;

    private PlayerState lastState;


    public void IncrementRedAmmo(int ammount)
    {
        redAmmo += ammount;
        UIManager.instance.UpdateRedAmmo(redAmmo);
    }

    public void IncrementGreenAmmo(int ammount)
    {
        greenAmmo += ammount;
        if (UIManager.instance == null)
            Debug.Log("NUUULL");
        UIManager.instance.UpdateGreenAmmo(greenAmmo);
    }

    public void IncrementBlueAmmo(int ammount)
    {
        blueAmmo += ammount;
        UIManager.instance.UpdateBlueAmmo(blueAmmo);
    }

    public void Init(Vector3 pos) 
    {
        redAmmo = 0;
        greenAmmo = 0;
        blueAmmo = 0;

        transform.position = pos;
        gameObject.SetActive(true);
    }

    public void Exit() 
    {
        gameObject.SetActive(false);
    }

    public void SetItem(IInteractuable it, Sprite itemSprite)
    {
        item = it;
        UIManager.instance.SetItemDisplay(itemSprite);

    }

    public void OnEnable()
    {
        playerInput.Enable();
    }

    public void OnDisable()
    {
        playerInput.Disable();
    }

    private void Awake()
    {
        playerInput = new PlayerInput();
        playerInput.Player.ShootRed.performed += ctx => ShootRed();
        playerInput.Player.ShootGreen.performed += ctx => ShootGreen();
        playerInput.Player.ShootBlue.performed += ctx => ShootBlue();
        playerInput.Player.Use.performed += ctx => UseItem();
        playerInput.Player.Pause.performed += ctx => RequestPause();

        shootPoint = transform.Find("ShootPoint");
    }

    private void Start()
    {
        lastState = new PlayerState(transform.position, redAmmo, greenAmmo, blueAmmo);
        GameManager.instance.loopBackEvent.AddListener(LoopBack);
    }

    private void Update()
    {
        if (!isMoving)
        {
            direction = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (direction != Vector2.zero)
            {
                lastDirection = direction;
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                RotateTo(angle);
                Vector3 targetPos = transform.position + new Vector3(direction.x, direction.y, 0) * _tileDistance;
                lastState = new PlayerState(transform.position, redAmmo, greenAmmo, blueAmmo);
                GameManager.instance.IncrementMoves();
                StartCoroutine(MoveTo(targetPos));
            }
        }
    }

    private void RotateTo(float angle)
    {
        float elapsed = 0.0f;
        while (elapsed < ROTATIONSPEED)
        {
            Quaternion targetRot = Quaternion.Euler(0, 0, angle);
            transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, elapsed / ROTATIONSPEED);
            elapsed += Time.deltaTime;
        }
    }

    private IEnumerator MoveTo(Vector3 targetPos)
    {
        isMoving = true;

        SoundManager.instance.PlayFastEngine();

        Vector3 startPos = lastState.playerPosition;
        Vector3 lastPos = targetPos;
        float elapsed = 0.0f;
        while (elapsed < _movingTime && !onCollision)
        {
            transform.position = Vector3.Lerp(startPos, lastPos, elapsed / _movingTime);
            elapsed += Time.deltaTime;
            yield return null;
        }

        if (onCollision)
        {
            Vector3 returnPos = transform.position;
            elapsed = 0.0f;
            while (elapsed < _movingTime)
            {
                transform.position = Vector3.Lerp(returnPos, startPos, elapsed / _movingTime);
                elapsed += Time.deltaTime;
                yield return null;
            }

            lastPos = startPos;
            onCollision = false;
        }

        transform.position = lastPos;
        SoundManager.instance.PlayAvgEngine();
        isMoving = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Murs"))
        {
            onCollision = true;
        }
        else if (collision.collider.CompareTag("Interactuable"))
        {
            IInteractuable interactuable = collision.collider.GetComponent<IInteractuable>();
            interactuable.Interact(gameObject.GetComponent<PlayerController>());
        }
    }

    private void ShootRed()
    {
        if (redAmmo > 0 && !isMoving)
        {
            lastState = new PlayerState(transform.position, redAmmo, greenAmmo, blueAmmo);
            redAmmo -= 1;
            Shoot(redBulletPrefab);
            UIManager.instance.UpdateRedAmmo(redAmmo);
        }

    }

    private void ShootGreen()
    {
        if (greenAmmo > 0 && !isMoving)
        {
            lastState = new PlayerState(transform.position, redAmmo, greenAmmo, blueAmmo);
            greenAmmo -= 1;
            Shoot(greenBulletPrefab);
            UIManager.instance.UpdateGreenAmmo(greenAmmo);
        }

    }

    private void ShootBlue()
    {
        if (blueAmmo > 0 && !isMoving)
        {
            lastState = new PlayerState(transform.position,redAmmo, greenAmmo, blueAmmo);
            blueAmmo -= 1;
            Shoot(blueBulletPrefab);
            UIManager.instance.UpdateBlueAmmo(blueAmmo);
        }

    }

    private void Shoot(GameObject bulletPrefab)
    {
        GameObject bullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity) as GameObject;
        bullet.GetComponent<Bullet>().SetDirection(lastDirection);
        SoundManager.instance.PlayShootSound();
    }

    private void UseItem()
    {
        if (item != null)
        {
            item.Use();
            item = null;
            UIManager.instance.ClearItemDisplay();
            UIManager.instance.UpdateRedAmmo(redAmmo);
            UIManager.instance.UpdateGreenAmmo(greenAmmo);
            UIManager.instance.UpdateBlueAmmo(blueAmmo);
        }
    }

    public void LoopBack()
    {
        transform.position = lastState.playerPosition;
        redAmmo = lastState.redAmmo;
        greenAmmo = lastState.greenAmmo;
        blueAmmo = lastState.blueAmmo; 
    }

    private void RequestPause() 
    {
        GameManager.instance.PauseGame();
    }
}
