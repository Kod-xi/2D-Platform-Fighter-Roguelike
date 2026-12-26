using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class Hurtbox : MonoBehaviour
{
    [SerializeField] private SpriteRenderer body;

    private int damageTaken;
    private Color normalColour;

    private void Awake()
    {
        if (body != null) normalColour = body.color;
    }

    public void TakeHit(int damage)
    {
        damageTaken += damage;
        Debug.Log($"{transform.root.name} has taken {damage} damage!!! (total {damageTaken})");
 
        if (body == null) return;
        StopAllCoroutines();
        StartCoroutine(Flash());
    }
 
    private IEnumerator Flash()
    {
        body.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        body.color = normalColour;
    }
}
