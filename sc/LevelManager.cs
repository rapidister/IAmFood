using Godot;
using System;

public static class LevelManager
{
	private static int _currentLevel = 0;
	private static string[] _levels =
	[
		"res://scenes/level_2.tscn",
		"res://scenes/level0.tscn",
		"res://scenes/level_1.tscn",
	];

	public static void Start(Node node)
	{
		node.GetTree().ChangeSceneToFile(_levels[_currentLevel]);
	}

	public static void Reset(Node level)
	{
		level.GetTree().ChangeSceneToFile(_levels[_currentLevel]);
	}

	public static void ChangeLevel(Node level)
	{
		_currentLevel++;
		if (_currentLevel > _levels.Length)
		{
			//TODO: win
		}
		else
		{
			level.GetTree().ChangeSceneToFile(_levels[_currentLevel]);
		}
	}
}
