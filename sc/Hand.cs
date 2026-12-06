using Godot;
using System;

public partial class Hand : Node2D
{
	private const float ROTATION_MULTIPLIER = 1.5f;
	[Export] private Level _level;
	[Export] private Area2D _collisionArea;
	public override void _Ready()
	{
		_collisionArea.BodyEntered += CollisionAreaOnBodyEntered;
	}
	private void CollisionAreaOnBodyEntered(Node2D body)
	{
		if (body is MainCharacter)
			_level.OnPlayerDeath();
	}

	public override void _Process(double delta)
	{
		Rotation -= (float)delta;
	}
}
