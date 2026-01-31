using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

public class DestroyableWall : Colorable
{

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        GameManager.instance.changeWallColorEvent.AddListener(ChangeColor);
    }

    public void DestroyWall()
    {
        Destroy(this.gameObject);
    }

    protected override void InternalColorChange(Sprite newSprite)
    {
        spriteRenderer.sprite = newSprite;
    }
}
