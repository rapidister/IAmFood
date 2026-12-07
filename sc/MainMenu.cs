using Godot;
using System;
using System.Linq;

public partial class MainMenu : Control
{
	[Export] private Button[] _levelsButton;
	[Export] private Button _creditsButton;
	public override void _Ready()
	{
		_levelsButton[0].Pressed += OnLevel1ButtonPressed;
		_levelsButton[1].Pressed += OnLevel2ButtonPressed;
		_levelsButton[2].Pressed += OnLevel3ButtonPressed;
		_levelsButton[3].Pressed += OnLevel4ButtonPressed;
		_levelsButton[4].Pressed += OnLevel5ButtonPressed;
		_creditsButton.Pressed += CreditsButtonOnPressed;
	}

	private void OnLevel1ButtonPressed()
	{
		LevelManager.StartLevel(this, 0);
	}
	
	private void OnLevel2ButtonPressed()
	{
		LevelManager.StartLevel(this, 1);
	}

	private void OnLevel3ButtonPressed()
	{
		LevelManager.StartLevel(this, 2);
	}

	private void OnLevel4ButtonPressed()
	{
		LevelManager.StartLevel(this, 3);
	}

	private void OnLevel5ButtonPressed()
	{
		LevelManager.StartLevel(this, 4);
	}
	
	private void CreditsButtonOnPressed()
	{
		LevelManager.GoToCredits(this);
	}
}