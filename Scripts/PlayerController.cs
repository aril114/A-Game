using Godot;
using System;

public partial class PlayerController : Node2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		if (Input.IsActionPressed("move_up"))
			this.Translate(Vector2.Up);
		if  (Input.IsActionPressed("move_down"))
			this.Translate(Vector2.Down);
		if  (Input.IsActionPressed("move_left"))
			this.Translate(Vector2.Left);
		if  (Input.IsActionPressed("move_right"))
			this.Translate(Vector2.Right);
	}
}
