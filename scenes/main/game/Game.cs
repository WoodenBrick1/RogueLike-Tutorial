using Godot;
using Game.Handlers.EventHandler;

namespace Game;

public partial class Game : Node
{
	public readonly Vector2I GAME_SIZE = new(40, 22);
	public readonly Vector2I TILE_SIZE = new(16, 16);

	public Sprite2D player;
	public EventHandler eventHandler;

	public override void _Ready()
	{
		player = GetNode<Sprite2D>("Player");
		eventHandler = GetNode<EventHandler>("Event Handler");

		var center = GAME_SIZE / 2;
		player.GlobalPosition = center * TILE_SIZE;

	}

	public override void _Input(InputEvent inputEvent)
	{
		var action = EventHandler.HandleInputEvent(inputEvent);

		action?.Execute(this);
	}
}