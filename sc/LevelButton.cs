using Godot;
using System;

public partial class LevelButton : Button
{
	public override void _Ready()
	{
		MouseEntered += OnMouseEntered;
		MouseExited += OnMouseExited;
	}

	private void OnMouseEntered()
	{
		Scale = new Vector2(1.1f, 1.1f);
	}

	private void OnMouseExited()
	{
		Scale = new Vector2(1f, 1f);
	}
}
