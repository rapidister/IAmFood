using Godot;
using System;

public partial class FallingBottle : Node2D
{
    private const float BREAK_SOUND_HIGHEST_PITCH = 1.2f;
    private const float BREAK_SOUND_LOWEST_PITCH = 0.8f;

    private const float DISAPPEAR_TIMER_DELAY = 3f;

    [Export] private AudioStreamPlayer2D _glassBreakSound;
    [Export] private Level _level;
    [Export] private Area2D _fallingArea;
    [Export] private AnimatedSprite2D _sprite;
    [Export] private Sprite2D _exclamationMarkSprite;
    
    private Timer _disappearTimer = new Timer();
    private float _currentSpeed = 0;
    private float _fallSpeed = 100f;
    private float _maxSpeed = 800f;
    private bool _isFalling = false;
	
    public override void _Ready()
    {
        _sprite.Visible = false;
        _exclamationMarkSprite.Visible = true;
        
        _fallingArea.BodyEntered += FallTriggerAreaOnBodyEntered;
        
        AddChild(_disappearTimer);
        _disappearTimer.Timeout += FallTimerOnTimeout;
        
        //_animatedSprite2D.Play("idle");
    }

    public override void _Process(double delta)
    {
        Vector2 position = Position;
		
        if (_isFalling) {
            _currentSpeed += Math.Min(_fallSpeed * (float)delta, _maxSpeed);
            position.Y += _currentSpeed;
        }

        Position = position;
    }
	
    private void FallTriggerAreaOnBodyEntered(Node2D body)
    {
        if (body is MainCharacter mainCharacter)
            StartFalling(mainCharacter);
    }

    private void StartFalling(MainCharacter mainCharacter)
    {
        _sprite.Visible = true;
        _exclamationMarkSprite.Visible = false;
        _isFalling = true;
        _disappearTimer.Start(DISAPPEAR_TIMER_DELAY);
        mainCharacter.hitByABottle(this);
    }
	
    private void FallTimerOnTimeout()
    {
        QueueFree();
    }

    public void Break()
    {
        _sprite.Play("break");
        
        RandomNumberGenerator random = new RandomNumberGenerator();

        _glassBreakSound.PitchScale *= random.RandfRange(BREAK_SOUND_LOWEST_PITCH, BREAK_SOUND_HIGHEST_PITCH);
        _glassBreakSound.Play();
    }
}
