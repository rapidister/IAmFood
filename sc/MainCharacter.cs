using Godot;
using System;

public partial class MainCharacter : CharacterBody2D
{

	[Export] int _jumpPower = 70;
 	[Export] int _fallSpeed = 10;
    [Export] int _speed = 10;
    [Export] int _maxSpeed = 500;
    [Export] int _friction = 10;

	public override void _Ready()
	{
	}
	public override void _Process(double delta)
	{
		
		Vector2 newVelocity = Velocity;
		bool isOnFloor = IsOnFloor();
		
		if (Input.IsActionJustPressed("up") && isOnFloor)
			newVelocity.Y = -_jumpPower;


		if (!isOnFloor)
			newVelocity.Y += _fallSpeed * (float)delta;

		int dir = 0;

		if (Input.IsActionPressed("right"))
			dir = 1;
		else if(Input.IsActionPressed("left"))
			dir = -1;

		if (dir != 0)
		{
			if (newVelocity.X < _maxSpeed)
				newVelocity.X += dir * _speed * (float)delta;
		}
		else
			newVelocity.X = Mathf.MoveToward(newVelocity.X, 0, _friction * (float)delta);				
		
		Velocity = newVelocity;
		MoveAndSlide();
	}
}
