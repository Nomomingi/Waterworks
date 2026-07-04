using UnityEngine;

// This class is what happens when the player is essentially midair (while being thrown).
public class ThrownState : PlayerBaseState
{
    public ThrownState(PlayerController player): base(player) {}
    public override void Enter()
    {
        if (_player.newHeadDebug)
        {
            // Forcing it to retarget the head
            _player.cinemachineCamera.Follow = _player.newHead.transform;
            _player.cinemachineCamera.LookAt = _player.newHead.transform;
            _player.cinemachineCamera.UpdateTargetCache();
        }

    }
    public override void Update()
    {
    
        if (_player.headDetector && _player.headDetector.validPositionFound)
        {
            // Now, state transitions
            if (_player.isMoving) { _player.TransitionTo(new MoveState(_player)); }
            else { _player.TransitionTo(new IdleState(_player)); }
        }
    }

    public override void FixedUpdate()
    {
        
    }

    public override void Exit()
    {
        
        GameObject.Destroy(GameObject.Find("Head(Clone)")); // Destroy the clone
        _player.cinemachineCamera.Follow = _player.cameraPivot.transform; // Reset the cinemachine to the player
        _player.cinemachineCamera.LookAt = _player.cameraPivot.transform;
        _player.cinemachineCamera.UpdateTargetCache();
        _player.EnableActions();  
        

    }
    
}
