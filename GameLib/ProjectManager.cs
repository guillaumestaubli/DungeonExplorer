using System;
using System.Collections.Generic;
using System.Text;

using Newtonsoft.Json;

using SFML.System;

using GameLib.Files;
using GameLib.Files.SaveFiles;
using GameLib.World;

using static GameLib.Files.FilesManager;


namespace GameLib
{
    public static class ProjectManager
    {
        public static string CreateNewProject(string worldName, string dirMain, Vector2i gridSize, Vector2f tileRenderSize)
        {
            FilesManagerConfig.Init(dirMain, worldName);

            _ = IOHelper.CreateDirectory(FilesManagerConfig.PathDirMain);
            _ = IOHelper.CreateDirectory(FilesManagerConfig.PathDirLevels);
            _ = IOHelper.CreateDirectory(FilesManagerConfig.PathDirRessources);
            _ = IOHelper.CreateDirectory(FilesManagerConfig.PathDirResDoors);
            _ = IOHelper.CreateDirectory(FilesManagerConfig.PathDirResEntities);
            _ = IOHelper.CreateDirectory(FilesManagerConfig.PathDirResGrounds);
            _ = IOHelper.CreateDirectory(FilesManagerConfig.PathDirResPlayer);
            _ = IOHelper.CreateDirectory(FilesManagerConfig.PathDirResProps);
            _ = IOHelper.CreateDirectory(FilesManagerConfig.PathDirResWalls);

            World.World.CreateNewWorld(gridSize, tileRenderSize);

            WorldSave worldSave = new()
            {
                PathLevels = FilesManagerConfig.PathDirLevels,
                PathFirstLevel = FilesManagerConfig.PathDirLevels + "\\" + "level_0.json",
                LevelCount = 1,
                Levels = [FilesManagerConfig.PathDirLevels + "\\" + "level_0.json"],
                PathRessources = FilesManagerConfig.PathDirRessources,
                RessourcesDoors = [],
                RessourcesEntities = [],
                RessourcesGrounds = [],
                RessourcesPlayer = [],
                RessourcesProps = [],
                RessourcesWalls = []
            };

            // WORLD
            string worldSaveJson = JsonConvert.SerializeObject(worldSave, Newtonsoft.Json.Formatting.Indented);

            _ = IOHelper.CreateFile(FilesManagerConfig.PathFileWorld);
            _ = IOHelper.WriteToFile(FilesManagerConfig.PathFileWorld, worldSaveJson, false, Encoding.UTF8);

            // FIRST LEVEL
            LevelSave levelSave = new(World.World.CurrentLevel);
            string levelSaveJson = JsonConvert.SerializeObject(levelSave, Newtonsoft.Json.Formatting.Indented);

            _ = IOHelper.CreateFile(worldSave.PathFirstLevel);
            _ = IOHelper.WriteToFile(worldSave.PathFirstLevel, levelSaveJson, false, Encoding.UTF8);

            // PLAYER
            PlayerSave playerSave = new(World.World.Player);
            string playerSaveJson = JsonConvert.SerializeObject(playerSave, Formatting.Indented);

            _ = IOHelper.CreateFile(FilesManagerConfig.PathFilePlayer);
            _ = IOHelper.WriteToFile(FilesManagerConfig.PathFilePlayer, playerSaveJson, false, Encoding.UTF8);



            return FilesManagerConfig.PathFileWorld;
        }

        public static void SaveProject()
        {
            WorldSave worldSave = LoadWorldSave(FilesManagerConfig.PathFileWorld);

            worldSave.LevelCount = World.World.Levels.Count;

            worldSave.RessourcesDoors = World.World.TexturesDoorsFiles.ToArray();
            worldSave.RessourcesEntities = World.World.TexturesEntitiesFiles.ToArray();
            worldSave.RessourcesGrounds = World.World.TexturesGroundFiles.ToArray();
            worldSave.RessourcesPlayer = World.World.TexturesPlayerFiles.ToArray();
            worldSave.RessourcesProps = World.World.TexturesPropsFiles.ToArray();
            worldSave.RessourcesWalls = World.World.TexturesWallsFiles.ToArray();

            string worldSaveJson = JsonConvert.SerializeObject(worldSave, Formatting.Indented);

            _ = IOHelper.WriteToFile(FilesManagerConfig.PathFileWorld, worldSaveJson, false, Encoding.UTF8);

            // LEVELS
            foreach (Level level in World.World.Levels)
            {
                LevelSave levelSave = new LevelSave(level);

                string levelSaveJson = JsonConvert.SerializeObject(levelSave, Formatting.Indented);

                _ = IOHelper.WriteToFile(worldSave.PathFirstLevel, levelSaveJson, false, Encoding.UTF8);
            }

            // PLAYER
            PlayerSave playerSave = new(World.World.Player);
            string playerSaveJson = JsonConvert.SerializeObject(playerSave, Formatting.Indented);

            _ = IOHelper.WriteToFile(FilesManagerConfig.PathFilePlayer, playerSaveJson, false, Encoding.UTF8);

        }
    }
}
