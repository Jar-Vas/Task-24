using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;

namespace Task_24.Algorithm
{
    // Shortest path search algorithm. Modified A* //
    internal class ThetaStarAlg
    {
        private static bool IsInside(Vector2 point)
        {
            return float.IsFinite(point.X) &&
                   float.IsFinite(point.Y) &&
                   point.X >= 0 &&
                   point.Y >= 0 &&
                   point.X < Settings.Width * Settings.cellSize &&
                   point.Y < Settings.Height * Settings.cellSize;
        }

        public static List<Vector2> ThetaStar(Vector2 start, Vector2 end)
        {
            List<Vector2> noPath = new List<Vector2>();

            int width = Settings.area.Arr.GetLength(0);
            int height = Settings.area.Arr.GetLength(1);
            float cellSize = Settings.cellSize;

            // Проверяем координаты до обращения к массиву.

            if (cellSize <= 0 || !IsInside(start) || !IsInside(end))
                return noPath;

            // Если уже находимся в цели, двигаться не нужно.
            if (start == end)
                return noPath;

            // Если цель видна напрямую, промежуточные точки не нужны.
            if (Settings.area.CanGoStraight(start, end))
                return new List<Vector2> { end };

            var startCell = (
                x: (int)(start.X / cellSize),
                y: (int)(start.Y / cellSize)
            );

            var endCell = (
                x: (int)(end.X / cellSize),
                y: (int)(end.Y / cellSize)
            );

            // В этой упрощённой версии на клетку приходится один узел.
            if (startCell == endCell)
                return noPath;

            // Для стартовой и конечной клеток используем точные координаты.
            // Для остальных клеток — их центры.
            Vector2 Position((int x, int y) cell)
            {
                if (cell == startCell)
                    return start;

                if (cell == endCell)
                    return end;

                return new Vector2(
                    (cell.x + 0.5f) * cellSize,
                    (cell.y + 0.5f) * cellSize
                );
            }

            // Клетки, ожидающие проверки. Приоритет — значение f = g + h.
            var open = new PriorityQueue<(int x, int y), float>();

            // Лучшее известное расстояние от старта до клетки.
            var g = new Dictionary<(int x, int y), float>();

            // Предыдущая точка маршрута для каждой клетки.
            var parent = new Dictionary<(int x, int y), (int x, int y)>();

            // Уже обработанные клетки.
            var closed = new HashSet<(int x, int y)>();

            g[startCell] = 0f;
            parent[startCell] = startCell;

            open.Enqueue(startCell, Vector2.Distance(start, end));

            while (open.Count > 0)
            {
                var current = open.Dequeue();

                // В очереди могут остаться старые записи той же клетки.
                if (closed.Contains(current))
                    continue;

                if (current == endCell)
                {
                    List<Vector2> path = new List<Vector2>();

                    var cell = endCell;

                    while (cell != startCell)
                    {
                        path.Add(Position(cell));
                        cell = parent[cell];
                    }

                    path.Reverse();
                    return path;
                }

                closed.Add(current);

                // Рассматриваем восемь соседних клеток.
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (dx == 0 && dy == 0)
                            continue;

                        var next = (x: current.x + dx, y: current.y + dy);

                        if (next.x < 0 || next.x >= width ||
                            next.y < 0 || next.y >= height)
                        {
                            continue;
                        }

                        if (closed.Contains(next))
                            continue;

                        Vector2 currentPos = Position(current);
                        Vector2 nextPos = Position(next);

                        // Сначала убеждаемся, что сосед доступен из current.
                        if (!Settings.area.CanGoStraight(currentPos, nextPos))
                            continue;

                        var previous = parent[current];
                        Vector2 previousPos = Position(previous);

                        (int x, int y) candidateParent;
                        float candidateG;

                        // Главная идея Theta*: пробуем соединить соседа
                        // сразу с родителем текущей клетки.
                        if (Settings.area.CanGoStraight(previousPos, nextPos))
                        {
                            candidateParent = previous;

                            candidateG = g[previous] +
                                         Vector2.Distance(previousPos, nextPos);
                        }
                        else
                        {
                            candidateParent = current;

                            candidateG = g[current] +
                                         Vector2.Distance(currentPos, nextPos);
                        }

                        if (g.TryGetValue(next, out float oldG) &&
                            candidateG >= oldG)
                        {
                            continue;
                        }

                        g[next] = candidateG;
                        parent[next] = candidateParent;

                        float h = Vector2.Distance(nextPos, end);
                        float f = candidateG + h;

                        open.Enqueue(next, f);
                    }
                }
            }

            // Очередь закончилась, а цель не найдена.
            return noPath;
        }
    }
}
