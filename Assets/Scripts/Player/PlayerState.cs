using UnityEngine;


[System.Serializable]
public struct PlayerState 
{
    public Vector3 playerPosition;
    public int redAmmo;
    public int greenAmmo;
    public int blueAmmo;

    public PlayerState(Vector3 pos, int reAmm, int grAmm, int blAmm) 
    {
        playerPosition = pos;
        redAmmo = reAmm;
        greenAmmo = grAmm;
        blueAmmo = blAmm;
    }
}
