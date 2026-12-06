using Godot;
using System;

public partial class Level : Node2D
{
	[Export] private Node2D _spawnPoint;
	[Export] private Area2D _endTriggerArea;
	[Export] private MainCharacter _mainCharacter;

	public override void _Ready()
	{
		_mainCharacter.Position = _spawnPoint.Position;
		_endTriggerArea.BodyEntered += EndTriggerAreaOnBodyEntered;
	}

	public override void _Process(double delta)
	{
	}
	
	private void EndTriggerAreaOnBodyEntered(Node2D body)
	{
		if (body is MainCharacter)
			LevelManager.ChangeLevel(this);
	}

	public void OnPlayerDeath()
	{
		LevelManager.Reset(this);
	}
}
