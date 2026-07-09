using UnityEngine;
using UnityEngine.UIElements;

public class MassiveJumpState : PlayerBaseState
{

    public MassiveJumpState (PlayerController player) : base(player) {}

    public override void Enter()
    {
        _player.jumpCount --;
        Vector3 force = _player.transform.up;
        force *= _player.massiveJumpForce;
        Debug.Log(force);
        _player.rigidBody.AddForce(force, ForceMode.Impulse);
        _player.SetGravity(_player.ordinaryGravity);
    }

    public override void Update()
    {
        if (!(_player.isInWater)) { _player.TransitionTo(new JumpMoveState(_player)); } 
    }

    public override void FixedUpdate()
    {
    }

    public override void Exit()
    {
        _player.SetGravity(_player.ordinaryGravity);
    }
}
