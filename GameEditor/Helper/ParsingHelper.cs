using SFML.System;
using System;
using System.Collections.Generic;
using System.Text;

namespace GameEditor.Helper
{
    public static class ParsingHelper
    {
        /// <summary>
        /// Format : 0.0;0.0
        /// </summary>
        /// <param name="input"></param>
        /// <param name="vec2f"></param>
        /// <returns></returns>
        public static bool TryParse(string input, out Vector2f vec2f)
        {
            vec2f = new(0.0f, 0.0f);

            string[] inputs = input.Split(';');

            float x = 0, y = 0;

            if (float.TryParse(inputs[0], out x))
                vec2f.X = x;
            else
                return false;

            if (float.TryParse(inputs[1], out y))
                vec2f.Y = y;
            else
                return false;

            return true;
        }

        public static bool TryParse(string input, out Vector2i vec2i)
        {
            vec2i = new(0, 0);

            string[] inputs = input.Split(";");

            int x = 0, y = 0;

            if (int.TryParse(inputs[0], out x))
                vec2i.X = x;
            else
                return false;

            if (int.TryParse(inputs[1], out y))
                vec2i.Y = y;
            else
                return false;

            return true;
        }
    }
}
