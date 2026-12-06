using Godot;
using System;

public partial class FallingBottle : Node2D
{
    private const float DISAPPEAR_TIMER_DELAY = 3f;

    [Export] private Level _level;
    [Export] private Area2D _fallTriggerArea;
    [Export] private Area2D _collisionArea;
    
    private Timer _disappearTimer = new Timer();
    private float _currentSpeed = 0;
    private float _fallSpeed = 100f;
    private float _maxSpeed = 800f;
    private bool _isFalling = false;
	
    public override void _Ready()
    {
        _fallTriggerArea.BodyEntered += FallTriggerAreaOnBodyEntered;
        _collisionArea.BodyEntered += CollisionAreaOnBodyEntered;
        
        AddChild(_disappearTimer);
        _disappearTimer.Timeout += FallTimerOnTimeout;
    }

    private void CollisionAreaOnBodyEntered(Node2D body)
    {
        if (body is MainCharacter)
            _level.OnPlayerDeath();
        //TODO: death animation
        QueueFree();
    }

    public override void _Process(double delta)
    {
        Vector2 position = Position;
		
        if (_isFalling)
        {
            _currentSpeed += Math.Min(_fallSpeed * (float)delta, _maxSpeed);
            position.Y += _currentSpeed;
        }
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
        _disappearTimer.Start(5);
    }
	
    private void FallTimerOnTimeout()
    {
        QueueFree();
    }
}
