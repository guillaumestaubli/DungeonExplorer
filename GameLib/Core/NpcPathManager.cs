using GameLib.Entities;
using SFML.System;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLib.Core
{
    internal static class NpcPathManager
    {
        internal static NpcEntity ProcessPath(NpcEntity npc, long elapsedMs)
        {
            if (npc.PathSteps.Count == 0)
            {
                npc.SetAction(Entities.Action.Idle);
                return npc;
            }

            if (npc.CurrentPathStep >= npc.PathSteps.Count)
            {
                npc.SetAction(Entities.Action.Idle);
                return npc;
            }

            NpcPathStep step = npc.PathSteps[npc.CurrentPathStep];

            switch (step.Action)
            {
                case PathAction.Wait:
                    {
                        npc = ProcessWaitAction(npc, step, elapsedMs);
                        break;
                    }
                case PathAction.Rotate:
                    {
                        npc = ProcessRotateAction(npc, step, elapsedMs);
                        break;
                    }
                case PathAction.Walk:
                case PathAction.Run:
                    {
                        npc = ProcessMoveAction(npc, step, elapsedMs);
                        break;
                    }
                case PathAction.GoTo:
                    {
                        npc = ProcessGotoAction(npc, step, elapsedMs);
                        break;
                    }
            }

            return npc;
        }

        private static NpcEntity ProcessWaitAction(NpcEntity npc, NpcPathStep step, long elapsedMs)
        {
            npc.CurrentWaitTimeMs += elapsedMs;

            if (npc.CurrentWaitTimeMs >= (step.WaitTimeMs ?? 0))
            {
                npc.CurrentWaitTimeMs = 0;
                ++npc.CurrentPathStep;
            }

            npc.SetAction(Entities.Action.Idle);

            return npc;
        }

        private static NpcEntity ProcessRotateAction(NpcEntity npc, NpcPathStep step, long elapsedMs)
        {
            if (!step.TargetDirection.HasValue)
            {
                ++npc.CurrentPathStep;
                return npc;
            }

            npc.SetDirection(step.TargetDirection.Value);

            ++npc.CurrentPathStep;

            npc.SetAction(Entities.Action.Idle);

            return npc;
        }

        private static NpcEntity ProcessMoveAction(NpcEntity npc, NpcPathStep step, long elapsedMs)
        {
            if (!step.TargetGridIndex.HasValue)
            {
                ++npc.CurrentPathStep;
                return npc;
            }

            Vector2f offset = GameLibConfig.Controls.GetMoveVector(npc.Direction);

            if (step.Action == PathAction.Run)
                offset *= GameLibConfig.Controls.SprintRatio;

            npc.Move(offset);

            Vector2i gridIndex = World.World.ConvertWorldCoordsToGridIndex(npc.RenderPosition);

            if (gridIndex == GetTargetGridIndex(step, npc))
            {
                Vector2f targetPos = World.World.ConvertGridIndexToWorldCoords(step.TargetGridIndex.Value);
                npc.SetRenderPosition(targetPos);
                ++npc.CurrentPathStep;
            }

            switch (step.Action)
            {
                case PathAction.Walk:
                    npc.SetAction(Entities.Action.Walk);
                    break;
                case PathAction.Run:
                    npc.SetAction(Entities.Action.Run);
                    break;
                default:
                    npc.SetAction(Entities.Action.Idle);
                    break;
            }

            return npc;
        }

        private static Vector2i GetTargetGridIndex(NpcPathStep step, NpcEntity npc)
        {
            if (!step.TargetGridIndex.HasValue)
                return new(0, 0);

            Vector2i target = step.TargetGridIndex.Value;

            // avoid "jumping" into the tile when moving to the West or North
            switch (npc.Direction)
            {
                case Direction.West:
                    target.X -= 1;
                    break;
                case Direction.North:
                    target.Y -= 1;
                    break;
            }

            return target;
        }

        private static NpcEntity ProcessGotoAction(NpcEntity npc, NpcPathStep step, long elapsedMs)
        {
            if (!step.TargetStepIndex.HasValue)
            {
                ++npc.CurrentPathStep;
                return npc;
            }

            npc.CurrentPathStep = step.TargetStepIndex.Value;

            return npc;
        }
    }
}
