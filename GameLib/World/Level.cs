using GameLib.Core;
using GameLib.Entities;
using GameLib.Files.SaveFiles;
using GameLib.Logging;
using GameLib.World.Props;
using GameLib.World.Tiles;
using SFML.Graphics;
using SFML.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameLib.World
{
    public class Level
    {
        #region ATTTRIBUTES

        private Guid _id;
        private int _index;
        private string _name;
        private Vector2i _gridSize;
        private Vector2f _tileRenderSize;
        private Vector2i _playerSpawnTile;
        private Tile[,] _tiles;
        private List<Prop> _props;
        private List<NpcEntity> _npcEntities;

        #endregion

        #region GET_SET

        public Guid ID { get { return _id; } }
        public int Index { get { return _index; } }
        public string Name { get { return _name; } }

        public Vector2i GridSize { get { return _gridSize; } }
        public Vector2f TileRenderSize { get { return _tileRenderSize; } }
        public Vector2i PlayerSpawnTile { get { return _playerSpawnTile; } internal set { _playerSpawnTile = value; } }
        public Tile[,] Tiles { get { return _tiles; } }
        public List<Prop> Props { get { return _props; } }
        public List<NpcEntity> NpcEntities { get { return _npcEntities; } }

        public Vector2f RenderSize
        {
            get
            {
                return new Vector2f
                {
                    X = _gridSize.X * _tileRenderSize.X,
                    Y = _gridSize.Y * _tileRenderSize.Y
                };
            }
        }

        #endregion

        internal Level(int index, Vector2i gridSize, Vector2f tileRenderSize, string name)
        {
            _id = Guid.NewGuid();
            _index = index;
            _name = name;
            _gridSize = gridSize;
            _tileRenderSize = tileRenderSize;
            _playerSpawnTile = new(0, 0);
            _tiles = new Tile[gridSize.X, gridSize.Y];
            _props = [];
            _npcEntities = [];

            for (int x = 0; x < gridSize.X; ++x)
            {
                for (int y = 0; y < gridSize.Y; ++y)
                {
                    _tiles[x, y] = new Tile(TileType.Void, new Vector2i(x, y), _tileRenderSize);
                }
            }

        }

        internal Level(LevelSave save)
        {
            _id = new Guid(save.ID);
            _index = save.Index;
            _name = save.Name;
            _gridSize = new(save.GridSize_X, save.GridSize_Y);
            _tileRenderSize = new(save.TileRenderSize_X, save.TileRenderSize_Y);
            _playerSpawnTile = new(save.PlayerSpawnTile_X, save.PlayerSpawnTile_Y);
            _tiles = new Tile[_gridSize.X, _gridSize.Y];
            _props = [];
            _npcEntities = [];

            for (int x = 0; x < _gridSize.X; ++x)
            {
                for (int y = 0; y < _gridSize.Y; ++y)
                {
                    _tiles[x, y] = new(save.Tiles[x, y], _tileRenderSize);
                }
            }

            for (int i = 0; i < save.Props.Length; ++i)
            {
                _props.Add(new(save.Props[i]));
            }

            for (int i = 0; i < save.NpcEntities.Length; ++i)
            {
                _npcEntities.Add(new(save.NpcEntities[i]));
            }
        }

        //internal void UpdateFrame(long elapsedMs)
        //{
        //    for (int i = 0; i < _npcEntities.Count; ++i)
        //    {
        //        NpcEntity npc = _npcEntities[i];

        //        if (GameLibConfig.Global.IsInPlayMode)
        //            npc = NpcPathManager.ProcessPath(npc, elapsedMs);

        //        npc.UpdateDrawables(elapsedMs);

        //        _npcEntities[i] = npc;
        //    }
        //}

        #region TILE

        internal Tile GetTile(Vector2i gridIndex)
        {
            if (gridIndex.X < 0 || gridIndex.X >= _gridSize.X || gridIndex.Y < 0 || gridIndex.Y >= _gridSize.Y)
                throw new IndexOutOfRangeException("The index given is out of the level grid range");

            return _tiles[gridIndex.X, gridIndex.Y];
        }

        internal Tile? GetTile(string id)
        {
            Guid guid = new(id);

            return GetTile(guid);
        }

        internal Tile? GetTile(Guid id)
        {
            for (int x = 0; x < _gridSize.X; ++x)
            {
                for (int y = 0; y < _gridSize.Y; ++y)
                {
                    if (_tiles[x, y].ID == id)
                    {
                        return _tiles[x, y];
                    }
                }
            }

            return null;
        }

        internal void UpdateTile(Tile tile, Vector2i gridIndex)
        {
            _tiles[gridIndex.X, gridIndex.Y] = tile;
        }

        #endregion

        #region PROP

        internal void AddProp(Prop prop)
        {
            if (_props.Any(x => x.Id == prop.Id))
                throw new Exception("A prop with the same ID already exists in this level");

            _props.Add(prop);
        }

        internal Prop? GetProp(string id)
        {
            Guid guid = new(id);

            return GetProp(guid);
        }

        internal Prop? GetProp(Guid id)
        {
            return _props.FirstOrDefault(x => x.Id == id);
        }

        internal Prop? GetProp(Vector2i gridIndex)
        {
            return _props.FirstOrDefault(x => x.GridIndex == gridIndex);
        }

        internal List<Prop> GetProps(Vector2i gridIndex)
        {
            return _props.Where(x => x.GridIndex != gridIndex).ToList();
        }

        internal void DeleteProp(Prop prop)
        {
            _props = _props.Where(x => x.Id != prop.Id).ToList();
        }


        #endregion

        #region NPC_ENTITY

        internal void AddNpcEntity(NpcEntity npc)
        {
            if (_npcEntities.Any(x => x.ID == npc.ID))
                throw new Exception("A NPC with the same ID already exists in this level");

            _npcEntities.Add(npc);
        }

        internal NpcEntity? GetNpcEntity(string id)
        {
            Guid guid = new(id);

            return GetNpcEntity(guid);
        }

        internal NpcEntity? GetNpcEntity(Guid id)
        {
            return _npcEntities.FirstOrDefault(x => x.ID == id);
        }

        internal NpcEntity? GetNpcEntity(Vector2f screenCoords)
        {
            FloatRect screenPoint = new(screenCoords, new(1.0f, 1.0f));

            foreach (NpcEntity npc in _npcEntities)
            {
                FloatRect? intersection = npc.GlobalBounds.FindIntersection(screenPoint);

                if (intersection != null)
                    return npc;
            }

            return null;
        }

        internal void DeleteNpcEntity(NpcEntity npc)
        {
            _npcEntities = _npcEntities.Where(x => x.ID != npc.ID).ToList();
        }

        internal void UpdateNpcEntity(Guid id, NpcEntity npc)
        {
            int index = 0;

            for (int i = 0; i < _npcEntities.Count; ++i)
            {
                if (_npcEntities[i].ID == id)
                {
                    index = i;
                    break;
                }
            }

            _npcEntities[index] = npc;
        }

        #endregion





    }
}
