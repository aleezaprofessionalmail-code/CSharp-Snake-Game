
using System.Collections.Generic;
using System.Drawing;

namespace SnakeGAME1
{
    public class Snake
    {
        public List<Point> Body { get; private set; }
        public Point Direction { get; set; }

        public Snake(int startSize)
        {
            Body = new List<Point>();
            for (int i = 0; i < startSize; i++)
                Body.Add(new Point(5 - i, 5)); // start horizontal
            Direction = new Point(1, 0); // right
        }

        public void Move()
        {
            for (int i = Body.Count - 1; i > 0; i--)
                Body[i] = Body[i - 1];

            Body[0] = new Point(Body[0].X + Direction.X, Body[0].Y + Direction.Y);
        }

        public void Grow()
        {
            Body.Add(Body[Body.Count - 1]); // duplicate last segment
        }
    }
}

