using Godot;
using System;

[Tool]
public partial class Platform : StaticBody2D
{
    [Export] private bool _isShelfPlatform = true;
    [Export] private Sprite2D _platformShelfSprite;
    [Export] private Sprite2D _platformRoofSprite;

    public override void _Process(double delta)
    {
        if (_isShelfPlatform)
        {
            _platformShelfSprite.Visible = true;
            _platformRoofSprite.Visible = false;
        }
        else
        {
            _platformShelfSprite.Visible = false;
            _platformRoofSprite.Visible = true;
        }
    }
}