using GameLib.Entities;
using GameLib.Ressources.Textures;
using SFML.System;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace GameLib.Files.SaveFiles
{
    internal class NpcEntitySave
    {
        public string Id { get; set; } = "#";
        public NpcEntityType Type { get; set; } = NpcEntityType.None;
        public Direction Direction { get; set; } = Direction.None;
        public Entities.Action Action { get; set; } = Entities.Action.None;
        public float RenderPosition_X { get; set; } = 0.0f;
        public float RenderPosition_Y { get; set; } = 0.0f;
        public float RenderSize_X { get; set; } = 0.0f;
        public float RenderSize_Y { get; set; } = 0.0f;
        public Dictionary<Entities.Action, string> Textures { get; set; } = [];
        public List<NpcPathStepSave> PathSteps { get; set; } = [];

        internal NpcEntitySave()
        {

        }

        internal NpcEntitySave(NpcEntity entity)
        {
            Id = entity.ID.ToString();
            Type = entity.Type;
            Direction = Direction.South;
            Action = Entities.Action.Idle;
            RenderPosition_X = entity.SpawnRenderPosition.X;
            RenderPosition_Y = entity.SpawnRenderPosition.Y;
            RenderSize_X = entity.RenderSize.X;
            RenderSize_Y = entity.RenderSize.Y;

            foreach (KeyValuePair<Entities.Action, NpcEntityTexture> keyVal in entity.Textures)
            {
                Textures.Add(keyVal.Key, keyVal.Value.Name);
            }

            foreach (NpcPathStep step in entity.PathSteps)
            {
                PathSteps.Add(new(step));
            }
        }
    }

    internal class NpcEntityTextureSave
    {
        public string File { get; set; } = "";
        public Entities.Action Action { get; set; } = Entities.Action.None;
        public int Duration { get; set; } = 1000;
        public int TileSize_X { get; set; } = 0;
        public int TileSize_Y { get; set; } = 0;
        public NpcEntityTextureLineSave[] Lines { get; set; } = Array.Empty<NpcEntityTextureLineSave>();

        public NpcEntityTextureSave()
        {

        }

        public NpcEntityTextureSave(NpcEntityTexture texture)
        {
            this.File = texture.Path;
            this.Action = texture.Action;
            this.Duration = texture.AnimationDurationMs;
            this.TileSize_X = texture.TileSize.X;
            this.TileSize_Y = texture.TileSize.Y;

            this.Lines = new NpcEntityTextureLineSave[texture.Lines.Length];

            for (int i = 0; i < texture.Lines.Length; ++i)
            {
                this.Lines[i] = new NpcEntityTextureLineSave(texture.Lines[i]);
            }
        }
    }

    public class NpcEntityTextureLineSave
    {
        public int LineIndex { get; set; } = 0;
        public Direction Direction { get; set; } = Direction.None;
        public int TexturesCount { get; set; } = 0;

        public NpcEntityTextureLineSave()
        {

        }

        public NpcEntityTextureLineSave(NpcEntityTextureLine line)
        {
            this.LineIndex = line.LineIndex;
            this.Direction = line.Direction;
            this.TexturesCount = line.TexturesCount;
        }
    }

    public class NpcPathStepSave
    {
        public int Index { get; set; } = 0;
        public PathAction Action { get; set; } = PathAction.Idle;
        public string Str_Action { get; set; } = string.Empty;
        public int? TargetGridIndex_X { get; set; } = null;
        public int? TargetGridIndex_Y { get; set; } = null;
        public Direction? TargetDirection { get; set; } = null;
        public string Str_TargetDirection { get; set; } = string.Empty;
        public long? WaitTimeMs { get; set; } = null;
        public int? TargetStepIndex { get; set; } = null;

        public NpcPathStepSave()
        {

        }

        public NpcPathStepSave(NpcPathStep step)
        {
            this.Index = step.Index;
            this.Action = step.Action;
            this.Str_Action = step.Action.ToString();
            this.TargetDirection = step.TargetDirection;
            this.Str_TargetDirection = step.TargetDirection.ToString() ?? string.Empty;

            if (step.TargetGridIndex != null)
            {
                this.TargetGridIndex_X = step.TargetGridIndex.Value.X;
                this.TargetGridIndex_Y = step.TargetGridIndex.Value.Y;
            }

            this.WaitTimeMs = step.WaitTimeMs;
            this.TargetStepIndex = step.TargetStepIndex;
        }
    }
}
