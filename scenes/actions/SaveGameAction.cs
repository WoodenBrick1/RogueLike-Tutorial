using Game.Globals;

namespace Game.Actions.SaveGameAction;

public partial class SaveGameAction : Action
{
    public override void Execute(Game game)
    {
        SaveLoadManager.Save(game);
    }
}
