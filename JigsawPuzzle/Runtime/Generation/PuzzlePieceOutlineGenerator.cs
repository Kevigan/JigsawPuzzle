using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    public static class PuzzlePieceOutlineGenerator
    {
        public static List<Vector2> GeneratePieceOutline(
            float pieceWidth,
            float pieceHeight,
            PuzzleEdgeData topEdge,
            PuzzleEdgeData rightEdge,
            PuzzleEdgeData bottomEdge,
            PuzzleEdgeData leftEdge,
            int edgeResolution = 10)
        {
            Vector2 topLeft = new Vector2(0f, pieceHeight);
            Vector2 topRight = new Vector2(pieceWidth, pieceHeight);
            Vector2 bottomRight = new Vector2(pieceWidth, 0f);
            Vector2 bottomLeft = new Vector2(0f, 0f);

            List<Vector2> outline = new List<Vector2>();

            // Top: left -> right, outward = up
            AppendEdge(
                outline,
                PuzzleEdgeCurveGenerator.GenerateEdge(
                    topEdge,
                    topLeft,
                    topRight,
                    Vector2.up,
                    edgeResolution));

            // Right: top -> bottom, outward = right
            AppendEdge(
                outline,
                PuzzleEdgeCurveGenerator.GenerateEdge(
                    rightEdge,
                    topRight,
                    bottomRight,
                    Vector2.right,
                    edgeResolution));

            // Bottom: right -> left, outward = down
            AppendEdge(
                outline,
                PuzzleEdgeCurveGenerator.GenerateEdge(
                    bottomEdge,
                    bottomRight,
                    bottomLeft,
                    Vector2.down,
                    edgeResolution));

            // Left: bottom -> top, outward = left
            AppendEdge(
                outline,
                PuzzleEdgeCurveGenerator.GenerateEdge(
                    leftEdge,
                    bottomLeft,
                    topLeft,
                    Vector2.left,
                    edgeResolution));

            RemoveDuplicateClosingPoint(outline);

            // Keep polygon clockwise for mesh generation
            if (!IsClockwise(outline))
                outline.Reverse();

            return outline;
        }

        private static void AppendEdge(List<Vector2> outline, List<Vector2> edgePoints)
        {
            if (edgePoints == null || edgePoints.Count == 0)
                return;

            for (int i = 0; i < edgePoints.Count; i++)
            {
                Vector2 point = edgePoints[i];

                if (outline.Count == 0 || Vector2.Distance(outline[outline.Count - 1], point) > 0.0001f)
                    outline.Add(point);
            }
        }

        private static void RemoveDuplicateClosingPoint(List<Vector2> outline)
        {
            if (outline == null || outline.Count < 2)
                return;

            if (Vector2.Distance(outline[0], outline[outline.Count - 1]) <= 0.0001f)
                outline.RemoveAt(outline.Count - 1);
        }

        private static bool IsClockwise(List<Vector2> points)
        {
            return SignedArea(points) < 0f;
        }

        private static float SignedArea(List<Vector2> points)
        {
            if (points == null || points.Count < 3)
                return 0f;

            float area = 0f;

            for (int i = 0; i < points.Count; i++)
            {
                Vector2 a = points[i];
                Vector2 b = points[(i + 1) % points.Count];
                area += (a.x * b.y) - (b.x * a.y);
            }

            return area * 0.5f;
        }
    }
}