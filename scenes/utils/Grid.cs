using Godot;

namespace Game.Utils;

public static class Grid
{
	public static readonly Vector2I TILE_SIZE = new(16, 16);


	public static Vector2I GridToWorld(Vector2I gridPos)
	{
		return gridPos * TILE_SIZE;
	}

	public static Vector2I WorldToGrid(Vector2I worldPos)
	{
		return worldPos / TILE_SIZE;
	}
}
