using UnityEngine;

public class Blastzone : MonoBehaviour
{
    private void OnTriggerExit2D(Collider2D other)
    {
        FighterRespawn fighter =
            other.GetComponentInParent<FighterRespawn>();

        if (fighter == null) return;

        fighter.Respawn();
    }
}
