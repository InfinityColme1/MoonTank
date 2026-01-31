using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager instance;

    [SerializeField] private Level[] levels;

    private int currentLevelIdx = -1;
    private Level currentLevel;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    public bool NextLevel() 
    {
        if (currentLevel != null)
            currentLevel.SetActive(false);

        currentLevelIdx += 1;

        if (currentLevelIdx >= levels.Length) 
            return false;

        currentLevel = levels[currentLevelIdx];

        currentLevel.SetActive(true);

        return true;
    }

    public void ReinitializeLevel() 
    {
        Level prefab = currentLevel.GetPrefab();

        Destroy(currentLevel.gameObject);

        currentLevel = Instantiate(prefab);
        currentLevel.transform.SetParent(this.gameObject.transform);
        currentLevel.SetActive(true);
    }

    public Level GetLevelStruct() 
    {
        return currentLevel.GetComponent<Level>();
    }

    public Vector2 MoveToNextZone() 
    {
        return currentLevel.GetNextZoneDirection();
    }
}
