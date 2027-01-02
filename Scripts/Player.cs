using Godot;

namespace Game.Scripts;

public partial class Player : Mob
{
    public override void _PhysicsProcess(double delta)
    {
        PlayerMove((float)delta);
    }

    private void PlayerMove(float delta)
    {
        var input = Input.GetVector("move_left", "move_right", "move_up", "move_down");
        Translate(input * Speed * delta);
    }
}