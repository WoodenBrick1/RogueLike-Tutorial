using Godot;
using System;

namespace Game;

public partial class Game : Node
{
	[Export]
	Sprite2D player;

	readonly Vector2I GAME_SIZE = new(40, 22);
	public override void _Ready()
	{
		GD.Print("Hello!");

		var center = GAME_SIZE / 2;
		player.GlobalPosition = center;

	}

	public override void _Process(double delta)
	{
	}
}