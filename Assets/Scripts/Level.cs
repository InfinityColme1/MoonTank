using UnityEngine;

public class Level: MonoBehaviour
{
    public Vector3 startPosition;
    public Vector3 cameraStartPosition;

    public int startRedAmmo;
    public int startGreenAmmo;
    public int startBlueAmmo;

    [SerializeField] private Vector2[] zoneDirections;
    [SerializeField] private Level selfPrefab;

    private int currentZone = -1;


    public void SetActive(bool active) 
    {
        gameObject.SetActive(active);
    }

    public Vector2 GetNextZoneDirection() 
    {
        currentZone += 1;
        if (currentZone >= zoneDirections.Length)
            return Vector2.zero;

        return zoneDirections[currentZone];
    }

    public Level GetPrefab() 
    {
        return selfPrefab;
    }
}
