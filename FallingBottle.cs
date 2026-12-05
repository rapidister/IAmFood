using Godot;
using System;

public partial class FallingBottle : Node2D
{
	[Export] private Area2D _fallTriggerArea;

	private Timer _fallTimer = new Timer();
	private float _fallSpeed = 100f;
	private bool _isFalling = false;
	
	public override void _Ready()
	{
		_fallTriggerArea.BodyEntered += FallTriggerAreaOnBodyEntered;
		_fallTimer.Timeout += FallTimerOnTimeout;
	}

	public override void _Process(double delta)
	{
		Vector2 position = Position;
		
		if (_isFalling)
			position.Y += _fallSpeed * (float)delta;
		else
		{
			//TODO: shaking sprite to indicate instability
		}

		Position = position;
	}
	
	private void FallTriggerAreaOnBodyEntered(Node2D body)
	{
		if (body is MainCharacter)
			StartFall();
	}

	private void StartFall()
	{
		_isFalling = true;
		_fallTimer.Start(5);
	}
	
	private void FallTimerOnTimeout()
	{
		QueueFree();
	}
}
