using Godot;
using System;

public partial class DeathScreenLayer : CanvasLayer
{
    [Export] private VideoStreamPlayer _deathAnimation;
    [Export] private Button _resetButton;
    [Export] private Level _parent;

    public override void _Ready()
    {
        _resetButton.Pressed += ResetButtonOnPressed;
        _deathAnimation.Finished += OnAnimationFinished;
    }

    private void ResetButtonOnPressed()
    {
        LevelManager.Reset(_parent);
    }

    public override void _Process(double delta)
    {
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
}
