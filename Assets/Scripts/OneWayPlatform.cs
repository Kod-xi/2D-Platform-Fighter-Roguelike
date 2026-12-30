using UnityEngine;

public class OneWayPlatform : MonoBehaviour
{
    [SerializeField] private Collider2D platformCollider;

    void Start()
    {
        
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
