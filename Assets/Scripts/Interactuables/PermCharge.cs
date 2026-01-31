using UnityEngine;

public class PermCharge : MonoBehaviour, IInteractuable
{

    private Sprite sprite;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>().sprite;
    }


    public void Interact(PlayerController player)
    {
        player.SetItem(this, sprite);
        gameObject.SetActive(false);
    }
        
    public void Use()
    {
        GameManager.instance.InvokeChangeWallColorEvent();
        SoundManager.instance.PlayPermutationSound();

        Destroy(this.gameObject);
    }
}
