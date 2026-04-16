using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    public class PuzzleLayoutTester : MonoBehaviour
    {
        [SerializeField] private int _rows = 3;
        [SerializeField] private int _columns = 4;
        [SerializeField] private int _seed = 123;
        [SerializeField] private int _debugPieceIndex = 0;
        [SerializeField] private int _curveResolution = 20;
        [SerializeField] private float _drawScale = 2f;

        private List<PuzzlePieceData> _debugPieces;

        [ContextMenu("Generate Test Layout")]
        private void GenerateTestLayout()
        {
            _debugPieces = PuzzleLayoutGenerator.Generate(_rows, _columns, _seed);

            foreach (var piece in _debugPieces)
            {
                Debug.Log(
                    $"Piece {piece.Id} ({piece.GridPosition.x},{piece.GridPosition.y}) | " +
                    $"T:{FormatEdge(piece.TopEdge)} " +
                    $"R:{FormatEdge(piece.RightEdge)} " +
                    $"B:{FormatEdge(piece.BottomEdge)} " +
                    $"L:{FormatEdge(piece.LeftEdge)}");
            }
        }

        private void OnValidate()
        {
            _debugPieces = PuzzleLayoutGenerator.Generate(_rows, _columns, _seed);
        }

        private string FormatEdge(PuzzleEdgeData edge)
        {
            if (edge == null)
                return "NULL";

            return $"{edge.Type}[w:{edge.Width:F2}, d:{edge.Depth:F2}, s:{edge.Seed}]";
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(transform.position, 0.1f);

            if (_debugPieces == null || _debugPieces.Count == 0)
                return;

            int index = Mathf.Clamp(_debugPieceIndex, 0, _debugPieces.Count - 1);
            PuzzlePieceData piece = _debugPieces[index];

            Vector3 origin = transform.position;

            Vector2 topLeft = new Vector2(0f, 1f) * _drawScale;
            Vector2 topRight = new Vector2(1f, 1f) * _drawScale;
            Vector2 bottomRight = new Vector2(1f, 0f) * _drawScale;
            Vector2 bottomLeft = new Vector2(0f, 0f) * _drawScale;

            Gizmos.color = Color.green;

            DrawEdge(piece.TopEdge, topLeft, topRight, Vector2.up, origin);
            DrawEdge(piece.RightEdge, topRight, bottomRight, Vector2.right, origin);
            DrawEdge(piece.BottomEdge, bottomRight, bottomLeft, Vector2.down, origin);
            DrawEdge(piece.LeftEdge, bottomLeft, topLeft, Vector2.left, origin);
        }

        private void DrawEdge(PuzzleEdgeData edge, Vector2 start, Vector2 end, Vector2 outwardNormal, Vector3 origin)
        {
            List<Vector2> points = PuzzleEdgeCurveGenerator.GenerateEdge(
                edge,
                start,
                end,
                outwardNormal,
                _curveResolution);

            for (int i = 0; i < points.Count - 1; i++)
            {
                Vector3 a = origin + new Vector3(points[i].x, points[i].y, 0f);
                Vector3 b = origin + new Vector3(points[i + 1].x, points[i + 1].y, 0f);
                Gizmos.DrawLine(a, b);
            }
        }
    }
}