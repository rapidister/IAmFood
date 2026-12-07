using Godot;
using System;

public partial class DeathScreenLayer : CanvasLayer
{
    [Export] private VideoStreamPlayer _deathAnimation;
    [Export] private Button _resetButton;
    [Export] private Button _backToMainMenuButton;
    [Export] private Level _parent;
    private bool _lastFrameIsAnythingPressed = false;

    public override void _Ready()
    {
        _resetButton.Pressed += ResetButtonOnPressed;
        _backToMainMenuButton.Pressed += OnBackToMainMenuButtonPressed;
        _deathAnimation.Finished += OnAnimationFinished;
    }

    private void ResetButtonOnPressed()
    {
        LevelManager.StartLevel(_parent, _parent.LevelI);
        Visible = false;
    }

    public override void _Process(double delta)
    {
        bool isAnythingPressed = Input.IsAnythingPressed();
        
        if (_deathAnimation.IsPlaying() && isAnythingPressed && !_lastFrameIsAnythingPressed)
        {
            _deathAnimation.Stop();
            OnAnimationFinished();
        }

        _lastFrameIsAnythingPressed = isAnythingPressed;
        
        if (!Input.IsActionJustPressed("esc")) return;
        
        Visible = !Visible;
        
        _parent.ProcessMode = (Visible) ?
            ProcessModeEnum.Disabled :
            ProcessModeEnum.Always;

    }

    private void OnAnimationFinished()
    {
        _deathAnimation.Visible = false;
        _deathAnimation.ZIndex = -1;
    }
    
    public void PlayDeathAnimation()
    {
        _deathAnimation.ZIndex = 1;
        Visible = true;
        _deathAnimation.Play();
    }

    private void OnBackToMainMenuButtonPressed()
    {
        LevelManager.BackToMainMenu(this);
    }
}
