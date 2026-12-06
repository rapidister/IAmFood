using Godot;
using System;

public partial class MainCharacterCamera : Camera2D
{

	[Export] private CharacterBody2D _playerBody;
	[Export] private float _cameraXPositionMultiplier = 1.2f;
	[Export] private float _cameraYPositionMultiplier = 0.3f;


	public override void _Process(double delta)
	{
		this.Position = new Vector2(_playerBody.Velocity.X * _cameraXPositionMultiplier, _playerBody.Velocity.Y * _cameraYPositionMultiplier) ;
	}
}
