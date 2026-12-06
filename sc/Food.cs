using Godot;
using System;

public partial class Food : Node2D
{
	[Export] private int _maxHp = 4;
	[Export] private AnimatedSprite2D _animatedSprite;
	[Export] private string[] _frames;

	private int _hp;
	
	public override void _Ready()
	{
		_hp = _maxHp;
		_animatedSprite.Animation = _frames[_hp];
	}

	public void Eat()
	{
		_hp -= 1;
		
		if (_hp <= 0) {
			QueueFree();
			return;
		}
		
		_animatedSprite.Animation = _frames[_hp];
	}
}
