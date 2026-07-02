using Unity.VisualScripting;
using UnityEngine;

public class ThrowState : PlayerBaseState
{

    
    public ThrowState (PlayerController player): base(player) {}

    public override void Enter()
    {
        _player.newHead = null; // Want to make sure that there is no data carried over
        _player.newHead = GameObject.Instantiate(_player.head, _player.head.gameObject.transform.position, _player.head.gameObject.transform.rotation);
        //Make instances: rigidbody, collider, constant force
        _player.newHeadRigidBody = _player.newHead.GetOrAddComponent<Rigidbody>();
        _player.newHeadCollider = _player.newHead.GetOrAddComponent<SphereCollider>();  
        _player.newHeadConstantForce = _player.newHead.GetOrAddComponent<ConstantForce>();
        _player.newHeadRigidBody.isKinematic = false;
        _player.newHeadCollider.isTrigger = false;
        Physics.IgnoreCollision(_player.newHeadCollider, _player.capsuleCollider);
        _player.newHeadConstantForce.force = _player.throwGravity;
        
    }

    public override void Update()
    {
        Vector3 origin = _player.newHead.transform.position;
        Vector3 direction = _player.newHead.transform.forward;
        // The container to hold the hit data
        // The creation of the sphereCast, that will tell us the position where it hit.
        _player.isRayCastHitting = Physics.SphereCast(origin, _player.sphereRadius, direction, out _player.hitInfo, _player.maxDistance, _player.hitLayers);
    }

    public override void FixedUpdate()
    {
        Vector3 force = (_player.cameraObject.transform.forward * _player.throwDistance) + (_player.cameraObject.transform.up * _player.throwHeight);
        _player.newHeadRigidBody.linearVelocity = force;

        if (_player.isInWater)
        {
            if (_player.isJumping) { _player.TransitionTo(new JumpState(_player)); }
            else if (_player.isMoving) { _player.TransitionTo(new MoveState(_player)); }
            else { _player.TransitionTo(new IdleState(_player)); }
        }
    }

    void OnDrawGizmosSelected()
    {
        // To see the raycast in the engine
        Gizmos.color = Color.red;

        if (_player.newHead) {
            Vector3 origin = _player.newHead.transform.position;
            Vector3 direction = _player.newHead.transform.forward;
            Vector3 endPos = origin + direction * _player.maxDistance;

            // Start and end spheres of the sweep
            Gizmos.DrawWireSphere(origin, _player.sphereRadius);
            Gizmos.DrawWireSphere(endPos, _player.sphereRadius);

            // Connect them so you can see the cylinder "tunnel"
            Vector3 right = _player.newHead.transform.right * _player.sphereRadius;
            Vector3 up = _player.newHead.transform.up * _player.sphereRadius;

            Gizmos.DrawLine(origin + right, endPos + right);
            Gizmos.DrawLine(origin - right, endPos - right);
            Gizmos.DrawLine(origin + up, endPos + up);
            Gizmos.DrawLine(origin - up, endPos - up);
        }
    }


    public override void Exit()
    {
        _player.throwTimer = 0;
        _player.newHeadCollider = null;
    }
}
