using Godot;
using System;

public partial class Enemy : Node2D
{
	[Export]
	public float Speed { get; set; }
	
	/// <summary>
	/// Узел, в сторону которого будет двигаться враг
	/// </summary>
	[Export]
	public Node2D TargetNode { get; set; }
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public override void _PhysicsProcess(double delta)
	{
		Vector2 targetPosition = TargetNode.GlobalPosition;
		
		if (!GlobalPosition.Equals(targetPosition))
		{
			var diffX = targetPosition.X - GlobalPosition.X;
			var diffY = targetPosition.Y - GlobalPosition.Y;
			
			if (Math.Abs(diffX) < Speed)
			{
				SetGlobalPosition(new Vector2(targetPosition.X, GlobalPosition.Y));
			}

			else
			{
				var deltaX = Speed * Math.Sign(diffX);
				Translate(new Vector2(deltaX, 0));
			}
			
			if (Math.Abs(diffY) < Speed)
			{
				SetGlobalPosition(new Vector2(GlobalPosition.X, targetPosition.Y));
			}

			else
			{
				var deltaY = Speed * Math.Sign(diffY);
				Translate(new Vector2(0, deltaY));
			}
		}
	}
}
