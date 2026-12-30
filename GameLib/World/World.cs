using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using GameLib.Core;
using GameLib.Entities;
using GameLib.Files;
using GameLib.Files.SaveFiles;
using GameLib.Logging;
using GameLib.Ressources;
using GameLib.Ressources.Textures;
using GameLib.World.Props;
using GameLib.World.Tiles;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace GameLib.World
{
    public static class World
    {
        #region ATTTRIBUTES

        private static List<Level> _levels = new List<Level>();
        private static int _currentLevelIndex = 0;
        private static Player _player = new();

        private static List<string> _texturesDoorsFiles = [];
        private static List<string> _texturesEntitiesFiles = [];
        private static List<string> _texturesGroundFiles = [];
        private static List<string> _texturesPlayerFiles = [];
        private static List<string> _texturesPropsFiles = [];
        private static List<string> _texturesWallsFiles = [];

        #endregion

        #region GET_SET

        public static List<Level> Levels { get { return _levels; } }
        public static Level CurrentLevel { get { return _levels[CurrentLevelIndex]; } }
        public static int CurrentLevelIndex { get { return _currentLevelIndex; } }
        public static Player Player { get { return _player; } }

        public static List<string> TexturesDoorsFiles { get { return _texturesDoorsFiles; } set { _texturesDoorsFiles = value; } }
        public static List<string> TexturesEntitiesFiles { get { return _texturesEntitiesFiles; } set { _texturesEntitiesFiles = value; } }
        public static List<string> TexturesGroundFiles { get { return _texturesGroundFiles; } set { _texturesGroundFiles = value; } }
        public static List<string> TexturesPlayerFiles { get { return _texturesPlayerFiles; } set { _texturesPlayerFiles = value; } }
        public static List<string> TexturesPropsFiles { get { return _texturesPropsFiles; } set { _texturesPropsFiles = value; } }
        public static List<string> TexturesWallsFiles { get { return _texturesWallsFiles; } set { _texturesWallsFiles = value; } }

        #endregion

        #region WORLD_CREATION

        /// <summary>
        /// Create a default new world
        /// </summary>
        /// <param name="gridSize">Size of the grid of the first level</param>
        /// <param name="tileRenderSize">Render size of a tile in px</param>
        /// <returns></returns>
        public static bool CreateNewWorld(Vector2i gridSize, Vector2f tileRenderSize)
        {
            bool outSuccess = true;

            // levels
            _levels = [CreateDefaultFirstLevel(gridSize, tileRenderSize)];

            // player
            _player = CreateDefaultPlayer(tileRenderSize);

            return outSuccess;
        }

        private static Level CreateDefaultFirstLevel(Vector2i gridSize, Vector2f tileRenderSize)
        {
            Level outLevel = new(0, gridSize, tileRenderSize, "level_0");

            return outLevel;
        }

        private static Player CreateDefaultPlayer(Vector2f renderSize)
        {
            Vector2i gridIndex = new(0, 0);
            Vector2f position = new()
            {
                X = gridIndex.X * renderSize.X,
                Y = gridIndex.Y * renderSize.Y
            };

            Vector2f size = renderSize;

            Dictionary<Entities.Action, PlayerTexture> textures = [];

            foreach (Entities.Action action in Enum.GetValues<Entities.Action>())
            {
                textures.Add(action, RessourcesManager.PlayerTextureNotFound);
            }

            Player outPlayer = new(position, size, textures);

            return outPlayer;
        }

        #endregion

        #region LOAD_SAVE

        /// <summary>
        /// Load a project from a file (.world)
        /// </summary>
        /// <param name="path">path of the .world file</param>
        public static void LoadFromFile(string path)
        {
            _levels.Clear();

            WorldSave worldSave = FilesManager.LoadWorldSave(path);

            // Load textures
            _texturesDoorsFiles = worldSave.RessourcesDoors.ToList();
            _texturesEntitiesFiles = worldSave.RessourcesEntities.ToList();
            _texturesGroundFiles = worldSave.RessourcesGrounds.ToList();
            _texturesPlayerFiles = worldSave.RessourcesPlayer.ToList();
            _texturesPropsFiles = worldSave.RessourcesProps.ToList();
            _texturesWallsFiles = worldSave.RessourcesWalls.ToList();

            RessourcesManager.Init();

            // load levels
            foreach (string levelPath in worldSave.Levels)
            {
                LevelSave levelSave = FilesManager.LoadLevelSave(levelPath);

                Level level = new(levelSave);

                _levels.Add(level);
            }

            LevelSave firstLevelSave = FilesManager.LoadLevelSave(worldSave.PathFirstLevel);

            Level? firstLevel = _levels.Where(x => x.ID.ToString() == firstLevelSave.ID).FirstOrDefault();

            if (firstLevel == null)
                _currentLevelIndex = 0;
            else
            {
                for (int i = 0; i < _levels.Count; ++i)
                {
                    if (_levels[i].ID == firstLevel.ID)
                    {
                        _currentLevelIndex = i;
                        break;
                    }
                }
            }

            _player = LoadPlayer();

            return;
        }

        /// <summary>
        /// Load the player datas from the .json file in the current project folder
        /// </summary>
        /// <returns></returns>
        private static Player LoadPlayer()
        {
            PlayerSave playerSave = FilesManager.LoadPlayerSave();

            Vector2i gridIndex = _levels[_currentLevelIndex].PlayerSpawnTile;

            Vector2f position = new()
            {
                X = gridIndex.X * _levels[_currentLevelIndex].TileRenderSize.X,
                Y = gridIndex.Y * _levels[_currentLevelIndex].TileRenderSize.Y,
            };

            Vector2f size = _levels[_currentLevelIndex].TileRenderSize;

            Dictionary<Entities.Action, PlayerTexture> textures = [];

            foreach (KeyValuePair<Entities.Action, string> keyVal in playerSave.Textures)
            {
                PlayerTexture texture = RessourcesManager.GetPlayerTexture(keyVal.Value);

                textures.Add(keyVal.Key, texture);
            }

            Player outPlayer = new(position, size, textures);

            return outPlayer;

        }

        #endregion

        #region UTILS

        /// <summary>
        /// Convert screen/world coordinates to grid index for the current level
        /// </summary>
        /// <param name="screenCoords"></param>
        /// <returns></returns>
        public static Vector2i ConvertWorldCoordsToGridIndex(Vector2f screenCoords)
        {
            int x = (int)(screenCoords.X / _levels[_currentLevelIndex].TileRenderSize.X);
            int y = (int)(screenCoords.Y / _levels[_currentLevelIndex].TileRenderSize.Y);

            return new(x, y);
        }

        public static Vector2f ConvertGridIndexToWorldCoords(Vector2i gridIndex)
        {
            float x = gridIndex.X * _levels[_currentLevelIndex].TileRenderSize.X;
            float y = gridIndex.Y * _levels[_currentLevelIndex].TileRenderSize.Y;

            return new(x, y);
        }

        #endregion

        #region TEXTURES

        public static void AddTileTextureFile(string file, TileType type)
        {
            switch (type)
            {
                case TileType.Ground:
                    {
                        _texturesGroundFiles.Add(file);
                        break;
                    }
                case TileType.Wall:
                    {
                        _texturesWallsFiles.Add(file);
                        break;
                    }
                case TileType.Door:
                    {
                        _texturesDoorsFiles.Add(file);
                        break;
                    }
            }
        }

        public static void AddPropTextureFile(string file)
        {
            _texturesPropsFiles.Add(file);
        }

        public static void AddPlayerTextureFile(string imgFile, string jsonFile)
        {
            _texturesPlayerFiles.Add(imgFile);
            _texturesPlayerFiles.Add(jsonFile);
        }

        public static void AddNpcEntityTextureFile(string imgFile, string jsonFile)
        {
            _texturesEntitiesFiles.Add(imgFile);
            _texturesEntitiesFiles.Add(jsonFile);
        }


        public static void RemoveTileTextureFile(TileTexture texture, TileType tileType)
        {
            switch (tileType)
            {
                case TileType.Ground:
                    {
                        _texturesGroundFiles = _texturesGroundFiles.Where(x => x != texture.Path).ToList();
                        break;
                    }
                case TileType.Wall:
                    {
                        _texturesWallsFiles = _texturesWallsFiles.Where(x => x != texture.Path).ToList();
                        break;
                    }
                case TileType.Door:
                    {
                        _texturesDoorsFiles = _texturesDoorsFiles.Where(x => x != texture.Path).ToList();
                        break;
                    }
            }
        }

        public static void RemovePropTextureFile(PropTexture texture)
        {
            _texturesPropsFiles = _texturesPropsFiles.Where(x => x != texture.Path).ToList();
        }

        public static void RemovePlayerTextureFile(PlayerTexture texture)
        {
            string imgFile = texture.Path;
            string jsonFile = texture.Path.Split('.').First() + ".json";

            _texturesPlayerFiles = _texturesPlayerFiles.Where(x => x != imgFile).ToList();
            _texturesPlayerFiles = _texturesPlayerFiles.Where(x => x != jsonFile).ToList();
        }

        public static void RemoveNpcEntityTextureFile(NpcEntityTexture texture)
        {
            string imgFile = texture.Path;
            string jsonFile = texture.Path.Split('.').First() + ".json";

            _texturesEntitiesFiles = _texturesEntitiesFiles.Where(x => x != imgFile).ToList();
            _texturesEntitiesFiles = _texturesEntitiesFiles.Where(x => x != jsonFile).ToList();
        }

        #endregion

        #region TILES

        /// <summary>
        /// Get a tile from the current level from grid coordinates
        /// </summary>
        /// <param name="gridIndex"></param>
        /// <returns></returns>
        public static Tile GetTile(Vector2i gridIndex)
        {
            return _levels[_currentLevelIndex].GetTile(gridIndex);
        }

        /// <summary>
        /// Get a tile from the current level from screen coordinates
        /// </summary>
        /// <param name="screenCoords"></param>
        /// <returns></returns>
        public static Tile GetTile(Vector2f screenCoords)
        {
            Vector2i index = ConvertWorldCoordsToGridIndex(screenCoords);

            return GetTile(index);
        }

        /// <summary>
        /// Update the specified tile in the current level
        /// </summary>
        /// <param name="tile"></param>
        /// <param name="gridIndex"></param>
        public static void UpdateTile(Tile tile, Vector2i gridIndex)
        {
            Level level = _levels[_currentLevelIndex];

            level.UpdateTile(tile, gridIndex);

            _levels[_currentLevelIndex] = level;
        }

        #endregion

        #region PROPS

        /// <summary>
        /// Add a Prop in the current level
        /// </summary>
        /// <param name="prop"></param>
        public static void AddProp(Prop prop)
        {
            Level level = _levels[_currentLevelIndex];

            level.AddProp(prop);

            _levels[_currentLevelIndex] = level;
        }

        /// <summary>
        /// Get the prop located at the specified index on the world grid in the current level
        /// </summary>
        /// <param name="gridIndex"></param>
        /// <returns>null if no prop is found</returns>
        public static Prop? GetProp(Vector2i gridIndex)
        {
            return _levels[_currentLevelIndex].GetProp(gridIndex);
        }

        /// <summary>
        /// Get all the props located at the specified index on the world grid in the current level
        /// </summary>
        /// <param name="gridIndex"></param>
        /// <returns>Empty list if no props were found</returns>
        public static List<Prop> GetProps(Vector2i gridIndex)
        {
            return _levels[_currentLevelIndex].GetProps(gridIndex);
        }

        /// <summary>
        /// Delete the specified prop from the current level
        /// </summary>
        /// <param name="prop">Prop to delete</param>
        public static void DeleteProp(Prop prop)
        {
            Level level = _levels[_currentLevelIndex];

            level.DeleteProp(prop);

            _levels[_currentLevelIndex] = level;
        }

        #endregion

        #region PLAYER

        /// <summary>
        /// Define the spawn point of the player for the current level
        /// </summary>
        /// <param name="gridIndex"></param>
        /// <returns></returns>
        public static bool SetPlayerSpawnTile(Vector2i gridIndex)
        {
            Level level = _levels[_currentLevelIndex];

            Vector2i oldTile = level.PlayerSpawnTile;

            if (gridIndex.X >= 0 && gridIndex.X < level.GridSize.X && gridIndex.Y >= 0 && gridIndex.Y < level.GridSize.Y)
            {
                level.PlayerSpawnTile = gridIndex;
                Logger.Info("World.SetPlayerSpawnTile", $"Player spawn tile changed from [{oldTile.X};{oldTile.Y}] to [{gridIndex.X};{gridIndex.Y}]");
            }
            else
            {
                Logger.Warn("World.SetPlayerSpawnTile", $"New tile index was out of bounds : [{gridIndex.X};{gridIndex.Y}]");
                return false;
            }

            _levels[_currentLevelIndex] = level;

            return true;
        }

        /// <summary>
        /// Bind a PlayerTexture to an action of the player
        /// </summary>
        /// <param name="action"></param>
        /// <param name="texture"></param>
        public static void SetPlayerTextureForAction(Entities.Action action, PlayerTexture texture)
        {
            _player.AddTexture(action, texture);
        }

        /// <summary>
        /// Get the global direction depending on the movement
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        private static Direction GetGlobalPlayerDirection(Vector2f offset)
        {
            Direction direction = Direction.None;

            if (offset.Y >= 0) // => South
            {
                if (offset.X >= 0) // => South East
                {
                    if (Math.Abs(offset.Y) >= Math.Abs(offset.X))
                    {
                        direction = Direction.South;
                    }
                    else
                    {
                        direction = Direction.East;
                    }
                }
                else // => South West
                {
                    if (Math.Abs(offset.Y) >= Math.Abs(offset.X))
                    {
                        direction = Direction.South;
                    }
                    else
                    {
                        direction = Direction.West;
                    }
                }
            }
            else // => North
            {
                if (offset.X >= 0) // => North East
                {
                    if (Math.Abs(offset.Y) >= Math.Abs(offset.X))
                    {
                        direction = Direction.North;
                    }
                    else
                    {
                        direction = Direction.East;
                    }
                }
                else // => North West
                {
                    if (Math.Abs(offset.Y) >= Math.Abs(offset.X))
                    {
                        direction = Direction.North;
                    }
                    else
                    {
                        direction = Direction.West;
                    }
                }
            }

            return direction;
        }

        /// <summary>
        /// Handle the player movements based on the keyboard inputs
        /// </summary>
        public static void MovePlayer()
        {
            bool northPressed = Keyboard.IsKeyPressed(GameLibConfig.Controls.KeyMoveNorth);
            bool southPressed = Keyboard.IsKeyPressed(GameLibConfig.Controls.KeyMoveSouth);
            bool westPressed = Keyboard.IsKeyPressed(GameLibConfig.Controls.KeyMoveWest);
            bool eastPressed = Keyboard.IsKeyPressed(GameLibConfig.Controls.KeyMoveEast);

            bool sprintPressed = Keyboard.IsKeyPressed(GameLibConfig.Controls.KeyMoveSprint);

            if (!northPressed && !southPressed && !westPressed && !eastPressed)
            {
                if (_player.Action != Entities.Action.Idle)
                    _player.SetAction(Entities.Action.Idle);

                return;
            }

            float delta = GameLibConfig.Controls.MoveOffsetPerFrame;

            if (sprintPressed)
                delta *= GameLibConfig.Controls.SprintRatio;

            Vector2f offset = new(0.0f, 0.0f);

            if (northPressed)
                offset.Y -= delta;

            if (southPressed)
                offset.Y += delta;

            if (westPressed)
                offset.X -= delta;

            if (eastPressed)
                offset.X += delta;

            offset = CollisionManager.DetectAndCorrectPlayerCollisionsWhenMoving(offset);

            Direction direction = GetGlobalPlayerDirection(offset);

            _player.Move(offset, direction);

            if (sprintPressed)
                _player.SetAction(Entities.Action.Run);
            else
                _player.SetAction(Entities.Action.Walk);
        }



        public static void TriggerPlayerAttack()
        {

        }

        #endregion

        #region ENTITIES

        /// <summary>
        /// Add an entity in the current level
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <param name="gridIndex"></param>
        /// <param name="renderSize"></param>
        /// <param name="texturesByActions"></param>
        public static void AddNpcEntity(Guid id, NpcEntityType type, Vector2i gridIndex, Vector2f renderSize, Dictionary<Entities.Action, NpcEntityTexture> texturesByActions)
        {
            Tile tile = GetTile(gridIndex);

            NpcEntity npc = new(
                position: tile.RenderPosition,
                size: renderSize,
                type: type,
                textures: texturesByActions
                );

            Level level = _levels[_currentLevelIndex];

            level.AddNpcEntity(npc);

            _levels[_currentLevelIndex] = level;
        }

        /// <summary>
        /// Get an entity from the current level
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static NpcEntity? GetNpcEntity(Guid id)
        {
            return _levels[_currentLevelIndex].GetNpcEntity(id);
        }

        /// <summary>
        /// Get an entity from the current level
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static NpcEntity? GetNpcEntity(string id)
        {
            return _levels[_currentLevelIndex].GetNpcEntity(id);
        }

        /// <summary>
        /// Get an entity from the current level
        /// </summary>
        /// <param name="screenCoords"></param>
        /// <returns></returns>
        public static NpcEntity? GetNpcEntity(Vector2f screenCoords)
        {
            return _levels[_currentLevelIndex].GetNpcEntity(screenCoords);
        }

        public static void UpdateNpcEntity(Guid id, NpcEntity npc)
        {
            _levels[_currentLevelIndex].UpdateNpcEntity(id, npc);
        }

        /// <summary>
        /// Delete an entity from the current level
        /// </summary>
        /// <param name="npc"></param>
        public static void DeleteNpcEntity(NpcEntity npc)
        {
            Level level = _levels[_currentLevelIndex];

            level.DeleteNpcEntity(npc);

            _levels[_currentLevelIndex] = level;
        }

        #endregion

        #region RENDERING

        /// <summary>
        /// Update the drawables of the game needed to draw the frame on the screen
        /// </summary>
        /// <param name="elapsedMs"></param>
        public static void UpdateFrame(long elapsedMs)
        {
            Level level = _levels[_currentLevelIndex];

            for (int i = 0; i < level.NpcEntities.Count; ++i)
            {
                NpcEntity npc = level.NpcEntities[i];

                if (GameLibConfig.Global.IsInPlayMode)
                    npc = NpcPathManager.ProcessPath(npc, elapsedMs);

                npc.UpdateDrawables(elapsedMs);

                level.NpcEntities[i] = npc;
            }

            _levels[_currentLevelIndex] = level;

            _player.UpdateDrawables(elapsedMs);
        }

        #endregion
    }
}
