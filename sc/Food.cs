using Godot;
using System;

public partial class Food : Node2D
{
	[Export] private Area2D _getEatenArea;
	[Export] private double _maxHp = 4;
	[Export] private AnimatedSprite2D _animatedSprite;

	private int _currentSprite;

	private double _hp;
	private bool _isPlayerInEatingRange = false;
	
	public override void _Ready()
	{
		_getEatenArea.BodyEntered += GetEatenAreaOnBodyEntered;
		_getEatenArea.BodyExited += GetEatenAreaOnBodyExited;
		_hp = _maxHp;
		_currentSprite = _animatedSprite.GetFrame();
		
		_animatedSprite.AnimationLooped += OnAnimationFinished;
	}
	
	private void OnAnimationFinished()
	{
		Console.WriteLine("Animation finished");
		QueueFree();
	}

	private void GetEatenAreaOnBodyExited(Node2D body)
	{
		_isPlayerInEatingRange = false;
	}

	private void GetEatenAreaOnBodyEntered(Node2D body)
	{
		_isPlayerInEatingRange = true;
	}

	public override void _Process(double delta)
	{
		if (_isPlayerInEatingRange && Input.IsActionJustPressed("eat")) {
			_animatedSprite.Play();
			_animatedSprite.SetFrameAndProgress(_currentSprite, _currentSprite);
		}
		else if (!_isPlayerInEatingRange || !Input.IsActionPressed("eat")) {
			_currentSprite = _animatedSprite.GetFrame();
			_animatedSprite.Stop();
			_animatedSprite.Frame = _currentSprite;
		}
	}
}
