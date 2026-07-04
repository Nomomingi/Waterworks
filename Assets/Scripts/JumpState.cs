using UnityEngine;
using UnityEngine.UIElements;

public class JumpState : PlayerBaseState
{

    public JumpState (PlayerController player) : base(player) {}

    public override void Enter()
    {
        _player.jumpCount --;
        Vector3 force = _player.transform.up;
        force *= _player.jumpForce;
        _player.rigidBody.AddForce(force, ForceMode.Impulse);
        _player.isInWater = false;
        _player.SetGravity(_player.ordinaryGravity);
    }

    public override void Update()
    {
        _player.TransitionTo(new JumpMoveState(_player)); 
    }

    public override void FixedUpdate()
    {
    }

    public override void Exit()
    {
        _player.SetGravity(_player.ordinaryGravity);
    }
}
