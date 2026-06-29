using UnityEngine;

public class AimState : PlayerBaseState
{
    public AimState (PlayerController player): base(player) {}

    void Start()
    {
        
    }

    public override void Enter()
    {
        _player.movementSpeed *= 0.5f;
    }

    public override void Update()
    {


        if (!_player.isAiming)
        {
            if (_player.isMoving) { _player.TransitionTo(new MoveState(_player)); }
        } 
        else if (_player.isThrowing) { _player.TransitionTo(new ThrowState(_player)); }
    }

    public override void FixedUpdate()
    {
        
    }

    public override void Exit()
    {
        _player.movementSpeed *= 2;
    }
}
