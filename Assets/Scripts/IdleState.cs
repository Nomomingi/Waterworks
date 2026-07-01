using UnityEngine;

public class IdleState : PlayerBaseState
{
    public IdleState(PlayerController player) : base(player) { }

    public override void Enter()
    {
        _player.SetGravity(_player.ordinaryGravity);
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

        Quaternion rotation = Quaternion.LookRotation(_player.cameraObject.gameObject.transform.forward);        
        _player.headRigidBody.rotation = Quaternion.Slerp(_player.headRigidBody.transform.rotation, rotation, _player.bodyRotationSpeed * Time.deltaTime);
    }

    public override void Exit()
    {
        _player.SetGravity(_player.ordinaryGravity);
    }
}