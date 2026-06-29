

public abstract class PlayerBaseState
{
    public PlayerController _player;

    public PlayerBaseState(PlayerController player)
    {
        _player = player;
    }

    // Will update in the children states
    public abstract void Enter();
    public abstract void Update();
    public abstract void FixedUpdate();
    public abstract void Exit();
    
}
