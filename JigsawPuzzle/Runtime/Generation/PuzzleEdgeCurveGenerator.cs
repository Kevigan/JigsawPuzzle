using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    public static class PuzzleEdgeCurveGenerator
    {
        private static readonly Vector2[] ReferenceProfile =
        {
            new Vector2(0.00f, 0.00f),
            new Vector2(0.05f, 0.00f),
            new Vector2(0.10f, 0.01f),
            new Vector2(0.15f, 0.04f),
            new Vector2(0.20f, 0.10f),
            new Vector2(0.24f, 0.18f),
            new Vector2(0.27f, 0.30f),
            new Vector2(0.29f, 0.45f),
            new Vector2(0.28f, 0.60f),
            new Vector2(0.26f, 0.72f),
            new Vector2(0.28f, 0.82f),
            new Vector2(0.33f, 0.90f),
            new Vector2(0.40f, 0.96f),
            new Vector2(0.46f, 0.99f),
            new Vector2(0.50f, 1.00f),
            new Vector2(0.54f, 0.99f),
            new Vector2(0.60f, 0.96f),
            new Vector2(0.67f, 0.90f),
            new Vector2(0.72f, 0.82f),
            new Vector2(0.74f, 0.72f),
            new Vector2(0.72f, 0.60f),
            new Vector2(0.71f, 0.45f),
            new Vector2(0.73f, 0.30f),
            new Vector2(0.76f, 0.18f),
            new Vector2(0.80f, 0.10f),
            new Vector2(0.85f, 0.04f),
            new Vector2(0.90f, 0.01f),
            new Vector2(0.95f, 0.00f),
            new Vector2(1.00f, 0.00f),
        };

        public static List<Vector2> GenerateEdge(
            PuzzleEdgeData edge,
            Vector2 start,
            Vector2 end,
            Vector2 outwardNormal,
            int resolution = 0)
        {
            List<Vector2> points = new List<Vector2>();

            if (edge == null)
                return points;

            if (edge.IsFlat)
            {
                points.Add(start);
                points.Add(end);
                return points;
            }

            Vector2 dir = (end - start).normalized;
            Vector2 normal = outwardNormal.normalized;
            float length = Vector2.Distance(start, end);
            float sign = edge.Type == PuzzleEdgeType.Tab ? 1f : -1f;

            float shapeWidth = Mathf.Clamp(edge.Width, 0.22f, 0.75f) * length;
            float shapeDepth = Mathf.Clamp(edge.Depth, 0.08f, 0.30f) * length;

            float centerDist = length * 0.5f;
            float halfWidth = shapeWidth * 0.5f;

            float leftX = Mathf.Clamp(centerDist - halfWidth, 0f, length);
            float rightX = Mathf.Clamp(centerDist + halfWidth, 0f, length);

            Vector2 left = start + dir * leftX;
            Vector2 right = start + dir * rightX;

            points.Add(start);

            if (Vector2.Distance(start, left) > 0.0001f)
                points.Add(left);

            // Apply profile
            for (int i = 0; i < ReferenceProfile.Length; i++)
            {
                Vector2 p = ReferenceProfile[i];

                float along = Mathf.Lerp(leftX, rightX, p.x);
                float outward = p.y * shapeDepth * sign;

                Vector2 worldPoint =
                    start +
                    dir * along +
                    normal * outward;

                AddPoint(points, worldPoint);
            }

            if (Vector2.Distance(points[points.Count - 1], end) > 0.0001f)
                points.Add(end);

            return points;
        }

        private static void AddPoint(List<Vector2> points, Vector2 point)
        {
            if (points.Count == 0 || Vector2.Distance(points[points.Count - 1], point) > 0.0001f)
                points.Add(point);
        }
    }
}