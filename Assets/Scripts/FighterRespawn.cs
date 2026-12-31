using UnityEngine;

public class FighterRespawn : MonoBehaviour
{
    private Rigidbody2D rb;
    private Hurtbox hurtbox;
    private PlayerMovement playerMovement;

    private Vector2 spawnPosition;
    private float spawnRotation;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        hurtbox = GetComponentInChildren<Hurtbox>();
        playerMovement = GetComponent<PlayerMovement>();

        spawnPosition = transform.position;
        spawnRotation = transform.eulerAngles.z;
    }

    public void Respawn()
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        transform.position = spawnPosition;
        transform.rotation = Quaternion.Euler(0f, 0f, spawnRotation);

        if (hurtbox != null)
            hurtbox.ResetDamage();

        if (playerMovement != null)
            playerMovement.ResetMovementSpeed();

        Debug.Log($"{gameObject.name} respawned!");
    }
}