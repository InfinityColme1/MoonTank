using UnityEngine;
using UnityEngine.Events;

public class Bullet : Colorable
{
    [SerializeField] private float bulletSpeed = 5.0f;
    [SerializeField] private GameColors bulletColor;

    private Rigidbody2D rigidBody;
    private Vector2 direction;

    public void SetDirection(Vector2 dir)
    {
        direction = dir;
    }

    protected override void InternalColorChange(Sprite newSprite)
    {
        return;
    }

    private void Awake()
    {
        rigidBody = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Vector3 newPos = rigidBody.position + (direction * bulletSpeed * Time.deltaTime);
        rigidBody.MovePosition(newPos);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        DestroyableWall wall = collision.collider.GetComponent<DestroyableWall>();
        if (wall && wall.getColor() == bulletColor)
        {
            wall.DestroyWall();
        }

        Destroy(this.gameObject);
    }
}
