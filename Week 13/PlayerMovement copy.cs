using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    private float speedX = 0f;
    private float speedY = 0f;
    public Rigidbody2D rb;

    public SpriteRenderer spriteRenderer;

    public Sprite beartop;
    public Sprite beardown;
    public Sprite bearleft;
    public Sprite bearright;

    // Weapon controls
    public Transform weapon;
    private Vector3 weaponOriginalScale;
    private Quaternion weaponOriginalRotation;

    // Remember last facing direction
    private Vector2 facingDirection = Vector2.right;

    void Start()
    {
        if (weapon != null)
        {
            weaponOriginalScale = weapon.localScale;
            weaponOriginalRotation = weapon.localRotation;
        }
    }

    void Update()
    {
        Movement();
    }

    void Movement()
    {
        // Horizontal Movement
        if (Keyboard.current.aKey.isPressed)
        {
            speedX = -moveSpeed;
            spriteRenderer.sprite = bearleft;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            speedX = moveSpeed;
            spriteRenderer.sprite = bearright;
        }
        else
        {
            speedX = 0;
        }

        // Vertical Movement
        if (Keyboard.current.wKey.isPressed)
        {
            speedY = moveSpeed;
            spriteRenderer.sprite = beartop;
        }
        else if (Keyboard.current.sKey.isPressed)
        {
            speedY = -moveSpeed;
            spriteRenderer.sprite = beardown;
        }
        else
        {
            speedY = 0;
        }

        rb.linearVelocity = new Vector2(speedX, speedY);

        // Remember the last direction pressed
        if (speedX != 0 || speedY != 0)
        {
            // Prioritize vertical direction when moving diagonally
            if (speedY != 0)
            {
                facingDirection = new Vector2(0, speedY);
            }
            else
            {
                facingDirection = new Vector2(speedX, 0);
            }
        }

        // Apply weapon facing direction
        if (weapon != null)
        {
            // Reset scale and rotation
            weapon.localScale = weaponOriginalScale;
            weapon.localRotation = weaponOriginalRotation;

            // Facing left
            if (facingDirection.x < 0)
            {
                weapon.localScale = new Vector3(
                    -Mathf.Abs(weaponOriginalScale.x),
                    weaponOriginalScale.y,
                    weaponOriginalScale.z
                );
            }
            // Facing right
            else if (facingDirection.x > 0)
            {
                weapon.localScale = weaponOriginalScale;
            }
            // Facing up
            else if (facingDirection.y > 0)
            {
                weapon.localRotation = weaponOriginalRotation * Quaternion.Euler(0, 0, 90);
            }
            // Facing down
            else if (facingDirection.y < 0)
            {
                weapon.localRotation = weaponOriginalRotation * Quaternion.Euler(0, 0, -90);
            }
        }
    }
}