using GameLib.World;
using GameLib.World.Props;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameLib.Files.SaveFiles
{
    internal class LevelSave
    {
        public string ID { get; set; } = "#";
        public int Index { get; set; } = -1;
        public string Name { get; set; } = "#";
        public int GridSize_X { get; set; } = -1;
        public int GridSize_Y { get; set; } = -1;
        public float TileRenderSize_X { get; set; } = -1.0f;
        public float TileRenderSize_Y { get; set; } = -1.0f;
        public int PlayerSpawnTile_X { get; set; } = 0;
        public int PlayerSpawnTile_Y { get; set; } = 0;

        public TileSave[,] Tiles { get; set; } = new TileSave[0, 0];
        public PropSave[] Props { get; set; } = [];
        public NpcEntitySave[] NpcEntities { get; set; } = [];

        internal LevelSave()
        {

        }

        internal LevelSave(Level level)
        {
            ID = level.ID.ToString();
            Index = level.Index;
            Name = level.Name;
            GridSize_X = level.GridSize.X;
            GridSize_Y = level.GridSize.Y;
            TileRenderSize_X = level.TileRenderSize.X;
            TileRenderSize_Y = level.TileRenderSize.Y;
            PlayerSpawnTile_X = level.PlayerSpawnTile.X;
            PlayerSpawnTile_Y = level.PlayerSpawnTile.Y;

            Tiles = new TileSave[level.GridSize.X, level.GridSize.Y];
            Props = new PropSave[level.Props.Count];
            NpcEntities = new NpcEntitySave[level.NpcEntities.Count];

            // tiles
            for (int x = 0; x < level.GridSize.X; ++x)
            {
                for (int y = 0; y < level.GridSize.Y; ++y)
                {
                    Tiles[x, y] = new(level.Tiles[x, y]);
                }
            }

            // props
            for (int i = 0; i < level.Props.Count; ++i)
            {
                Props[i] = new(level.Props[i]);
            }

            // npc entities
            for (int i = 0; i < level.NpcEntities.Count; ++i)
            {
                NpcEntities[i] = new(level.NpcEntities[i]);
            }
        }
    }
}
