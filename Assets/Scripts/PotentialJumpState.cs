using UnityEngine;

public class PotentialJumpState : PlayerBaseState
{
    public PotentialJumpState(PlayerController player): base(player) {}
    public override void Enter()
    {
        _player.SetGravity(90);
    }

    public override void Update()
    {
        if (_player.isInWater && _player.isGrounded)
        {
            if (_player.isJumping && _player.massiveJumpTimer <= _player.maxMassiveJumpTime)
            {
                _player.TransitionTo(new MassiveJumpState(_player));
            }
            else if (_player.massiveJumpTimer > _player.maxMassiveJumpTime) { 
                if (_player.isMoving) { _player.TransitionTo(new MoveState(_player)); } 
                }
    
            _player.massiveJumpTimer += Time.deltaTime;
        }
    }

    public override void FixedUpdate()
    {
        
    }

    public override void Exit()
    {
        _player.massiveJumpTimer = 0;
    }
}
