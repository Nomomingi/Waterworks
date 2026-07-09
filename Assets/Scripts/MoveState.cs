using UnityEngine;

public class MoveState : PlayerBaseState
{
    public MoveState(PlayerController player): base(player) {}

    public override void Enter()
    {
        _player.SetGravity(_player.ordinaryGravity);
        _player.PlayAudioClip(_player.movingSound, 0.8f, 1.3f, 1);
    }

    public override void Update()
    {
       
        if (_player.isInWater) {
            if (_player.isJumping  && _player.jumpCount > 0) { _player.TransitionTo(new JumpState(_player)); }
            else if (_player.isAiming) { _player.TransitionTo(new AimState(_player)); }
            else if (!_player.isMoving) { _player.TransitionTo(new IdleState(_player)); }
        } else if (!(_player.isInWater))
        {
            _player.cayoteTimer += Time.deltaTime;
            if (_player.cayoteTimer <= _player.maxCayoteTime && _player.isJumping && _player.jumpCount > 0 ) { _player.TransitionTo(new JumpState(_player)); }
            else if (_player.cayoteTimer > _player.maxCayoteTime) { _player.TransitionTo(new JumpMoveState(_player)); }

        } // You aer inair. This is cayote time.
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
        _player.moveDirection = tempPos * _player.movementSpeed * Time.fixedDeltaTime;
        _player.rigidBody.MovePosition(_player.rigidBody.position + _player.moveDirection);

        if (_player.moveDirection != Vector3.zero) 
        {
            Quaternion rotation = Quaternion.LookRotation(_player.moveDirection);
            //rigidBody.MoveRotation(rotation);
            _player.rigidBody.rotation = Quaternion.Slerp(_player.transform.rotation, rotation, _player.bodyRotationSpeed * Time.fixedDeltaTime);
        }
    }

    public override void Exit()
    {
        _player.StopAudioClip();
        _player.SetGravity(_player.ordinaryGravity);
        _player.cayoteTimer = 0f; 
    }
}
