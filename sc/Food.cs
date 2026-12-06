using Godot;
using System;

public partial class Food : Node2D
{
	[Export] private Area2D _getEatenArea;
	[Export] private AnimatedSprite2D _sprites;
	[Export] private AudioStreamPlayer2D _eggplantSorrowfullScream;

	private int _currentSprite;

	private bool _isPlayerInEatingRange = false;
	
	public override void _Ready()
	{
		_getEatenArea.BodyEntered += GetEatenAreaOnBodyEntered;
		_getEatenArea.BodyExited += GetEatenAreaOnBodyExited;
		_currentSprite = _sprites.GetFrame();
		
		_sprites.AnimationLooped += OnAnimationFinished;
	}
	
	private void OnAnimationFinished()
	{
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
			_sprites.Play();
			_sprites.SetFrameAndProgress(_currentSprite, _currentSprite);
			_eggplantSorrowfullScream.Play();
		}
		else if (!_isPlayerInEatingRange || !Input.IsActionPressed("eat")) {
			_currentSprite = _sprites.GetFrame();
			_sprites.Stop();
			_sprites.Frame = _currentSprite;
			_eggplantSorrowfullScream.Play();
		}
	}
}
