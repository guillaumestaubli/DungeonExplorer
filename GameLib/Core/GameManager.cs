using GameLib.Entities;
using GameLib.World;
using GameLib.World.Props;
using GameLib.World.Tiles;
using SFML.Graphics;
using SFML.System;
using SFML.Window;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

using static GameLib.GameLibConfig;

namespace GameLib.Core
{
    public static class GameManager
    {
        /// <summary>
        /// Update the frame to be rendered based on the current level datas and player actions
        /// </summary>
        /// <param name="elapsedMs"></param>
        public static void GenerateFrame(long elapsedMs)
        {
            Level level = World.World.CurrentLevel;

            // Update the NPCs
            for (int i = 0; i < level.NpcEntities.Count; ++i)
            {
                NpcEntity npc = level.NpcEntities[i];

                if (GameLibConfig.Global.IsInPlayMode)
                    npc = NpcPathManager.ProcessPath(npc, elapsedMs);

                npc.UpdateDrawables(elapsedMs);

                level.NpcEntities[i] = npc;
            }

            World.World.UpdateLevel(level);

            if (GameLibConfig.Global.IsInPlayMode)
            {
                ProcessPlayerMovements();
                ProcessPlayerActions();
            }

            World.World.Player.UpdateDrawables(elapsedMs);
        }

        /// <summary>
        /// Handle the player movements based on the keyboard inputs
        /// </summary>
        internal static void ProcessPlayerMovements()
        {
            bool northPressed = Keyboard.IsKeyPressed(Controls.KeyMoveNorth);
            bool southPressed = Keyboard.IsKeyPressed(Controls.KeyMoveSouth);
            bool westPressed = Keyboard.IsKeyPressed(Controls.KeyMoveWest);
            bool eastPressed = Keyboard.IsKeyPressed(Controls.KeyMoveEast);

            bool sprintPressed = Keyboard.IsKeyPressed(Controls.KeyMoveSprint);

            if (!northPressed && !southPressed && !westPressed && !eastPressed)
            {
                if (World.World.Player.Action != Entities.Action.Idle)
                    World.World.Player.SetAction(Entities.Action.Idle);

                return;
            }

            float delta = Controls.MoveOffsetPerFrame;

            if (sprintPressed)
                delta *= Controls.SprintRatio;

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

            World.World.Player.Move(offset, direction);

            if (sprintPressed)
                World.World.Player.SetAction(Entities.Action.Run);
            else
                World.World.Player.SetAction(Entities.Action.Walk);
        }

        /// <summary>
        /// Handle the player actions based on the keyboard inputs
        /// </summary>
        internal static void ProcessPlayerActions()
        {
            bool attackPressed = Keyboard.IsKeyPressed(Controls.KeyAttack);

            if (attackPressed)
                ProcessAttackAction();
        }

        internal static void ProcessAttackAction()
        {
            //World.World.Player.TriggerAction_Attack();
            Level level = World.World.CurrentLevel;
            Player player = World.World.Player;

            Vector2f playerCenter = player.RenderPosition;
            playerCenter += new Vector2f()
            {
                X = player.RenderSize.X / 2.0f,
                Y = player.RenderSize.Y / 2.0f
            };

            foreach (NpcEntity npc in level.NpcEntities)
            {
                Vector2f npcCenter = npc.RenderPosition;
                npcCenter += new Vector2f()
                {
                    X = npc.RenderSize.X / 2.0f,
                    Y = npc.RenderSize.Y / 2.0f
                };

                Vector2f delta = npcCenter - playerCenter;

                float length = delta.Length;

                if(length < level.TileRenderSize.X)
                {
                    // => hit npc

                }

                Debug.WriteLine($"> length : {length}");
            }
        }


        #region DISPLAY_FRAME

        public static void DisplayFrame(ref RenderWindow renderTarget, FloatRect viewBounds)
        {
            Level level = World.World.CurrentLevel;

            renderTarget.Clear(new SFML.Graphics.Color(100, 100, 100));

            DrawGround(ref renderTarget, viewBounds, level);
            DrawProps(ref renderTarget, viewBounds, level);
            DrawNpcEntities(ref renderTarget, viewBounds, level);
            DrawPlayer(ref renderTarget, viewBounds, World.World.Player);

            renderTarget.Display();
        }

        internal static void DrawGround(ref RenderWindow renderTarget, FloatRect viewBounds, Level level)
        {
            for (int x = 0; x < level.GridSize.X; ++x)
            {
                for (int y = 0; y < level.GridSize.Y; ++y)
                {
                    Tile tile = level.Tiles[x, y];

                    FloatRect? intersection = tile.GlobalBounds.FindIntersection(viewBounds);

                    if (intersection == null)
                        continue;

                    if (DisplaySettings.ShowTileTexture)
                        renderTarget.Draw(tile.D_Background, tile.BackgroundRenderStates);

                    if (DisplaySettings.ShowTileBorder)
                        renderTarget.Draw(tile.D_Border);

                    if (DisplaySettings.ShowWallHitbox && (tile.Type == TileType.Wall || tile.Type == TileType.Door))
                        renderTarget.Draw(tile.D_Hitbox);

                    if (DisplaySettings.ShowTileIndex)
                        renderTarget.Draw(tile.D_GridIndex);

                    if (DisplaySettings.ShowTileType)
                        renderTarget.Draw(tile.D_TileType);
                }
            }
        }

        internal static void DrawProps(ref RenderWindow renderTarget, FloatRect viewBounds, Level level)
        {
            foreach (Prop prop in level.Props)
            {
                FloatRect? intersection = prop.GlobalBounds.FindIntersection(viewBounds);

                if (intersection == null)
                    continue;

                if (DisplaySettings.ShowProps)
                    renderTarget.Draw(prop.D_Prop, prop.D_Prop_RenderStates);

                if (DisplaySettings.ShowPropsRectangleHitbox)
                    renderTarget.Draw(prop.D_RectBorders);

                if (DisplaySettings.ShowPropsPixelPerfectHitbox)
                    renderTarget.Draw(prop.D_PixelPerfectBorders);
            }
        }

        internal static void DrawNpcEntities(ref RenderWindow renderTarget, FloatRect viewBounds, Level level)
        {
            foreach (NpcEntity npc in level.NpcEntities)
            {
                FloatRect? intersection = npc.GlobalBounds.FindIntersection(viewBounds);

                if (intersection == null)
                    continue;

                if (DisplaySettings.ShowEntities)
                    renderTarget.Draw(npc.D_NpcEntity, npc.D_NpcEntity_RenderStates);

                if (DisplaySettings.ShowEntitiesRectangleHitbox)
                    renderTarget.Draw(npc.D_RectBounds);

                if (DisplaySettings.ShowEntitiesPixelPerfectHitbox)
                    renderTarget.Draw(npc.D_PixelPerfectBounds);
            }
        }

        internal static void DrawPlayer(ref RenderWindow renderTarget, FloatRect viewBounds, Player player)
        {
            FloatRect? intersection = player.GlobalBounds.FindIntersection(viewBounds);

            if (intersection == null)
                return;

            if (DisplaySettings.ShowPlayer)
                renderTarget.Draw(player.D_Player, player.D_Player_RenderStates);

            if (DisplaySettings.ShowPlayerRectangleHitbox)
                renderTarget.Draw(player.D_RectBounds);

            if (DisplaySettings.ShowPlayerPixelPerfectHitbox)
                renderTarget.Draw(player.D_PixelPerfectBounds);
        }

        #endregion

        #region UTILS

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


        #endregion
    }
}
