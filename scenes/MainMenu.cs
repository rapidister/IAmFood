using Godot;
using System;

public partial class MainMenu : Control
{
	[Export] private Button _startGameButton;
	public override void _Ready()
	{
		_startGameButton.Pressed += StartGameButtonOnPressed;
	}

	private void StartGameButtonOnPressed()
	{
		LevelManager.Start(this);
	}
}