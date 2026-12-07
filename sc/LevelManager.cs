using Godot;
using System;

public static class LevelManager
{
	private static string[] _levels = [
		"res://scenes/level_0.tscn",
		"res://scenes/level_1.tscn",
		"res://scenes/level_2.tscn",
		"res://scenes/level_3.tscn",
		"res://scenes/level_4.tscn"
	];

	public static void StartLevel(Node node, int levelI)
	{
		node.GetTree().ChangeSceneToFile(_levels[levelI]);
	}

	public static void BackToMainMenu(Node level)
	{
		level.GetTree().ChangeSceneToFile("res://scenes/main_menu.tscn");
		
	}
}
