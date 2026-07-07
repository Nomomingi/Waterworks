using UnityEngine;

public class SlidingState : PlayerBaseState
{
    public Vector3 tempMoveDirection;
    public SlidingState(PlayerController player): base(player) {}

    public override void Enter()
    {
        tempMoveDirection = _player.moveDirection;
        // Initialise it to this at the start
        _player.slideTimer = 0;

        _player.SetGravity(_player.ordinaryGravity);
        _player.bodyPhysicsMaterial.staticFriction = 0;
        _player.bodyPhysicsMaterial.dynamicFriction = 0;
    }

    public override void Update()
    {
        // Transition upon jumping
        if (!_player.isSliding) {
            if (_player.isJumping  && _player.jumpCount > 0) {_player.TransitionTo(new JumpState(_player)); }
            else if (_player.isMoving) { _player.TransitionTo(new MoveState(_player)); }
            else if (_player.isAiming) { _player.TransitionTo(new AimState(_player)); }
        } else if (_player.isJumping  && _player.jumpCount > 0) {_player.TransitionTo(new JumpState(_player)); }
        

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
        _player.newCameraForward = Vector3.Slerp(_player.newCameraForward, _player.cameraForward, _player.directionSmoothingSpeed * Time.deltaTime);
        _player.newCameraRight = Vector3.Slerp(_player.newCameraRight, _player.cameraRight, _player.directionSmoothingSpeed * Time.deltaTime);
        
        Vector3 tempPos = (_player.newCameraForward * _player.inputDirection.z) + (_player.newCameraRight * _player.inputDirection.x);
        _player.moveDirection = tempPos;
        _player.rigidBody.AddForce(_player.moveDirection *_player.slideSpeed, ForceMode.Acceleration);

        if (_player.moveDirection != Vector3.zero) 
        {
            Quaternion rotation = Quaternion.LookRotation(_player.moveDirection);
            //rigidBody.MoveRotation(rotation);
            _player.rigidBody.rotation = Quaternion.Slerp(_player.transform.rotation, rotation, _player.bodyRotationSpeed * Time.deltaTime);
        }
        
    }

    public override void Exit()
    {
        _player.bodyPhysicsMaterial.staticFriction = 1;
        _player.bodyPhysicsMaterial.dynamicFriction = 1;
        _player.slideTimer = 0;
        _player.SetGravity(_player.ordinaryGravity);
    }
}
