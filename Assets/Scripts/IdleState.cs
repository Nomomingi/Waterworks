using UnityEngine;

public class IdleState : PlayerBaseState
{
    public IdleState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        // Nothing to setup
    }

    public override void Update()
    {
        if (_player.isJumping) { _player.TransitionTo(new JumpState(_player)); } // The player is jumping
        else if (_player.isAiming) { _player.TransitionTo(new AimState(_player)); } // The player is aiming
        else if (_player.isMoving) { _player.TransitionTo(new MoveState(_player)); } // The player is moving
    }

    public override void FixedUpdate()
    {
       // _player.rigidBody.linearVelocity = Vector3.Lerp(_player.rigidBody.linearVelocity, Vector3.zero, _player.idleSlowAmount * Time.deltaTime);
       // ^^^ This is my sordid attempt to modify the player's velocity to 0 when entering the state.
    }

    public override void Exit() { }
}