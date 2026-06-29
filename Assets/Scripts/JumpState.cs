using UnityEngine;
using UnityEngine.UIElements;

public class JumpState : PlayerBaseState
{

    public JumpState (PlayerController player) : base(player) {}

    public override void Enter()
    {
        Vector3 force = _player.transform.up;
        force *= _player.jumpForce;
        _player.rigidBody.AddForce(force, ForceMode.Impulse);
        _player.isGrounded = false;
    }

    void Start()
    {
        
    }

    public override void Update()
    {
        if (_player.isGrounded)
        {
            if (_player.isMoving)
                _player.TransitionTo(new MoveState(_player));
            else
                _player.TransitionTo(new IdleState(_player));
        }
    }

    public override void FixedUpdate()
    {
    }

    public override void Exit() {}
}
