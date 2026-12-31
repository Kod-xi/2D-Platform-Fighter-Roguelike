using UnityEngine;
 
[RequireComponent(typeof(PlayerMovement), typeof(StateMachineRunner))]
public class FighterCPU : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private LayerMask groundLayer;
 
    [SerializeField] private float stopDistance = 1.5f;
    [SerializeField] private float jumpIfAbove = 1.5f;
    [SerializeField] private float maxDrop = 6f;
    [SerializeField] private float jumpCooldown = 1f;
 
    [SerializeField] private float attackRange = 2.8f;
    [SerializeField] private float dashRange = 4.5f;
    [SerializeField] private float attackCooldown = 1.2f;
 
    private PlayerMovement movement;
    private StateMachineRunner runner;
    private FighterGroundCheck groundCheck;
    private float nextAttack;
    private float nextJump;
    private float dropDir;
 
    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        runner = GetComponent<StateMachineRunner>();
        groundCheck = GetComponentInChildren<FighterGroundCheck>();
    }
 
    private void Update()
    {
        if (target == null || runner.IsAttacking)
        {
            movement.SetMove(Vector2.zero);
            return;
        }
 
        Vector2 offset = target.position - transform.position;
 
        if (Time.time >= nextAttack && TryAttack(offset)) return;
 
        Navigate(offset);
    }
 
    private bool TryAttack(Vector2 offset)
    {
        float x = Mathf.Abs(offset.x);
        float y = offset.y;
        Attack attack;
 
        if (y > 1f && y < 2.5f && x < 2f)
            attack = Attack.Up;
        else if (Mathf.Abs(y) <= 1f && x <= attackRange)
            attack = Random.value < 0.7f ? Attack.Jab : Attack.Down;
        else if (Mathf.Abs(y) <= 1f && x <= dashRange)
            attack = Attack.Forward;
        else
            return false;
 
        movement.SetMove(Vector2.zero);
        movement.Face(offset.x);
        runner.RequestAttack(attack);
        nextAttack = Time.time + attackCooldown;
        return true;
    }
 
    private void Navigate(Vector2 offset)
    {
        bool grounded = groundCheck.IsTouchingGround;
        float towards = Mathf.Sign(offset.x);
        float move = Mathf.Abs(offset.x) > stopDistance ? towards : 0f;
        bool wantsJump = offset.y > jumpIfAbove && Mathf.Abs(offset.x) < 4f;
 
        if (offset.y < -1.5f)
        {
            if (dropDir == 0f) dropDir = towards;
            move = dropDir;
        }
        else
        {
            dropDir = 0f;
 
            if (grounded && move != 0f && !GroundBelow(move * 1f))
            {
                if (GroundBelow(move * 4f)) wantsJump = true;
                else move = 0f;
            }
        }
 
        movement.SetMove(new Vector2(move, 0f));
        if (move == 0f) movement.Face(towards);
 
        if (wantsJump && grounded && Time.time >= nextJump)
        {
            runner.RequestJump();
            nextJump = Time.time + jumpCooldown;
        }
    }
 
    private bool GroundBelow(float xOffset)
    {
        Vector2 origin = (Vector2)transform.position + new Vector2(xOffset, 0f);
        return Physics2D.Raycast(origin, Vector2.down, maxDrop, groundLayer);
    }
}
 
