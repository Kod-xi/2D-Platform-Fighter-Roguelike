using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class Hurtbox : MonoBehaviour
{
    [SerializeField] private SpriteRenderer body;

    [SerializeField] private float hitstunDuration = .25f;

    private float damageTaken;
    private Color normalColour;

    private Rigidbody2D fighterRb;
    private PlayerMovement playerMovement;

    private Coroutine flashCoroutine;
    private Coroutine hitstunCoroutine;

    public float DamageTaken 
    {
        get => damageTaken;
    }

    private void Awake()
    {
        if (body != null) normalColour = body.color;

        fighterRb = GetComponentInParent<Rigidbody2D>();
        playerMovement = GetComponentInParent<PlayerMovement>();
    }

    public void TakeHit(float damage, float baseKnockback,
        float knockbackGrowth, float launchAngle, float facingDirection){
        damageTaken += damage;
        Debug.Log($"{transform.root.name} has taken {damage} damage!!! (total {damageTaken})");

        ApplyKnockback(baseKnockback, knockbackGrowth, 
            launchAngle, facingDirection);

        if(flashCoroutine != null) StopCoroutine(flashCoroutine);

        flashCoroutine = StartCoroutine(Flash());

        if (hitstunCoroutine != null)
          StopCoroutine(hitstunCoroutine);

        hitstunCoroutine = StartCoroutine(Hitstun());
    }

    private void ApplyKnockback(float baseKnockback, float knockbackGrowth,
        float launchAngle, float facingDirection){
        if(fighterRb == null) return;

        float knockback = baseKnockback + damageTaken * knockbackGrowth;
        float radians = launchAngle * Mathf.Deg2Rad;

        Vector2 direction = new Vector2(
            Mathf.Cos(radians) * facingDirection,
            Mathf.Sin(radians)
        ).normalized;

        fighterRb.AddForce(
            direction * knockback,
            ForceMode2D.Impulse
        );

      Debug.Log($"Knockback: {knockback}, Direction: {direction}");
    }

    public void ResetDamage()
    {
        damageTaken = 0;
    }
 
    private IEnumerator Flash()
    {
        body.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        body.color = normalColour;
    }

    private IEnumerator Hitstun()
    {
        if(playerMovement != null) playerMovement.DisableMovement();
        yield return new WaitForSeconds(hitstunDuration);

        if(playerMovement != null) playerMovement.EnableMovement();
        hitstunCoroutine = null;


    }
}
