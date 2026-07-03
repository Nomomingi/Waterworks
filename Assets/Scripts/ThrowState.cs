using Unity.VisualScripting;
using UnityEngine;

public class ThrowState : PlayerBaseState
{

    
    public ThrowState (PlayerController player): base(player) {}

    public override void Enter()
    {
        _player.newHead = GameObject.Instantiate(_player.head, _player.cameraPivot.transform.position, _player.head.gameObject.transform.rotation);
        _player.headEnvironmentDetectionScript.newHead = _player.newHead; // Oh my word I hate this line so much.
        _player.newHead.GetOrAddComponent<HeadDetector>();

        //Make instances: rigidbody, collider, constant force
        _player.newHeadRigidBody = _player.newHead.GetOrAddComponent<Rigidbody>();
        _player.newHeadCollider = _player.newHead.GetOrAddComponent<SphereCollider>();  

        
        _player.newHeadConstantForce = _player.newHead.GetOrAddComponent<ConstantForce>();
        _player.newHeadRigidBody.isKinematic = false;
        _player.newHeadRigidBody.collisionDetectionMode = CollisionDetectionMode.Continuous;
        _player.newHeadCollider.isTrigger = false;
        _player.newHeadCollider.enabled = true;
        _player.newHeadCollider.material = _player.headPhysicsMaterial;

        Physics.IgnoreCollision(_player.newHeadCollider, _player.capsuleCollider);
        _player.newHeadConstantForce.force = _player.throwGravity;
        
    }

    public override void Update()
    {
        _player.disableTimer += Time.deltaTime;
        if (_player.disableTimer >= _player.maxDisabledTime)
        {
            _player.newHeadCollider.enabled = true;
        }
    }

    public override void FixedUpdate()
    {
        Vector3 force = (_player.cameraObject.transform.forward * _player.throwDistance) + (_player.cameraObject.transform.up * _player.throwHeight);
        _player.newHeadRigidBody.linearVelocity = force;

        if (_player.disableTimer >= _player.maxDisabledTime)
        {
            if (_player.isJumping) { _player.TransitionTo(new JumpState(_player)); }
            else if (_player.isMoving) { _player.TransitionTo(new MoveState(_player)); }
            else { _player.TransitionTo(new IdleState(_player)); }
        }
    }




    public override void Exit()
    {
        _player.throwTimer = 0;
    }
}
