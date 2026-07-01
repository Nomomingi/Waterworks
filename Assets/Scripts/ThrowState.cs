using Unity.VisualScripting;
using UnityEngine;

public class ThrowState : PlayerBaseState
{


    public ThrowState (PlayerController player): base(player) {}

    public override void Enter()
    {
        _player.newHead = GameObject.Instantiate(_player.head, _player.headPosition, _player.head.transform.rotation);
        _player.newHeadRigidBody = _player.newHead.GetComponent<Rigidbody>();
        _player.newHeadCollider = _player.newHead.GetComponent<Collider>();
        _player.newHeadConstantForce = _player.newHead.GetComponent<ConstantForce>();
        _player.newHeadRigidBody.isKinematic = false;
        _player.newHeadCollider.isTrigger = false;
        _player.newHeadConstantForce.force = _player.throwGravity;
        _player.SetGravity(_player.ordinaryGravity);
        
    }

    public override void Update()
    {

    }

    public override void FixedUpdate()
    {
        _player.throwTimer += Time.deltaTime;
        float normalisedTime = (_player.throwTimer / _player.maxSlideTime);
        float curveMultiplier = _player.throwAnimationCurve.Evaluate(normalisedTime);
        Vector3 force = (_player.cameraObject.transform.forward * _player.throwDistance) + (_player.cameraObject.transform.up * _player.throwHeight);
        force *= curveMultiplier;
        _player.newHeadRigidBody.linearVelocity = force;

        if (normalisedTime >= 1 && _player.isGrounded)
        {
            if (_player.isJumping) { _player.TransitionTo(new JumpState(_player)); }
            else if (_player.isMoving) { _player.TransitionTo(new MoveState(_player)); }
            else { _player.TransitionTo(new IdleState(_player)); }
        }
    }


    public override void Exit()
    {
        _player.throwTimer = 0;
        _player.SetGravity(_player.ordinaryGravity);
    }
}
