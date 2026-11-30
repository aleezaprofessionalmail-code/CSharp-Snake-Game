using System;
using System.Drawing;

namespace SnakeGAME1
{
    public class Food
    {
        public Point Position { get; private set; }
        private Random rand = new Random();

        public void Generate(int maxCellsX, int maxCellsY, int wallLeft = 0, int wallTop = 0, int wallRight = 0, int wallBottom = 0, int cellSize = 20)
        {
            // Minimum cell positions (after walls)
            int xMin = (int)Math.Ceiling((double)wallLeft / cellSize);
            int yMin = (int)Math.Ceiling((double)wallTop / cellSize);

            // Maximum cell positions (before walls)
            int xMax = (int)Math.Floor((double)(maxCellsX * cellSize - wallRight) / cellSize) - 1;
            int yMax = (int)Math.Floor((double)(maxCellsY * cellSize - wallBottom) / cellSize) - 1;

            if (xMax < xMin) xMax = xMin;
            if (yMax < yMin) yMax = yMin;

            Position = new Point(rand.Next(xMin, xMax + 1), rand.Next(yMin, yMax + 1));
        }
    }
}
