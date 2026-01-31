using System;
using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public UnityEvent changeWallColorEvent = new UnityEvent();
    public UnityEvent loopBackEvent = new UnityEvent();

    private MovingCamera movingCamera;

    private PlayerController player;

    private GameObject mainMenu;
    private GameObject hud;
    private GameObject pauseMenu;
    private GameObject interMenu;

    private int moves;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);

        movingCamera = GameObject.FindWithTag("MainCamera").GetComponent<MovingCamera>();

        player = GameObject.FindWithTag("Player").GetComponent<PlayerController>();

        mainMenu = GameObject.Find("MainMenu");
        hud = GameObject.Find("HUD");
        pauseMenu = GameObject.Find("PauseMenu");
        interMenu = GameObject.Find("InterLevelDisplay");
    }

    private void Start()
    {
        mainMenu.SetActive(true);
        hud.SetActive(false);
        pauseMenu.SetActive(false);
        interMenu.SetActive(false);
        moves = 0;
    }

    public void IncrementMoves() 
    {
        moves += 1;
    }

    public void InvokeChangeWallColorEvent()
    {
        changeWallColorEvent.Invoke();
    }

    public void InvokeLoopBackEvent()
    {
        loopBackEvent.Invoke();
    }

    public void MoveToNextZone()
    {
        movingCamera.MoveNextPosition(LevelManager.instance.MoveToNextZone());
    }


    public void StartGame() 
    {
        mainMenu.SetActive(false);
        pauseMenu.SetActive(false);
        hud.SetActive(true);
        interMenu.SetActive(false);

        OnLoadLevel(true);

    }

    public void OnLoadLevel(bool first)
    {
        if (LevelManager.instance.NextLevel())
        {

            UIManager.instance.UpdateMoves(moves);
            if (!first)
                ShowInterLevel();

            initLevel();


        }
        else 
        {
            MainMenu();
        }
    }

    public void ResetLevel() 
    {
        LevelManager.instance.ReinitializeLevel();
        initLevel();

    }

    private void initLevel() 
    {
        Level levelInfo = LevelManager.instance.GetLevelStruct();
        movingCamera.transform.position = levelInfo.cameraStartPosition;

        moves = 0;

        player.Init(levelInfo.startPosition);
        player.IncrementRedAmmo(levelInfo.startRedAmmo);
        player.IncrementGreenAmmo(levelInfo.startGreenAmmo);
        player.IncrementBlueAmmo(levelInfo.startBlueAmmo);

        SoundManager.instance.PlayAvgEngine();

        HidePause();
    }

    public void ShowInterLevel() 
    {
        hud.SetActive(false);

        interMenu.SetActive(true);

    }

    public void HideInterLevel() 
    {
        hud.SetActive(true);

        interMenu.SetActive(false);
    }

    public void PauseGame() 
    {
        hud.SetActive(false);

        pauseMenu.SetActive(true);

    }

    public void HidePause() 
    {
        hud.SetActive(true);

        pauseMenu.SetActive(false);
    }

    public void MainMenu() 
    {
        hud.SetActive(false);
        pauseMenu.SetActive(false);

        mainMenu.SetActive(true);
        moves = 0;
        SoundManager.instance.StopEngineSounds();

    }

    public void CloseGame() 
    {
        Application.Quit();
    }

}
