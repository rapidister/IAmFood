using Godot;
using System;

public partial class MainCharacter : CharacterBody2D
{
	private const float Speed = 300.0f;
	private const float JumpVelocity = -400.0f;

	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;

		if (!IsOnFloor())
		{
			velocity += GetGravity() * (float)delta;
		}

		if (Input.IsActionJustPressed("up") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
		}

		int dir = 0;

		if (Input.IsActionJustPressed("right"))
			dir = 1;
		else if (Input.IsActionJustPressed("left"))
			dir = -1;
		
		velocity.X = dir * Speed;

		if (dir != 0)
			velocity.X += dir * Speed;

		Velocity = velocity;
		MoveAndSlide();
	}
}
