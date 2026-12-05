using Godot;
using System;

public partial class MainCharacter : CharacterBody2D
{

	[Export] int _jumpPower = 300;
	[Export] int _initialSpeed = 50;
 	[Export] int _fallSpeed = 500;
    [Export] int _speed = 400;
    [Export] int _maxSpeed = 200;
    [Export] int _friction = 1300;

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
		{
			int fallSpeedMultiplier = 1;
			if (!Input.IsActionPressed("up"))
				fallSpeedMultiplier = 2;
			newVelocity.Y += _fallSpeed * (float)delta * fallSpeedMultiplier;
		}
			

		int dir = 0;

		if (Input.IsActionPressed("right"))
			dir = 1;
		else if(Input.IsActionPressed("left"))
			dir = -1;

		if (dir != 0)
		{
			if (Math.Abs(newVelocity.X) < _initialSpeed || newVelocity.X * dir < 0)
				newVelocity.X = _initialSpeed * dir;
			else if (Math.Abs(newVelocity.X) < _maxSpeed)
				newVelocity.X += dir * _speed * (float)delta;
		}
		else
			newVelocity.X = Mathf.MoveToward(newVelocity.X, 0, _friction * (float)delta);				
		
		Velocity = newVelocity;
		MoveAndSlide();
	}
}
