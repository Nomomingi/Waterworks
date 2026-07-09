using System;
using UnityEngine;

public class JumpMoveState : PlayerBaseState
{
    public float currentAmount = 0; // This is the factor to be lerped in the Update 

    public JumpMoveState(PlayerController player): base(player) {}

    public override void Enter()
    {
        _player.SetGravity(_player.jumpAscentGravity);
    }
    public override void Update()
    {
        // For more responsive jumps
        if (_player.GetLinearVelocity().y > 0) { _player.SetGravity(_player.jumpAscentGravity); }
        else 
        { 
            currentAmount = Mathf.Lerp(_player.jumpAscentGravity, _player.jumpDescentGravity, _player.jumpDescentLerp * Time.deltaTime);
            _player.SetGravity(currentAmount);
        }

        if (_player.isInWater) {
            if (_player.isMoving) {_player.TransitionTo(new MoveState(_player));}
            else if (_player.isAiming) { _player.TransitionTo(new AimState(_player));}
            else { _player.TransitionTo(new IdleState(_player));} 
        } else if (_player.isAiming) { _player.TransitionTo(new AimState(_player)); }
        else if (_player.isPotentialJumping && PlayerAbilities.isMassiveJumpFound) { _player.TransitionTo (new PotentialJumpState(_player)); }
        
    }

    public override void FixedUpdate()
    {
        _player.cameraForward = _player.cameraObject.gameObject.transform.forward;
        _player.cameraRight = _player.cameraObject.gameObject.transform.right;
        
        // Flatten so that camera's y doesn't have an effect on movement speed.
        _player.cameraForward.y = 0f;
        _player.cameraRight.y = 0f;

        _player.cameraForward.Normalize();
        _player.cameraRight.Normalize();

        // Smoothing out to make it so that the camera doesn't have such a strong influence on movement
        _player.newCameraForward = Vector3.Slerp(_player.newCameraForward, _player.cameraForward, _player.directionSmoothingSpeed * Time.fixedDeltaTime);
        _player.newCameraRight = Vector3.Slerp(_player.newCameraRight, _player.cameraRight, _player.directionSmoothingSpeed * Time.fixedDeltaTime);
        
        Vector3 tempPos = (_player.newCameraForward * _player.inputDirection.z) + (_player.newCameraRight * _player.inputDirection.x);
        Vector3 moveDirection = tempPos * _player.movementSpeed * Time.fixedDeltaTime;
        _player.rigidBody.MovePosition(_player.rigidBody.position + moveDirection);


        if (moveDirection != Vector3.zero) 
        {
            Quaternion rotation = Quaternion.LookRotation(moveDirection);
            //rigidBody.MoveRotation(rotation);
            _player.rigidBody.rotation = Quaternion.Slerp(_player.transform.rotation, rotation, _player.bodyRotationSpeed * Time.fixedDeltaTime);
        }
    }
    public override void Exit()
    {
        _player.SetGravity(_player.jumpDescentGravity);
        currentAmount = 0; // Kinda unnecessary; the code creates a new currentAmount each time.
        AudioSource.PlayClipAtPoint(_player.landedSound, _player.transform.position, 1);
    }
}
