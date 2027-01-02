using Godot;

namespace Game.Scripts;

public partial class Enemy : Mob
{
	/// <summary>
	/// Узел, в сторону которого будет двигаться враг
	/// </summary>
	[Export]
	public Node2D TargetNode { get; set; }

	[Export] public bool ViewEnabled { get; set; } = true;
	[Export] public float ViewRotationSpeed { get; set; } = 80.0f;
	[Export] public Node2D ViewCollisionShape2D { get; set; }

	public override void _Ready()
	{
		ViewCollisionShape2D = GetNode<Node2D>("Area2D/CollisionPolygon2D");
	}

	public override void _PhysicsProcess(double delta)
	{
		var floatDelta = (float)delta;
		ProcessView(floatDelta, ViewEnabled);
		ProcessMoving(floatDelta);
	}

	private void ProcessMoving(float delta)
	{
		if (TargetNode == null)
			return;

		var targetPosition = TargetNode.GlobalPosition;
		
		var direction = new Vector2(
			targetPosition.X - GlobalPosition.X,
			targetPosition.Y - GlobalPosition.Y
		).Normalized();
		
		Translate(direction * Speed * delta);
	}

	private void ProcessView(float delta, bool isViewEnabled)
	{
		if (isViewEnabled)
			RotationDegrees += delta * ViewRotationSpeed;
	}

	private void OnArea2DBodyEntered(Node2D body)
	{
		TargetNode = body;
		ViewEnabled = false;
	}

	private void OnArea2DBodyExited(Node2D _)
	{
		TargetNode = null;
		ViewEnabled = true;
	}
}