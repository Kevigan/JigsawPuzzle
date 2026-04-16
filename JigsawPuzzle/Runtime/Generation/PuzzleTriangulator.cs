using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    public static class PuzzleTriangulator
    {
        public static List<int> Triangulate(IReadOnlyList<Vector2> polygon)
        {
            List<int> triangles = new List<int>();

            if (polygon == null || polygon.Count < 3)
                return triangles;

            List<int> indices = new List<int>(polygon.Count);
            for (int i = 0; i < polygon.Count; i++)
                indices.Add(i);

            bool isClockwise = IsClockwise(polygon);

            int guard = 0;
            while (indices.Count > 3 && guard < 10000)
            {
                bool earFound = false;

                for (int i = 0; i < indices.Count; i++)
                {
                    int prevIndex = indices[(i - 1 + indices.Count) % indices.Count];
                    int currentIndex = indices[i];
                    int nextIndex = indices[(i + 1) % indices.Count];

                    Vector2 a = polygon[prevIndex];
                    Vector2 b = polygon[currentIndex];
                    Vector2 c = polygon[nextIndex];

                    if (!IsConvex(a, b, c, isClockwise))
                        continue;

                    if (ContainsAnyPointInsideTriangle(polygon, indices, prevIndex, currentIndex, nextIndex, a, b, c))
                        continue;

                    if (isClockwise)
                    {
                        triangles.Add(prevIndex);
                        triangles.Add(currentIndex);
                        triangles.Add(nextIndex);
                    }
                    else
                    {
                        triangles.Add(prevIndex);
                        triangles.Add(nextIndex);
                        triangles.Add(currentIndex);
                    }

                    indices.RemoveAt(i);
                    earFound = true;
                    break;
                }

                if (!earFound)
                {
                    Debug.LogWarning("PuzzleTriangulator: Failed to find an ear. Polygon may be self-intersecting or contain duplicate points.");
                    return triangles;
                }

                guard++;
            }

            if (indices.Count == 3)
            {
                if (isClockwise)
                {
                    triangles.Add(indices[0]);
                    triangles.Add(indices[1]);
                    triangles.Add(indices[2]);
                }
                else
                {
                    triangles.Add(indices[0]);
                    triangles.Add(indices[2]);
                    triangles.Add(indices[1]);
                }
            }

            return triangles;
        }

        private static bool ContainsAnyPointInsideTriangle(
            IReadOnlyList<Vector2> polygon,
            List<int> indices,
            int aIndex,
            int bIndex,
            int cIndex,
            Vector2 a,
            Vector2 b,
            Vector2 c)
        {
            for (int i = 0; i < indices.Count; i++)
            {
                int testIndex = indices[i];

                if (testIndex == aIndex || testIndex == bIndex || testIndex == cIndex)
                    continue;

                if (PointInTriangle(polygon[testIndex], a, b, c))
                    return true;
            }

            return false;
        }

        private static bool IsConvex(Vector2 a, Vector2 b, Vector2 c, bool isClockwise)
        {
            float cross = Cross(b - a, c - b);
            return isClockwise ? cross < -0.00001f : cross > 0.00001f;
        }

        private static bool PointInTriangle(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float d1 = Sign(p, a, b);
            float d2 = Sign(p, b, c);
            float d3 = Sign(p, c, a);

            bool hasNeg = (d1 < 0f) || (d2 < 0f) || (d3 < 0f);
            bool hasPos = (d1 > 0f) || (d2 > 0f) || (d3 > 0f);

            return !(hasNeg && hasPos);
        }

        private static float Sign(Vector2 p1, Vector2 p2, Vector2 p3)
        {
            return (p1.x - p3.x) * (p2.y - p3.y) - (p2.x - p3.x) * (p1.y - p3.y);
        }

        private static float Cross(Vector2 a, Vector2 b)
        {
            return a.x * b.y - a.y * b.x;
        }

        private static bool IsClockwise(IReadOnlyList<Vector2> polygon)
        {
            return SignedArea(polygon) < 0f;
        }

        private static float SignedArea(IReadOnlyList<Vector2> polygon)
        {
            float area = 0f;

            for (int i = 0; i < polygon.Count; i++)
            {
                Vector2 a = polygon[i];
                Vector2 b = polygon[(i + 1) % polygon.Count];
                area += (a.x * b.y) - (b.x * a.y);
            }

            return area * 0.5f;
        }
    }
}