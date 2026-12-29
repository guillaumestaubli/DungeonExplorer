using GameLib.Files.SaveFiles;
using SFML.Graphics;
using SFML.System;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameLib.Entities
{
    public class NpcPathStep
    {
        private int _index;
        private PathAction _action;

        private Vector2i? _targetGridIndex = null;
        private Direction? _targetDirection = null;
        private float? _waitTimeMs = null;

        public int Index { get { return _index; } }
        public PathAction Action { get { return _action; } }

        public Vector2i? TargetGridIndex { get { return _targetGridIndex; } set { _targetGridIndex = value; } }
        public Direction? TargetDirection { get { return _targetDirection; } set { _targetDirection = value; } }
        public float? WaitTimeMs { get { return _waitTimeMs; } set { _waitTimeMs = value; } }

        public NpcPathStep(int index, PathAction action)
        {
            _index = index;
            _action = action;
        }

        public NpcPathStep(NpcPathStepSave save)
        {
            _index = save.Index;
            _action = save.Action;

            if (save.TargetGridIndex_X != null && save.TargetGridIndex_Y != null)
                _targetGridIndex = new((int)save.TargetGridIndex_X, (int)save.TargetGridIndex_Y);
            else
                _targetGridIndex = null;

            _targetDirection = save.TargetDirection;
            _waitTimeMs = save.WaitTimeMs;
        }
    }

}
