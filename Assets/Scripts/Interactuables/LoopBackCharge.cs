using UnityEngine;

public class LoopBackCharge : MonoBehaviour, IInteractuable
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
        GameManager.instance.InvokeLoopBackEvent();
        SoundManager.instance.PlayLoopbackSound();
        Destroy(this.gameObject);
    }
}
