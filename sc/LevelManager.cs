using Godot;
using System;

public static class LevelManager
{
	private const string Credits = "res://scenes/credits_node.tscn";
	private const string EndCutscene = "res://scenes/end_cutscene.tscn";
	private const string MAIN_MENU = "res://scenes/main_menu.tscn";

	private static readonly string[] Levels = [
		"res://scenes/level_0.tscn",
		"res://scenes/level_1.tscn",
		"res://scenes/level_2.tscn",
		"res://scenes/level_3.tscn",
		"res://scenes/level_4.tscn"
	];
	
	public static void StartLevel(Node node, int levelI)
	{
		node.GetTree().ChangeSceneToFile(Levels[levelI]);
	}

	public static void BackToMainMenu(Node level)
	{
		level.GetTree().ChangeSceneToFile(MAIN_MENU);
	}

	public static void StartEndCutscene(Level level)
	{
		level.GetTree().ChangeSceneToFile(EndCutscene);
	}

	public static void GoToCredits(Node node)
	{
		node.GetTree().ChangeSceneToFile(Credits);
	}
}
