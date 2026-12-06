using Godot;
using System;

public partial class Hand : Node2D
{
	private const float LIFETIME = 2f;
	private const float REAPPEAR_TIME = 2f;

	private const float MAX_SPEED = 500f;
	[Export] private Level _level;
	[Export] private Area2D _collisionArea;
	[Export] private Vector2 _spawnPoint;
	[Export] private bool _isGoingRight;

	private Timer _reactivateTimer = new Timer();
	private Timer _disappearTimer = new Timer();
	private float _speed = 100f;
	private float _currentSpeed = 0;
	private bool _isActive = false;
	
	public override void _Ready()
	{
		AddChild(_disappearTimer);
		AddChild(_reactivateTimer);
		_disappearTimer.OneShot = true;
		_reactivateTimer.OneShot = true;
		_collisionArea.BodyEntered += CollisionAreaOnBodyEntered;
		_disappearTimer.Timeout += DisappearTimerOnTimeout;
		_reactivateTimer.Timeout += Activate;
		
		Activate();
	}
	
	private void DisappearTimerOnTimeout()
	{
		Visible = false;
		_isActive = false;
		Position = _spawnPoint;
		_reactivateTimer.Start(REAPPEAR_TIME);
		
	}

	private void Activate()
	{
		Visible = true;
		_isActive = true;
		_disappearTimer.Start(LIFETIME);
	}

	private void CollisionAreaOnBodyEntered(Node2D body)
	{
		if (body is MainCharacter && _isActive)
			_level.OnPlayerDeath();
	}

	public override void _Process(double delta)
	{
		if (!_isActive)
			return;

		Vector2 position = Position;
		
		_currentSpeed = Math.Min(_currentSpeed + _speed, MAX_SPEED) * (float)delta;
		position.X += (_isGoingRight) ? _currentSpeed : -_currentSpeed;

		Position = position;
	}
	
	
}
