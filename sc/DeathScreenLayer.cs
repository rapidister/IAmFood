using Godot;
using System;

public partial class DeathScreenLayer : CanvasLayer
{
    [Export] private Button _resetButton;
    [Export] private Level _parent;

    public override void _Ready()
    {
        _resetButton.Pressed += ResetButtonOnPressed;
    }

    private void ResetButtonOnPressed()
    {
        LevelManager.StartLevel(_parent, _parent.LevelI);
    }

    public override void _Process(double delta)
    {
        if (!Input.IsActionJustPressed("esc")) return;
        
        Visible = !Visible;
        
        _parent.ProcessMode = (Visible) ?
            ProcessModeEnum.Disabled :
            ProcessModeEnum.Always;
    }
}
