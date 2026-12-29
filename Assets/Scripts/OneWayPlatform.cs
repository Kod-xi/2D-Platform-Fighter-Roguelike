using UnityEngine;

public class OneWayPlatform : MonoBehaviour
{
    private Collider2D platformCollider;

    void Start()
    {
        Transform colliderTransform = transform.Find("PlatformCollider");

        if (colliderTransform != null)
        {
            platformCollider = colliderTransform.GetComponent<Collider2D>();
        }

        if (platformCollider == null)
        {
            Debug.LogError("OneWayPlatform: Could not find PlatformCollider!");
        }
    }

    void LateUpdate()
    {
        if (platformCollider == null || LevelContext.fighters == null)
            return;
        
        foreach(GameObject fighter in LevelContext.fighters)
        {
            if(fighter == null) continue;

            Collider2D fighterCollider = fighter.GetComponent<Collider2D>();
            

            if(fighterCollider == null) continue;
            Debug.Log("Found Collider!!!");

            bool isBelowPlatform =
                fighterCollider.bounds.min.y <
                platformCollider.bounds.max.y - 0.1f;

            if(isBelowPlatform) Debug.Log("Fighter is below platform");
                
            Physics2D.IgnoreCollision(
                platformCollider,
                fighterCollider,
                isBelowPlatform
            );
            
        }
    }
}
