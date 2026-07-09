using Unity.VisualScripting;
using UnityEngine;

public class ThrowState : PlayerBaseState
{
    public ThrowState (PlayerController player): base(player) {}

    public override void Enter()
    {
        GameObject.Destroy(_player.newHead); // Want to make sure that there is no data carried over
        _player.newHead = GameObject.Instantiate(_player.head, _player.cameraPivot.transform.position, _player.head.gameObject.transform.rotation);
       _player.newHead.tag = "Player";
       _player.headDetector = _player.newHead.GetOrAddComponent<HeadDetector>();
       _player.headDetector.player = _player;


        //Make instances: rigidbody, collider, constant force
        _player.newHeadRigidBody = _player.newHead.GetOrAddComponent<Rigidbody>();
        _player.newHeadCollider = _player.newHead.GetOrAddComponent<SphereCollider>();  

        
        _player.newHeadConstantForce = _player.newHead.GetOrAddComponent<ConstantForce>();
        _player.newHeadRigidBody.isKinematic = false;
        _player.newHeadRigidBody.collisionDetectionMode = CollisionDetectionMode.Continuous;
        _player.newHeadCollider.isTrigger = false;
        _player.newHeadCollider.enabled = true;
        _player.newHeadCollider.sharedMaterial = _player.headPhysicsMaterial;
        _player.DisableActions();

        // Make the cinemachine target the head
        // Disable all movement

        Physics.IgnoreCollision(_player.newHeadCollider, _player.capsuleCollider);
        _player.newHeadConstantForce.force = _player.throwGravity;
        _player.isInvincible = true;

        _player.PlayOneShot(_player.skullLeavingSound, 0.9f, 1.3f, 1);
        
        Renderer[] renderers = _player.GetComponentsInChildren<Renderer>(); // To set the player as invisible.
        foreach (Renderer r in renderers)
        {
            r.enabled = false;
        }        
    }

    public override void Update()
    {
        /*_player.disableTimer += Time.deltaTime;  // disable timeer will be useful later, when the playuer throws their head into the void.
        if (_player.disableTimer >= _player.maxDisabledTime)
        {
            _player.newHeadCollider.enabled = true;
        }*/
    }

    public override void FixedUpdate()
    {
        Vector3 force = (_player.cameraObject.transform.forward * _player.throwDistance) + (_player.cameraObject.transform.up * _player.throwHeight) ;
        _player.newHeadRigidBody.linearVelocity = force;
        _player.TransitionTo(new ThrownState(_player));
    }


    public override void Exit()
    {
        _player.throwTimer = 0;
    }
}
