using Godot;
using System;

public partial class Level : Node2D
{
	private const int FELL_OUT_OF_THE_MAP_HEIGHT = 1650;
	[Export] private Button _restartLevelButton;
	[Export] private CanvasLayer _deathScreenLayer;
	[Export] private Node2D _spawnPoint;
	[Export] private Area2D _endTriggerArea;
	[Export] private MainCharacter _mainCharacter;
	[Export] public int LevelI { get; private set;}

	public override void _Ready()
	{
		_mainCharacter.Position = _spawnPoint.Position;
		_endTriggerArea.BodyEntered += EndTriggerAreaOnBodyEntered;
		_restartLevelButton.Pressed += RestartLevelButtonOnPressed;
	}

	private void RestartLevelButtonOnPressed()
	{
		LevelManager.Reset(this);
	}
	
	private void EndTriggerAreaOnBodyEntered(Node2D body)
	{
		if (body is MainCharacter)
			LevelManager.BackToMainMenu(this);
	}

	public void OnPlayerDeath()
	{
		_mainCharacter.SetProcess(false);
		_deathScreenLayer.Visible = true;
		_mainCharacter.KillPlayer();
	}

	public override void _Process(double delta)
	{
		if (_mainCharacter.Position.Y > FELL_OUT_OF_THE_MAP_HEIGHT)
			OnPlayerDeath();
	}
}
