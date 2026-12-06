using Godot;
using System;
using GodotPlugins.Game;

public partial class FallingPlatform : Node2D
{
    private const float FALL_TIMER_DELAY = 1f;
    private const float DISAPPEAR_TIMER_DELAY = 3f;

    [Export] private Area2D _fallTrigger;
	
    private Timer _disappearTimer = new Timer();
    private Timer _fallTimer = new Timer();
    private float _currentSpeed = 0;
    private float _fallSpeed = 100f;
    private float _maxSpeed = 800f;
    private bool _isFalling = false;
	
    public override void _Ready()
    {
        _fallTrigger.BodyEntered += FallTriggerOnBodyEntered;
        
        AddChild(_fallTimer);
        AddChild(_disappearTimer);
        _fallTimer.Timeout += FallTimerOnTimeout;
        _disappearTimer.Timeout += DisappearTimerOnTimeout;
    }

    private void DisappearTimerOnTimeout()
    {
        QueueFree();
    }

    private void FallTimerOnTimeout()
    {
        _isFalling = true;
        _disappearTimer.Start(DISAPPEAR_TIMER_DELAY);
    }

    private void FallTriggerOnBodyEntered(Node2D body)
    {
        if (body is MainCharacter)
            _fallTimer.Start(FALL_TIMER_DELAY);
    }

    public override void _Process(double delta)
    {
        if (!_isFalling)
            return;
        
        Vector2 position = Position;
		
        _currentSpeed += Math.Min(_fallSpeed * (float)delta, _maxSpeed);
        position.Y += _currentSpeed;

        Position = position;
    }
}