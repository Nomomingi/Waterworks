using System;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class AimState : PlayerBaseState
{

    public AimState (PlayerController player): base(player) {}

    public override void Enter()
    {
        _player.SetGravity(_player.ordinaryGravity);
        
    }

    public override void Update()
    {
        if (!(_player.isInWater || _player.isGrounded) && (_player.isAiming)) { ControlTime(true); } // In other words, you are midair 
        else { ControlTime(false); }

        if (_player.isInWater) {
            if (!_player.isAiming)
            {
                if (_player.isMoving) { _player.TransitionTo(new MoveState(_player)); }
                else if (_player.isThrowing) { _player.TransitionTo(new ThrowState(_player)); }
                else { _player.TransitionTo(new IdleState(_player)); }
            } 
            else if (_player.isJumping && _player.jumpCount > 0) { _player.TransitionTo(new JumpState(_player)); }
            else if (_player.isThrowing) { _player.TransitionTo(new ThrowState(_player)); }
        } else if (!(_player.isInWater || _player.isGrounded))
        {
            if (_player.isThrowing) { _player.TransitionTo(new ThrowState(_player)); }
        }
    }

    public override void FixedUpdate()
    {
        if (_player.isMoving)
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
            Vector3 moveDirection = tempPos * (_player.movementSpeed/2) * Time.fixedDeltaTime;
            _player.rigidBody.MovePosition(_player.rigidBody.position + moveDirection);


            if (moveDirection != Vector3.zero) 
            {
                // There's a stupid offset that Unity applies to the Blender models so the offset is here to mitigate that.
                Quaternion rotation = Quaternion.LookRotation(_player.cameraObject.gameObject.transform.forward);
                Quaternion offset = Quaternion.Euler(-90f, 0f, 0f); // 
                _player.head.gameObject.transform.rotation = Quaternion.Slerp(_player.head.gameObject.transform.rotation, rotation * offset, _player.bodyRotationSpeed * Time.fixedDeltaTime);
            }
        } else
        {
            Quaternion rotation = Quaternion.LookRotation(_player.cameraObject.gameObject.transform.forward);
            Quaternion offset = Quaternion.Euler(-90f, 0f, 0f);
            _player.head.gameObject.transform.rotation = Quaternion.Slerp(_player.head.gameObject.transform.rotation, rotation * offset, _player.bodyRotationSpeed * Time.fixedDeltaTime);
        }

        SimulateTrajectory(_player.headPivot.transform.position, (_player.cameraObject.transform.forward * _player.throwDistance) + (_player.cameraObject.transform.up * _player.throwHeight));
    }

    void SimulateTrajectory(Vector3 startPos, Vector3 velocity)
    {
        _player.lineRenderer.enabled = true;
        _player.lineRenderer.positionCount = _player.maxPhysicsFramesIterations;
        
        Vector3 simPos = startPos;
        Vector3 simVelocity = velocity;
        Vector3 gravity = _player.throwGravity; 

        for (int i = 0; i < _player.maxPhysicsFramesIterations; i++)
        {
            _player.lineRenderer.SetPosition(i, simPos);

            simVelocity += gravity * Time.fixedDeltaTime;
            simPos += simVelocity * Time.fixedDeltaTime;
        }
    
    }

    // Slows/Speesd the gamespeed to a crawl to make it easier for shots to happen when the player is in the air.
    void ControlTime(Boolean isSlowingDown)
    {
        if (isSlowingDown)
        {
            Time.timeScale = Mathf.Lerp(Time.timeScale, _player.slowScale, _player.scaleLerp * Time.deltaTime);
            Time.fixedDeltaTime =  _player.fixedDeltaTime * Time.timeScale;
            _player.cinemachineControllerScript.cameraSpeedX = _player.origMouseSpeedX * _player.mouseScrollMultiplier;
            _player.cinemachineControllerScript.cameraSpeedY = _player.origMouseSpeedY * _player.mouseScrollMultiplier;
        } else
        {
            Time.timeScale = _player.ordinaryScale;
            Time.fixedDeltaTime = _player.fixedDeltaTime;
            _player.cinemachineControllerScript.cameraSpeedX = _player.origMouseSpeedX;
            _player.cinemachineControllerScript.cameraSpeedY = _player.origMouseSpeedY;
        }
        
    }

    public override void Exit()
    {
       _player.SetGravity(_player.ordinaryGravity);
       ControlTime(false);
        _player.lineRenderer.enabled = false;
    }
}
