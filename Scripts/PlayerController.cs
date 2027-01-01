using Godot;

public partial class PlayerController : Node2D
{
	[Export]
	public int Speed = 250;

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
