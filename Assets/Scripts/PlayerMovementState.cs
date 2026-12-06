using UnityEngine;
using System;

public class PlayerMovementState : MonoBehaviour
{
    public enum MoveState 
    {
        Idle,
        Walk,
        Jump,
        DoubleJump,
        Fall,
        Land
    }
    public MoveState CurrentMoveState {get; private set;}
    [SerializeField] private Animator animator;
    private const string idleAnim = "Idle";
    private const string walkAnim = "Walk";
    private const string fallAnim = "Fall";
    private const string jumpAnim = "Jump";
    private const string doubleJumpAnim = "DoubleJump";
    private const string landAnim = "Land";
    public static Action<MoveState> OnPlayerMoveStateChanged;

    public void SetMoveState(MoveState moveState)
    {
        if (moveState == CurrentMoveState) return;

        switch (moveState)
        {
            case MoveState.Idle:
                HandleIdle();
                break;
            case MoveState.Walk:
                HandleWalk();
                break;
            case MoveState.Jump:
                HandleJump();
                break;
            case MoveState.DoubleJump:
                HandleDoubleJump();
                break;
            case MoveState.Fall:
                HandleFall();
                break;
            case MoveState.Land:
                HandleLand();
                break;

            default:
                Debug.LogError($"Invalid move state: {moveState}");
                break;
        }

        OnPlayerMoveStateChanged?.Invoke(moveState);
        CurrentMoveState = moveState;
    }
    private void HandleIdle()
    {
        
    }
    private void HandleWalk()
    {
        
    }
    private void HandleJump()
    {
        
    }
    private void HandleDoubleJump()
    {
        
    }
    private void HandleFall()
    {
        
    }
    private void HandleLand()
    {
        
    }
}
