using GameLib.Files.SaveFiles;
using GameLib.Ressources;
using GameLib.Ressources.Textures;
using SFML.Graphics;
using SFML.System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Timers;
using static GameLib.GameLibConfig;

namespace GameLib.Entities
{
    public class NpcEntity
    {
        private Guid _id;
        private NpcEntityType _type;
        private Direction _direction;
        private Action _action;

        private Vector2f _spawnRenderPosition;
        private Vector2f _renderPosition;
        private Vector2f _renderSize;

        private List<NpcPathStep> _pathSteps;
        private int _currentPathStep = 0;
        private long _currentWaitTimeMs = 0;

        private Dictionary<Action, NpcEntityTexture> _textures;
        private Vector2f[] _pixelPerfectBorderPoints = [];

        private Timer _texTimer;
        private double _texTimerInterval = 200; // [ms]
        private int _texCurrentIndex = 0;

        private VertexArray _vaNpcEntity;
        private RenderStates _vaNpcEntityRenderStates;
        private VertexArray _vaRectBounds;
        private VertexArray _vaPixelPerfectBounds;

        #region GET_SET

        public Guid ID { get { return _id; } }
        public NpcEntityType Type { get { return _type; } }
        public Direction Direction { get { return _direction; } }
        public Action Action { get { return _action; } }
        public Vector2f SpawnRenderPosition { get { return _spawnRenderPosition; } }
        public Vector2f RenderPosition { get { return _renderPosition; } }
        public Vector2f RenderSize { get { return _renderSize; } }
        public List<NpcPathStep> PathSteps { get { return _pathSteps; } set { _pathSteps = value; } }
        public int CurrentPathStep { get { return _currentPathStep; } set { _currentPathStep = value; } }
        public long CurrentWaitTimeMs { get { return _currentWaitTimeMs; } set { _currentWaitTimeMs = value; } }
        public FloatRect GlobalBounds { get { return new(_renderPosition, _renderSize); } }
        public Vector2f CenterPosition { get { return _renderPosition + new Vector2f(_renderSize.X / 2.0f, RenderSize.Y / 2.0f); } }
        public Dictionary<Action, NpcEntityTexture> Textures { get { return _textures; } }
        public Vector2f[] PixelPerfectBorderPoints { get { return _pixelPerfectBorderPoints; } }

        public VertexArray D_NpcEntity { get { return _vaNpcEntity; } }
        public RenderStates D_NpcEntity_RenderStates { get { return _vaNpcEntityRenderStates; } }
        public VertexArray D_RectBounds { get { return _vaRectBounds; } }
        public VertexArray D_PixelPerfectBounds { get { return _vaPixelPerfectBounds; } }

        #endregion

        public NpcEntity()
        {
            _id = Guid.NewGuid();
            _type = NpcEntityType.None;
            _direction = Direction.None;
            _action = Action.None;

            _spawnRenderPosition = new(0.0f, 0.0f);
            _renderPosition = new(0.0f, 0.0f);
            _renderSize = new(0.0f, 0.0f);

            _pathSteps = [];

            _textures = [];

            foreach (Entities.Action action in Enum.GetValues<Entities.Action>())
            {
                _textures.Add(action, RessourcesManager.NpcEntityTextureNotFound);
            }

            _texTimer = new(_texTimerInterval);

            _vaNpcEntity = GenerateVertexArrayEntity();
            _vaNpcEntityRenderStates = new(RessourcesManager.PlayerTextureNotFound.Texture);
            _vaRectBounds = GenerateVertexArrayRectBounds();
            _vaPixelPerfectBounds = GenerateVertexArrayRectBounds();
        }

        public NpcEntity(Vector2f position, Vector2f size, NpcEntityType type, Dictionary<Action, NpcEntityTexture> textures)
        {
            _id = Guid.NewGuid();
            _type = type;
            _direction = Direction.South;
            _action = Action.Idle;

            _spawnRenderPosition = position;
            _renderPosition = position;
            _renderSize = size;

            _pathSteps = [];

            _textures = textures;

            _texTimer = new(_texTimerInterval);
            _texTimer.Elapsed += OnTexTimerElapsed;
            _texTimer.AutoReset = true;
            _texTimer.Enabled = true;

            InitializeTexTimer();

            _vaNpcEntity = GenerateVertexArrayEntity();

            NpcEntityTexture texture;

            if (_textures.ContainsKey(_action))
                texture = _textures[_action];
            else
            {
                NpcEntityTextureLine line = new(0, Direction.None, 1);
                texture = new(GameLibConfig.Textures.Path_Img_TextureNotFound, Action.None, [line], 1000);
            }

            _vaNpcEntityRenderStates = new(texture.Texture);

            _vaRectBounds = GenerateVertexArrayRectBounds();
            _vaPixelPerfectBounds = GenerateVertexArrayPixelPerfectBounds();
        }

        internal NpcEntity(NpcEntitySave save)
        {
            _id = new Guid(save.Id);
            _type = save.Type;
            _direction = Direction.South;
            _action = Entities.Action.Idle;

            _spawnRenderPosition = new(save.RenderPosition_X, save.RenderPosition_Y);
            _renderPosition = _spawnRenderPosition;
            _renderSize = new(save.RenderSize_X, save.RenderSize_Y);

            _textures = [];

            foreach (KeyValuePair<Entities.Action, string> item in save.Textures)
            {
                Entities.Action action = item.Key;
                NpcEntityTexture npcTex = RessourcesManager.GetNpcEntityTexture(item.Value);

                _textures.Add(action, npcTex);
            }

            _pathSteps = [];

            foreach (NpcPathStepSave stepSave in save.PathSteps)
            {
                _pathSteps.Add(new(stepSave));
            }

            _texTimer = new(_texTimerInterval);
            _texTimer.Elapsed += OnTexTimerElapsed;
            _texTimer.AutoReset = true;
            _texTimer.Enabled = true;

            InitializeTexTimer();

            _vaNpcEntity = GenerateVertexArrayEntity();

            NpcEntityTexture texture;

            if (_textures.ContainsKey(_action))
                texture = _textures[_action];
            else
                texture = RessourcesManager.NpcEntityTextureNotFound;

            _vaNpcEntityRenderStates = new(texture.Texture);

            _vaRectBounds = GenerateVertexArrayRectBounds();
            _vaPixelPerfectBounds = GenerateVertexArrayPixelPerfectBounds();
        }

        /// <summary>
        /// Initialize the timer to update the animation based on the current texture used to draw the player
        /// </summary>
        private void InitializeTexTimer()
        {
            if (!_textures.ContainsKey(_action))
            {
                _texTimer = new(100);
                _texTimer.Elapsed += OnTexTimerElapsed;
                _texTimer.AutoReset = true;
                _texTimer.Enabled = true;

                return;
            }

            NpcEntityTexture texture = _textures[_action];

            NpcEntityTextureLine line = texture.Lines.First(x => x.Direction == _direction);

            _texTimer.Stop();
            _texTimer.Dispose();

            _texTimer = new(texture.AnimationDurationMs / line.TexturesCount);
            _texTimer.Elapsed += OnTexTimerElapsed;
            _texTimer.AutoReset = true;
            _texTimer.Enabled = true;

        }

        /// <summary>
        /// Triggered each time the interval is reached. Update the _texCurrentIndex used to draw the correct texture part for the animation
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnTexTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            ++_texCurrentIndex;

            if (!_textures.ContainsKey(_action))
                return;

            int texCount = _textures[_action].Lines.First(x => x.Direction == _direction).TexturesCount;

            if (_texCurrentIndex >= texCount)
                _texCurrentIndex = 0;
        }

        /// <summary>
        /// Update the drawables of the player
        /// </summary>
        /// <param name="elapsedMs"></param>
        internal void UpdateDrawables(long elapsedMs)
        {
            if (!_textures.ContainsKey(_action))
                return;

            Vector2f[] localPoints = _textures[_action].GetPixelPerfectBorderPoints(_direction, _texCurrentIndex);
            _pixelPerfectBorderPoints = PixelPerfectBorderHelper.GetGlobalPointsPixelPerfectBorder(localPoints, _renderPosition);

            _vaNpcEntityRenderStates = new(_textures[_action].Texture);
            _vaNpcEntity = GenerateVertexArrayEntity();
            _vaRectBounds = GenerateVertexArrayRectBounds();
            _vaPixelPerfectBounds = GenerateVertexArrayPixelPerfectBounds();
        }

        /// <summary>
        /// Generate the VertexArray representing the Player
        /// </summary>
        /// <returns></returns>
        private VertexArray GenerateVertexArrayEntity()
        {
            if (_textures.Count == 0 || !_textures.ContainsKey(_action))
                return new(PrimitiveType.TriangleStrip, 0);

            VertexArray array = new(PrimitiveType.TriangleStrip, 4);
            Color color = Color.White;

            NpcEntityTexture texture = _textures[_action];

            NpcEntityTextureLine line = texture.Lines.First(x => x.Direction == _direction);

            Vector2f texCoords = new()
            {
                X = _texCurrentIndex * texture.TileSize.X,
                Y = line.LineIndex * texture.TileSize.Y
            };

            array[0] = new()
            {
                Position = _renderPosition + new Vector2f(0.0f, 0.0f),
                Color = color,
                TexCoords = texCoords + new Vector2f(0.0f, 0.0f)
            };

            array[1] = new()
            {
                Position = _renderPosition + new Vector2f(0.0f, _renderSize.Y),
                Color = color,
                TexCoords = texCoords + new Vector2f(0.0f, texture.TileSize.Y)
            };

            array[2] = new()
            {
                Position = _renderPosition + new Vector2f(_renderSize.X, 0.0f),
                Color = color,
                TexCoords = texCoords + new Vector2f(texture.TileSize.X, 0.0f)
            };

            array[3] = new()
            {
                Position = _renderPosition + new Vector2f(_renderSize.X, _renderSize.Y),
                Color = color,
                TexCoords = texCoords + new Vector2f(texture.TileSize.X, texture.TileSize.Y)
            };

            return array;
        }

        /// <summary>
        /// Generate the VertexArray representing the globalBounds of the Player
        /// </summary>
        /// <returns></returns>
        private VertexArray GenerateVertexArrayRectBounds()
        {
            VertexArray array = new(PrimitiveType.LineStrip, 5);

            array[0] = new()
            {
                Position = _renderPosition,
                Color = GameLibConfig.Textures.Color_RectBounds
            };

            array[1] = new()
            {
                Position = _renderPosition + new Vector2f(0.0f, _renderSize.Y),
                Color = GameLibConfig.Textures.Color_RectBounds
            };

            array[2] = new()
            {
                Position = _renderPosition + _renderSize,
                Color = GameLibConfig.Textures.Color_RectBounds
            };

            array[3] = new()
            {
                Position = _renderPosition + new Vector2f(_renderSize.X, 0.0f),
                Color = GameLibConfig.Textures.Color_RectBounds
            };

            array[4] = new()
            {
                Position = _renderPosition,
                Color = GameLibConfig.Textures.Color_RectBounds
            };

            return array;
        }

        /// <summary>
        /// Generate the VertexArray representing the pixel perfect bounds of the Player
        /// </summary>
        /// <returns></returns>
        private VertexArray GenerateVertexArrayPixelPerfectBounds()
        {
            if (_pixelPerfectBorderPoints.Length == 0)
                return new(PrimitiveType.LineStrip, 0);

            // add 1 more vertex to close the linestrip and form a loop
            VertexArray array = new VertexArray(PrimitiveType.LineStrip, (uint)_pixelPerfectBorderPoints.Length + 1);

            // draw each point of the line
            for (uint i = 0; i < _pixelPerfectBorderPoints.Length; ++i)
            {
                Vertex vertex = new()
                {
                    Position = _pixelPerfectBorderPoints[i],
                    Color = GameLibConfig.Textures.Color_PixelPerfectBounds
                };

                array[i] = vertex;
            }

            // draw the first point again to close the linestrip loop
            array[(uint)_pixelPerfectBorderPoints.Length] = new Vertex()
            {
                Position = _pixelPerfectBorderPoints[0],
                Color = GameLibConfig.Textures.Color_PixelPerfectBounds
            };

            return array;
        }

        internal void SetAction(Action action)
        {
            if (_action == action)
                return;

            _action = action;
        }

        internal void SetDirection(Direction dir)
        {
            if (_direction == dir)
                return;

            _direction = dir;
        }

        internal void Move(Vector2f offset)
        {
            if (offset == new Vector2f(0.0f, 0.0f))
                return;

            _renderPosition += offset;
        }

        internal void SetRenderPosition(Vector2f renderPosition)
        {
            if (_renderPosition == renderPosition)
                return;

            _renderPosition = renderPosition;
        }
    }
}
