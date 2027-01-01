using GameLib.Entities;
using SFML.Graphics;
using SFML.System;
using SFML.Window;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLib
{
    public static class GameLibConfig
    {
        public static class Global
        {
            public const bool FlushLogsOnStartup = true;
            public const string Ext_WorldBaseFile = "world";

            private static bool _isInPlayMode = true;
            public static bool IsInPlayMode { get { return _isInPlayMode; } set { _isInPlayMode = value; } }
            public static bool IsInEditMode { get { return !_isInPlayMode; } set { _isInPlayMode = !value; } }
        }

        public static class Textures
        {
            public const string Path_Img_TextureNotFound = @"DefaultRessources\texture_not_found.png";
            public const int PlayerAnimationBaseDuration = 1750; // 1000 ms => 1 sec

            public static Color Color_RectBounds { get; set; } = Color.Green;
            public static Color Color_PixelPerfectBounds { get; set; } = Color.Magenta;
            public static Color Color_WallHitbox { get; set; } = Color.Yellow;
        }

        public static class Fonts
        {
            private const string Path_Font_Arial = @"DefaultRessources\arial.ttf";
            private const string Path_Font_CalibriLight = @"DefaultRessources\calibri_light.ttf";
            private const string Path_Font_Consola = @"DefaultRessources\consolas.ttf";

            public static readonly Font Arial;
            public static readonly Font CalibriLight;
            public static readonly Font Consola;

            static Fonts()
            {
                Arial = new Font(Path_Font_Arial);
                CalibriLight = new Font(Path_Font_CalibriLight);
                Consola = new Font(Path_Font_Consola);
            }
        }

        public static class Controls
        {
            public const Keyboard.Key KeyMoveNorth = Keyboard.Key.W;
            public const Keyboard.Key KeyMoveSouth = Keyboard.Key.S;
            public const Keyboard.Key KeyMoveWest = Keyboard.Key.A;
            public const Keyboard.Key KeyMoveEast = Keyboard.Key.D;

            public const Keyboard.Key KeyMoveSprint = Keyboard.Key.LShift;

            public const Keyboard.Key KeyAttack = Keyboard.Key.Space;

            public const float MoveOffsetPerFrame = 2.0f; // [px/frame]
            public const float SprintRatio = 1.75f;

            public static Vector2f GetMoveVector(Direction dir)
            {
                Vector2f move = new(0.0f, 0.0f);

                switch (dir)
                {
                    case Direction.North:
                        move.Y = -1.0f * MoveOffsetPerFrame;
                        break;
                    case Direction.South:
                        move.Y = MoveOffsetPerFrame;
                        break;
                    case Direction.West:
                        move.X = -1.0f * MoveOffsetPerFrame;
                        break;
                    case Direction.East:
                        move.X = MoveOffsetPerFrame;
                        break;
                }

                return move;
            }
        }

        public static class Collisions
        {
            public const int WallCollisionsCheckRadius = 1;
        }

        public static class DisplaySettings
        {
            public static bool ShowTileBorder { get; set; } = false;
            public static bool ShowTileIndex { get; set; } = true;
            public static bool ShowTileType { get; set; } = false;
            public static bool ShowTileTexture { get; set; } = true;
            public static bool ShowWallHitbox { get; set; } = true;

            public static bool ShowProps { get; set; } = true;
            public static bool ShowPropsRectangleHitbox { get; set; } = true;
            public static bool ShowPropsPixelPerfectHitbox { get; set; } = true;

            public static bool ShowEntities { get; set; } = true;
            public static bool ShowEntitiesRectangleHitbox { get; set; } = true;
            public static bool ShowEntitiesPixelPerfectHitbox { get; set; } = true;
            public static bool ShowEntitiesPaths { get; set; } = false;

            public static bool ShowPlayer { get; set; } = true;
            public static bool ShowPlayerRectangleHitbox { get; set; } = true;
            public static bool ShowPlayerPixelPerfectHitbox { get; set; } = true;
            public static bool ShowPlayerSpawnPoint { get; set; } = false;
        }
    }
}
