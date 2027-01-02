using Godot;

namespace Game.Scripts;

public partial class TileMapLayer : Godot.TileMapLayer
{
	// Вокруг созданных тайлов создаём прозрачные твёрдые тайлы,
	// через которые существа не могут пройти
	public override void _Ready()
	{
		// Координаты прозрачного тайла, через который нельзя пройти,
		// в тайлсете
		var solidTileAtlasCoords = new Vector2I(10, 5);
		
		var filledTiles = GetUsedCells();

		foreach (var filledTile in filledTiles)
		{
			foreach (var neighbor in GetSurroundingCells(filledTile))
			{
				if (GetCellSourceId(neighbor) == -1)
				{
					SetCell(neighbor, 0, solidTileAtlasCoords);
				}
			}
		}
	}
}
