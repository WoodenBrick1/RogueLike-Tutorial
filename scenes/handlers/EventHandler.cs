using Game.Actions;
using Game.Actions.EscapeAction;
using Game.Actions.LoadGameAction;
using Game.Actions.MovementAction;
using Game.Actions.SaveGameAction;
using Godot;
using Godot.Collections;

namespace Game.Handlers.EventHandler;

public partial class EventHandler : Node
{

	private static readonly Dictionary<string, Vector2I> DIRECTIONS = new()
	{
		{ "up", Vector2I.Up },
		{ "left", Vector2I.Left },
		{ "down", Vector2I.Down },
		{ "right", Vector2I.Right }
	};

	public static Action HandleInputEvent(InputEvent inputEvent)
	{
		if (inputEvent is InputEventKey keyEvent)
		{
			return HandleKeyboardEvent(keyEvent);
		}

		return null;
	}

	private static Action HandleKeyboardEvent(InputEventKey inputEvent)
	{
		foreach (var direction in DIRECTIONS.Keys)
		{
			if (inputEvent.IsActionPressed("move_" + direction))
			{
				return new MovementAction(DIRECTIONS[direction]);
			}
		}

		if (inputEvent.IsActionPressed("save_game"))
		{
			return new SaveGameAction();
		}
		if (inputEvent.IsActionPressed("load_game"))
		{
			return new LoadGameAction();
		}


		if (inputEvent.IsActionPressed("ui_cancel"))
		{
			return new EscapeAction();
		}

		return null;
	}
}
