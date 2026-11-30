using Godot;
using Game.Handlers.EventHandler;
using Game.Resources.Entity;
using Game.Main.Entity;
using Game.Utils;

namespace Game;

public partial class Game : Node
{
	public readonly Vector2I GAME_SIZE = new(40, 22);
	public readonly Vector2I TILE_SIZE = new(16, 16);

	[ExportCategory("Preloads")]
	[Export]
	public EntityDefinition playerDefinition;

	public Entity player;
	public EventHandler eventHandler;
	public Node entities;

	public override void _Ready()
	{
		entities = GetNode("Entities");
		eventHandler = GetNode<EventHandler>("Event Handler");

		Vector2I playerStartingPos = Grid.WorldToGrid((Vector2I)GetViewport().GetVisibleRect().Size.Floor());
		player = new Entity(playerStartingPos, playerDefinition);
		entities.AddChild(player);
		Entity npc = new Entity(playerStartingPos + Vector2I.Left, playerDefinition)
		{
			Modulate = Colors.Orange
		};

		entities.AddChild(npc);


	}

	public override void _Input(InputEvent inputEvent)
	{
		var action = EventHandler.HandleInputEvent(inputEvent);

		action?.Execute(this);
	}
}