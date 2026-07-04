using UnityEngine;

public class SlidingState : PlayerBaseState
{
    public SlidingState(PlayerController player): base(player) {}

    public override void Enter()
    {
        // Initialise it to this at the start
        _player.slideTimer = 0;
        _player.SetGravity(_player.ordinaryGravity);
    }

    public override void Update()
    {
        // Transition upon jumping
        if (_player.isJumping  && _player.jumpCount > 0) {_player.TransitionTo(new JumpState(_player)); }
        else if (_player.isAiming) {_player.TransitionTo(new AimState(_player)); }

    }

    public override void FixedUpdate()
    {
        // The animation curve that I will control in unity.
        _player.slideTimer += Time.fixedDeltaTime;
        float normalisedTime = (_player.slideTimer / _player.maxSlideTime);
        float curveMultiplier = _player.slidingAnimationCurve.Evaluate(normalisedTime);
        Vector3 force = _player.transform.forward;
        force *= _player.slideMagnitude * curveMultiplier;
        _player.rigidBody.linearVelocity = force;


        if (normalisedTime >= 1 && _player.isInWater)
        {
            if (_player.isJumping  && _player.jumpCount > 0) { _player.TransitionTo(new JumpState(_player)); }
            else if (_player.isMoving) { _player.TransitionTo(new MoveState(_player)); }
        }
        
        
    }

    public override void Exit()
    {
        _player.slideTimer = 0;
        _player.SetGravity(_player.ordinaryGravity);
    }
}
