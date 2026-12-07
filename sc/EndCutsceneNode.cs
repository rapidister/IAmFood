using Godot;
using System;

public partial class EndCutsceneNode : Control
{
	
	[Export] private VideoStreamPlayer _endCutscene;
	public override void _Ready()
	{
		_endCutscene.Finished += EndCutsceneOnFinished;
		_endCutscene.Play();
	}

	private void EndCutsceneOnFinished()
	{
		LevelManager.BackToMainMenu(this);
	}
}
