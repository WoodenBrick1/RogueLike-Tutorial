using Game.Utils;
using Godot;
using Game.Resources.Entity;

namespace Game.Main.Entity;

public partial class Entity : Sprite2D
{
	private Vector2I _gridPosition;

	public Vector2I GridPosition
	{
		get => _gridPosition;
		set
		{
			_gridPosition = value;
			Position = Grid.GridToWorld(value);
		}
	}

	public Entity(Vector2I startPosition, EntityDefinition entityDefinition)
	{
		const bool centered = false;
		GridPosition = startPosition;
		Texture = entityDefinition.texture;
		Modulate = entityDefinition.color;
	}


	public void Move(Vector2I moveOffset)
	{
		GridPosition += moveOffset;
	}

}
