using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class FighterGroundCheck : MonoBehaviour
{
  private bool isTouchingGround;

  public bool IsTouchingGround
  {
    get => isTouchingGround;
  }

  void OnCollisionStay2D(Collision2D collision)
  {
    if (collision.gameObject.layer != LayerMask.NameToLayer("Ground")) return;

    foreach (ContactPoint2D contact in collision.contacts)
    {
        if (contact.collider.bounds.max.y < GetComponent<Collider2D>().bounds.min.y)
        {
            isTouchingGround = true;
            // Debug.Log("Player is Grounded!!!!");
            return;
        }
    }
  }

  void OnCollisionExit2D(Collision2D collision)
  {
    if (collision.gameObject.layer != LayerMask.NameToLayer("Ground")) return;
    isTouchingGround = false;
    // Debug.Log("Player is not Grounded!!!!");
  }
}
