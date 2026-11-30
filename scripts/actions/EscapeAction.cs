using Godot;
using System;

namespace Game.Actions.EscapeAction;

public partial class EscapeAction : Action
{
    public override void Execute(Game game)
    {
        game.GetTree().Quit();
    }
}
