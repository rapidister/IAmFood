using Godot;
using System;

public partial class MainCharacter : CharacterBody2D
{

	[Export] private int _jumpPower = 800;
	[Export] private int _initialSpeed = 180;
 	[Export] private int _fallSpeed = 1400;
    [Export] private int _speed = 400;
    [Export] private int _maxSpeed = 600;
    [Export] private int _friction = 2600;
    [Export] private double _coyoteFramesTime = 0.11;
    private double _coyoteFramesCurTime = 0;
    
    [Export] private double _jumpBufferTime = 0.2;
    private bool _isJumpBufferActive = false;
    private double _jumpBufferCurTime = 0;
    
    private float _glideGravityMultiplier = 0.3f;
    private float _startGlideTime = 0.35f;
    private float _startGlideCurTime = 0;
    private bool _isGliding = false;

    [Export] private ProgressBar _glidingProgressBar;
    
    [Export] private AnimatedSprite2D _sprite;
    
    private bool _alive = true;

    [Export] private Level _level;

    private bool _hitByABottle = false;
    [Export] private double _bottlesKillTime = 0.2;
    private double _bottlesKillCurTime = 0;
    private FallingBottle _lastFallingBottle;
    private bool _sweepAttackActive = false;
    
	public override void _Ready()
	{
		_jumpBufferCurTime = _jumpBufferTime;
		_glidingProgressBar.Visible = false;
		_glidingProgressBar.MaxValue = _startGlideTime;
		_glidingProgressBar.Value = 0;

		_sprite.AnimationFinished += OnSpriteAnimationFinished;

	}

	private void OnSpriteAnimationFinished()
	{
		if (_sprite.Animation == "strike_r" || _sprite.Animation == "strike_l")
			_sweepAttackActive = false;
	}
	public override void _Process(double delta)
	{
		Move(delta);

		if (_hitByABottle)
		{
			_bottlesKillCurTime += delta;
			if (_bottlesKillCurTime >= _bottlesKillTime)
				_level.OnPlayerDeath();

			if (Input.IsActionJustPressed("sweep_attack")) {
				_hitByABottle = false;
				_bottlesKillCurTime = 0;
				_lastFallingBottle.Break();
			}
		}

		if (Input.IsActionJustPressed("sweep_attack"))
		{
			_sweepAttackActive = true;
		}
	}

	private void Move(double delta)
	{
		if(!_alive)
			return;
		
		Vector2 newVelocity = Velocity;
		bool isOnFloor = IsOnFloor();
		
		int dir = 0;

		if (Input.IsActionPressed("right"))
		{
			dir = 1;
			if (_sweepAttackActive)
				_sprite.Play("strike_r");
			else if(isOnFloor)
				_sprite.Play("walk_r");
			else if(_isGliding)
				_sprite.Play("glid_r");
			else
				_sprite.Play("jump_r");

		}
		else if (Input.IsActionPressed("left"))
		{
			dir = -1;
			if (_sweepAttackActive)
				_sprite.Play("strike_l");
			else if(isOnFloor)
				_sprite.Play("walk_l");
			else if(_isGliding)
				_sprite.Play("glid_l");
			else
				_sprite.Play("jump_l");

		}
		else
		{
			if(_sweepAttackActive)
				_sprite.Play("strike_r");
			else if (isOnFloor)
				_sprite.Play("idle");
			
		}
		

		if (dir != 0)
		{
			
			if (Math.Abs(newVelocity.X) < _initialSpeed || newVelocity.X * dir < 0)
				newVelocity.X = _initialSpeed * dir;
			else if (Math.Abs(newVelocity.X) < _maxSpeed)
				newVelocity.X += dir * _speed * (float)delta;
		}
		else
			newVelocity.X = Mathf.MoveToward(newVelocity.X, 0, _friction * (float)delta);				
		
		bool canJump = true;
		if (!isOnFloor)
		{
			if (_coyoteFramesCurTime > 0)
				_coyoteFramesCurTime -= delta;	
			
			if (_coyoteFramesCurTime <= 0)
				canJump = false;
			
			float fallSpeedMultiplier = FallSpeedMultiplierCalculate(delta, ref newVelocity);

			newVelocity.Y += _fallSpeed * (float)delta * fallSpeedMultiplier;
		}
		else
		{
			_coyoteFramesCurTime = _coyoteFramesTime;
			_startGlideCurTime = _startGlideTime;
			_glidingProgressBar.Visible = false;
		}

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
		
		Velocity = newVelocity;
		MoveAndSlide();
	}

	private float FallSpeedMultiplierCalculate(double delta, ref Vector2 newVelocity)
	{

		bool pressGlide = Input.IsActionPressed("glide");
		
		if (!pressGlide && !Input.IsActionPressed("up"))
			return 2;
		
		if(pressGlide)
			_glidingProgressBar.Visible = true;
		else
			_isGliding = false;

		
		if (Velocity.Y > 0 && pressGlide)
		{
			if (_startGlideCurTime <= 0)
			{
				if (!_isGliding)
				{ 
					_glidingProgressBar.Visible = false;
					_isGliding = true;
					_glidingProgressBar.Value = 0;
					newVelocity.Y = 0;
				}
				
			}
			else
			{
				_startGlideCurTime -= (float)delta;
				_glidingProgressBar.Value = _startGlideTime - _startGlideCurTime;
			}
		}

		if (_isGliding)
			return _glideGravityMultiplier;

		return 1;
	}

	public void KillPlayer()
	{
		_sprite.Play("death");
		_alive = false;
	}

	public void hitByABottle(FallingBottle fallingBottle)
	{
		if (_sprite.Animation == "strike_r" || _sprite.Animation == "strike_l")
		{
			fallingBottle.Break();
			return;
		}
		_hitByABottle = true;
		_lastFallingBottle = fallingBottle;
	}
	
	
}
