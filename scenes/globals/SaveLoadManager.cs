using Godot;
using Godot.Collections;

namespace Game.Globals;

public partial class SaveLoadManager : Node
{

	const string SAVE_FILENAME = "user://savegame.json";
	const string PLAYER_POSITION_X = "player_position_x";
	const string PLAYER_POSITION_Y = "player_position_y";

	public override void _Ready()
	{
		GD.Print("Loaded: SaveLoadManager Global");
	}

	public static void Save(Game game)
	{
		GD.Print("Save function");

		Dictionary<string, float> save_data = new()
		{
			{PLAYER_POSITION_X, game.player.GlobalPosition.X},
			{PLAYER_POSITION_Y, game.player.GlobalPosition.Y},
		};

		string json_str = Json.Stringify(save_data);
		var file = OpenFile(FileAccess.ModeFlags.Write);

		if (file == null) return;

		file.StoreString(json_str);
		file.Close();
		GD.Print("Game saved");
	}

	public static void Load(Game game)
	{

		GD.Print("Load function");

		var file = OpenFile(FileAccess.ModeFlags.Read);

		if (file == null) return;

		string json_str = file.GetLine();
		Dictionary save_data = Json.ParseString(json_str).AsGodotDictionary();

		GD.Print(save_data);

		if (save_data == null)
		{
			GD.PrintRich("[color=red]Error parsing save_data [/color]");
			return;
		}

		var playerPositionX = (float)save_data[PLAYER_POSITION_X];
		var playerPositionY = (float)save_data[PLAYER_POSITION_Y];

		// if (playerPositionX == null)
		// {
		// 	GD.PrintRich("[color=red]Error parsing playerPosition [/color]");
		// 	return;
		// }

		game.player.GlobalPosition = new Vector2(playerPositionX, playerPositionY);
	}

	private static FileAccess OpenFile(FileAccess.ModeFlags flags)
	{
		var file = FileAccess.Open(SAVE_FILENAME, flags);

		if (file == null)
		{
			Error err = FileAccess.GetOpenError();
			GD.PrintRich($"[color=red]Failed To open {SAVE_FILENAME}. Error: {err}[/color]");
			return null;
		}

		return file;
	}

}
