using Godot;
using System;

public partial class MainCharacter : CharacterBody2D
{

	[Export] private int _jumpPower = 300;
	[Export] private int _initialSpeed = 50;
 	[Export] private int _fallSpeed = 500;
    [Export] private int _speed = 400;
    [Export] private int _maxSpeed = 200;
    [Export] private int _friction = 1300;
    [Export] private double _coyoteFramesTime = 0.11;
    [Export] private double _coyoteFramesCurTime = 0;


	public override void _Ready()
	{
	}
	public override void _Process(double delta)
	{
		
		Vector2 newVelocity = Velocity;
		bool isOnFloor = IsOnFloor();
		
		bool canJump = true;
		if (!isOnFloor)
		{
			if (_coyoteFramesCurTime > 0)
				_coyoteFramesCurTime -= delta;	
			
			if (_coyoteFramesCurTime <= 0)
				canJump = false;
			
			int fallSpeedMultiplier = 1;
			if (!Input.IsActionPressed("up"))
				fallSpeedMultiplier = 2;
			newVelocity.Y += _fallSpeed * (float)delta * fallSpeedMultiplier;
		}
		else
			_coyoteFramesCurTime = _coyoteFramesTime;

		if (Input.IsActionJustPressed("up") && canJump)
		{
			newVelocity.Y = -_jumpPower;
			
			_coyoteFramesCurTime = 0;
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
