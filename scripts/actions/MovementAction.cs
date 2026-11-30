using Godot;
using System;
using Game;

namespace Game.Actions.MovementAction;

public partial class MovementAction : Action
{

	Vector2I offset;

	public MovementAction(Vector2I newOffset)
	{
		offset = newOffset;
	}

	public override void Execute(Game game)
	{
		game.player.GlobalPosition += (Vector2)(offset * game.TILE_SIZE);
	}
}
