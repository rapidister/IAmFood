using Godot;
using System;

public partial class Level : Node2D
{
	[Export] private Vector2 _spawnPoint;
	[Export] private Area2D _endTriggerArea;
	[Export] private MainCharacter _mainCharacter;

	public override void _Ready()
	{
		AddChild(_mainCharacter);
		_mainCharacter.Position = _spawnPoint;
		_endTriggerArea.BodyEntered += EndTriggerAreaOnBodyEntered;
	}

	public override void _Process(double delta)
	{
	}
	
	private void EndTriggerAreaOnBodyEntered(Node2D body)
	{
	}
}
