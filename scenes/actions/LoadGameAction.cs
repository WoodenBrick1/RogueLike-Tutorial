using Game.Actions;
using Game.Globals;
using Godot;

namespace Game.Actions.LoadGameAction;

public partial class LoadGameAction : Action
{

	public override void Execute(Game game)
	{
		SaveLoadManager.Load(game);
	}
}
