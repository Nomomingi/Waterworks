using System;
using Unity.VisualScripting;
using UnityEngine;

public class DeathState : PlayerBaseState
{
    public DeathState(PlayerController player) : base(player) {}

    public override void Enter()
    {
        
    }

    public override void Update()
    {
        _player.deathTimer += Time.deltaTime;
        if (_player.deathTimer >= _player.maxDeathTime)
        {
            _player.hasActuallyDied = true;
        }
    }

    public override void FixedUpdate()
    {
        if (_player.hasActuallyDied)
        {
            _player.headRigidBody = _player.head.GetOrAddComponent<Rigidbody>();
            _player.newHeadConstantForce = _player.head.GetOrAddComponent<ConstantForce>();
            _player.newHeadConstantForce.force = new Vector3(0, -9.8f, 0);
        }   
    }

    public override void Exit()
    {
        
    }
}
