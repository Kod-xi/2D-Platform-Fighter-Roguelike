using System;
using System.Collections.Generic;
using UnityEngine;
 
public class HitboxController : MonoBehaviour
{
    [Serializable]
    public class HitGroup
    {
        public Attack attack;
        public Transform root;
        public float damage = 5;

        public float baseKnockback = 4f;
        public float knockbackGrowth = 5f;

        [Range(-90f, 90f)]
        public float launchAngle = 45f;
    }
 
    [SerializeField] private HitGroup[] groups;
    [SerializeField] private LayerMask hurtboxLayer;
 
    private HitGroup active;
    private readonly HashSet<Hurtbox> alreadyHit = new();
    private readonly List<Collider2D> results = new();
 
    public void StartHit(int attack)
    {
        active = Array.Find(groups, g => g.attack == (Attack)attack);
        alreadyHit.Clear();
        if (active == null)
        {
            Debug.LogWarning($"No hit group set up for {(Attack)attack}");
            return;
        }

        Debug.Log($"{active.attack} is starting");
    }
 
    public void EndHit()
    {   
        if (active == null) return;

        Debug.Log($"{active.attack} is ending");
        active = null;
    }
 
    private void FixedUpdate()
    {
        if (active == null) return;
 
        ContactFilter2D filter = new();
        filter.SetLayerMask(hurtboxLayer);
        filter.useTriggers = true;
 
        foreach (Collider2D hitbox in active.root.GetComponentsInChildren<Collider2D>())
        {
            results.Clear();
            hitbox.Overlap(filter, results);
 
            foreach (Collider2D other in results)
            {
                if (!other.TryGetComponent(out Hurtbox hurtbox)) continue;
                if (other.transform.root == transform.root) continue;
                if (!alreadyHit.Add(hurtbox)) continue;
 
                float facingDirection = transform.root.localScale.x >= 0 ? 1f : -1f;

                hurtbox.TakeHit(
                    active.damage,
                    active.baseKnockback,
                    active.knockbackGrowth,
                    active.launchAngle,
                    facingDirection
                );
            }
        }
    }
}
