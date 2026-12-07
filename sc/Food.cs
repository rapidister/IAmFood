using Godot;
using System;

public partial class Food : Node2D
{
	private const int LAST_SPRITE_INDEX = 21;
	[Export] private StaticBody2D _body;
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

		_sprites.AnimationFinished += OnAnimationFinished;
	}
	
	private void OnAnimationFinished()
	{
		_sprites.Stop();
		_sprites.Frame = LAST_SPRITE_INDEX;
		_body.QueueFree();
		_getEatenArea.QueueFree();
		
	}

	private void GetEatenAreaOnBodyExited(Node2D body)
	{
		if (body is MainCharacter)
			_isPlayerInEatingRange = false;
	}

	private void GetEatenAreaOnBodyEntered(Node2D body)
	{
		if (body is MainCharacter)
			_isPlayerInEatingRange = true;
	}

	public override void _Process(double delta)
	{
		Console.WriteLine(_currentSprite);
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
