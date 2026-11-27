using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Task_24.Algorithm
{
    internal class WallRepulsion
    {
        public static Vector2 GetWallRepulsion(Unit unit)
        {
            Vector2 repulsion = new Vector2(0, 0);

            if (unit.Coord.X < unit.UnitSize) { repulsion.X += unit.Speed * Settings.dt; }
            if (unit.Coord.X > Settings.cellSize * Settings.Width - unit.UnitSize) { repulsion.X -= unit.Speed * Settings.dt; }
            if (unit.Coord.Y < unit.UnitSize) { repulsion.Y += unit.Speed * Settings.dt; }
            if (unit.Coord.Y > Settings.cellSize * Settings.Height - unit.UnitSize) { repulsion.Y -= unit.Speed * Settings.dt; }

            float radius = unit.UnitSize;
            float cellSize = Settings.cellSize;

            if (radius <= 0 || cellSize <= 0)
                return repulsion;

            // Клетки, которые могут находиться в пределах радиуса юнита.
            // Дополнительная клетка нужна, чтобы проверить границы по краям.
            int minX = (int)MathF.Floor((unit.Coord.X - radius) / cellSize) - 1;
            int maxX = (int)MathF.Floor((unit.Coord.X + radius) / cellSize);
            int minY = (int)MathF.Floor((unit.Coord.Y - radius) / cellSize) - 1;
            int maxY = (int)MathF.Floor((unit.Coord.Y + radius) / cellSize);

            minX = Math.Max(minX, 0);
            minY = Math.Max(minY, 0);
            maxX = Math.Min(maxX, Settings.Width - 1);
            maxY = Math.Min(maxY, Settings.Height - 1);

            // Добавляет отталкивание от одного отрезка стены.
            void AddWall(Vector2 start, Vector2 end)
            {
                Vector2 segment = end - start;

                // Ищем ближайшую к юниту точку на отрезке.
                float t = Vector2.Dot(unit.Coord - start, segment)
                          / segment.LengthSquared();

                t = Math.Clamp(t, 0f, 1f);

                Vector2 closest = start + segment * t;
                Vector2 delta = unit.Coord - closest;
                float distance = delta.Length();

                if (distance >= radius)
                    return;

                // Когда центр точно на стене, направление неоднозначно.
                // Этот случай нужно будет обработать отдельно.
                if (distance < 0.001f)
                    return;

                Vector2 direction = delta / distance;
                float overlap = radius - distance;

                repulsion += direction * overlap;
            }

            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    float height = Settings.area.Arr[x, y].zFactor;

                    // Граница с клеткой справа.
                    if (x + 1 < Settings.Width)
                    {
                        float rightHeight = Settings.area.Arr[x + 1, y].zFactor;

                        if (Math.Abs(height - rightHeight) > 0.7f)
                        {
                            float wallX = (x + 1) * cellSize;
                            float wallTop = y * cellSize;

                            AddWall(
                                new Vector2(wallX, wallTop),
                                new Vector2(wallX, wallTop + cellSize)
                            );
                        }
                    }

                    // Граница с клеткой снизу.
                    if (y + 1 < Settings.Height)
                    {
                        float bottomHeight = Settings.area.Arr[x, y + 1].zFactor;

                        if (Math.Abs(height - bottomHeight) > 0.7f)
                        {
                            float wallY = (y + 1) * cellSize;
                            float wallLeft = x * cellSize;

                            AddWall(
                                new Vector2(wallLeft, wallY),
                                new Vector2(wallLeft + cellSize, wallY)
                            );
                        }
                    }
                }
            }

            return repulsion * Settings.repulsiveForce;
        }
    }
}
