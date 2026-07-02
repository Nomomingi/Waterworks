using UnityEngine;

public class AimState : PlayerBaseState
{
    private LineRenderer lineRenderer;
    private int maxPhysicsFramesIterations;
    public AimState (PlayerController player): base(player) {}

    public override void Enter()
    {
        _player.SetGravity(_player.ordinaryGravity);
    }

    public override void Update()
    {
        if (!_player.isAiming)
        {
            if (_player.isMoving) { _player.TransitionTo(new MoveState(_player)); }
            else if (_player.isThrowing) { _player.TransitionTo(new ThrowState(_player)); }
            else { _player.TransitionTo(new IdleState(_player)); }
        } 
        else if (_player.isThrowing) { _player.TransitionTo(new ThrowState(_player)); }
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
            _player.newCameraForward = Vector3.Slerp(_player.newCameraForward, _player.cameraForward, _player.directionSmoothingSpeed * Time.deltaTime);
            _player.newCameraRight = Vector3.Slerp(_player.newCameraRight, _player.cameraRight, _player.directionSmoothingSpeed * Time.deltaTime);
            
            Vector3 tempPos = (_player.newCameraForward * _player.inputDirection.z) + (_player.newCameraRight * _player.inputDirection.x);
            Vector3 moveDirection = tempPos * (_player.movementSpeed/2) * Time.deltaTime;
            _player.rigidBody.MovePosition(_player.rigidBody.position + moveDirection);


            if (moveDirection != Vector3.zero) 
            {
                // There's a stupid offset that Unity applies to the Blender models so the offset is here to mitigate that.
                Quaternion rotation = Quaternion.LookRotation(_player.cameraObject.gameObject.transform.forward);
                Quaternion offset = Quaternion.Euler(-90f, 0f, 0f); // 
                _player.head.gameObject.transform.rotation = Quaternion.Slerp(_player.head.gameObject.transform.rotation, rotation * offset, _player.bodyRotationSpeed * Time.deltaTime);
            }
        } else
        {
            Quaternion rotation = Quaternion.LookRotation(_player.cameraObject.gameObject.transform.forward);
            Quaternion offset = Quaternion.Euler(-90f, 0f, 0f);
            _player.head.gameObject.transform.rotation = Quaternion.Slerp(_player.head.gameObject.transform.rotation, rotation * offset, _player.bodyRotationSpeed * Time.deltaTime);
        }
    }

    void SimulateTrajectory ()
    {
        lineRenderer.positionCount = maxPhysicsFramesIterations;
        for (int i = 0; i < maxPhysicsFramesIterations; i ++)
        {
            
        }
    }

    public override void Exit()
    {
       _player.SetGravity(_player.ordinaryGravity);
    }
}
