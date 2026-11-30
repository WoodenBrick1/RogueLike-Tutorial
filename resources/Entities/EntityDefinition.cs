using Godot;

namespace Game.Resources.Entity;

public partial class EntityDefinition : Resource
{
    [ExportCategory("Visuals")]
    [Export]
    public AtlasTexture texture;
    [Export(PropertyHint.ColorNoAlpha)]
    public Color color = Colors.White;
}
