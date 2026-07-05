using UnityEngine;
using UnityEngine.UIElements;

public class JumpState : PlayerBaseState
{

    public JumpState (PlayerController player) : base(player) {}

    public override void Enter()
    {
        _player.jumpCount --;
        _player.PlayAudioClip(_player.jumpSound, _player.isJumping, true, 0.9f, 1.1f, 1, 10);
        Vector3 force = _player.transform.up;
        force *= _player.jumpForce;
        Debug.Log(force);
        _player.rigidBody.AddForce(force, ForceMode.Impulse);
        _player.SetGravity(_player.ordinaryGravity);
    }

    public override void Update()
    {
        if (!(_player.isGrounded && _player.isInWater)) { _player.TransitionTo(new JumpMoveState(_player)); } 
    }

    public override void FixedUpdate()
    {
    }

    public override void Exit()
    {
        _player.SetGravity(_player.ordinaryGravity);
    }
}
