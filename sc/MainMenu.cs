using Godot;
using System;
using System.Linq;

public partial class MainMenu : Control
{
	[Export] private Button[] _levelsButton;
	public override void _Ready()
	{
		_levelsButton[0].Pressed += OnLevel1ButtonOnPressed;
		_levelsButton[1].Pressed += OnLevel2ButtonOnPressed;
		_levelsButton[2].Pressed += OnLevel3ButtonOnPressed;
		_levelsButton[3].Pressed += OnLevel4ButtonOnPressed;
		_levelsButton[4].Pressed += OnLevel5ButtonOnPressed;

	}

	private void OnLevel1ButtonOnPressed()
	{
		LevelManager.StartLevel(this, 0);
	}
	
	private void OnLevel2ButtonOnPressed()
	{
		LevelManager.StartLevel(this, 1);
	}

	private void OnLevel3ButtonOnPressed()
	{
		LevelManager.StartLevel(this, 2);
	}

	private void OnLevel4ButtonOnPressed()
	{
		LevelManager.StartLevel(this, 3);
	}

	private void OnLevel5ButtonOnPressed()
	{
		LevelManager.StartLevel(this, 4);
	}

}