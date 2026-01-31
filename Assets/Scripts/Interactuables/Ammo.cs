using UnityEngine;

public class Ammo : Colorable, IInteractuable
{
#pragma warning disable
    [SerializeField] private int amount = 1;

    public void Interact(PlayerController player)
    {
        switch(currentColor)
        {
            case GameColors.Red:
                player.IncrementRedAmmo(amount);
                break;
            case GameColors.Green:
                player.IncrementGreenAmmo(amount);
                break;
            case GameColors.Blue:
                player.IncrementBlueAmmo(amount);
                break;
            default:
                Debug.LogError("Error incrementing bullets");
                break;
        }

        Destroy(gameObject);
    }

    public void Use()
    {
        return;
    }

    protected override void InternalColorChange(Sprite newSprite)
    {
        throw new System.NotImplementedException();
    }
}
