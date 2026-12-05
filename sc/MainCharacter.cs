using Godot;
using System;

public partial class MainCharacter : CharacterBody2D
{

	[Export] private int _jumpPower = 300;
	[Export] private int _initialSpeed = 90;
 	[Export] private int _fallSpeed = 700;
    [Export] private int _speed = 400;
    [Export] private int _maxSpeed = 230;
    [Export] private int _friction = 1300;
    [Export] private double _coyoteFramesTime = 0.11;
    private double _coyoteFramesCurTime = 0;
    
    [Export] private double _jumpBufferTime = 0.2;
    private bool _isJumpBufferActive = false;
    private double _jumpBufferCurTime = 0;
    
	public override void _Ready()
	{
		_jumpBufferCurTime = _jumpBufferTime;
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

		bool jump = false;
		if (Input.IsActionJustPressed("up"))
		{
			if (canJump)
				jump = true;
			else
				_isJumpBufferActive = true;
		}

		if (_isJumpBufferActive)
		{
			if (_jumpBufferCurTime > 0)
				_jumpBufferCurTime -= delta;

			if (_jumpBufferCurTime <= 0)
			{
				_jumpBufferCurTime = _jumpBufferTime;
				_isJumpBufferActive = false;
			}
		}

		if (isOnFloor && _isJumpBufferActive)
		{
			_isJumpBufferActive = false;
			jump = true;
		}

		if (jump)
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
