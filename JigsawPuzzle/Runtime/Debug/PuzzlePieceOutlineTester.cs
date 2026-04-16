using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    public class PuzzlePieceOutlineTester : MonoBehaviour
    {
        [Header("Piece Size")]
        [SerializeField] private float _pieceWidth = 1f;
        [SerializeField] private float _pieceHeight = 1f;

        [Header("Edges")]
        [SerializeField] private PuzzleEdgeData _topEdge;
        [SerializeField] private PuzzleEdgeData _rightEdge;
        [SerializeField] private PuzzleEdgeData _bottomEdge;
        [SerializeField] private PuzzleEdgeData _leftEdge;

        [Header("Preview")]
        [SerializeField] private int _edgeResolution = 10;
        [SerializeField] private bool _drawOutline = true;
        [SerializeField] private bool _drawPointNumbers = false;

        private List<Vector2> _outline;

        [ContextMenu("Generate Outline")]
        public void GenerateOutline()
        {
            _outline = PuzzlePieceOutlineGenerator.GeneratePieceOutline(
                _pieceWidth,
                _pieceHeight,
                _topEdge,
                _rightEdge,
                _bottomEdge,
                _leftEdge,
                _edgeResolution);
        }

        private void OnDrawGizmos()
        {
            if (!_drawOutline)
                return;

            if (_outline == null || _outline.Count < 2)
            {
                _outline = PuzzlePieceOutlineGenerator.GeneratePieceOutline(
                    _pieceWidth,
                    _pieceHeight,
                    _topEdge,
                    _rightEdge,
                    _bottomEdge,
                    _leftEdge,
                    _edgeResolution);
            }

            if (_outline == null || _outline.Count < 2)
                return;

            Gizmos.color = Color.green;

            for (int i = 0; i < _outline.Count; i++)
            {
                Vector3 a = transform.TransformPoint(_outline[i]);
                Vector3 b = transform.TransformPoint(_outline[(i + 1) % _outline.Count]);

                Gizmos.DrawLine(a, b);
                Gizmos.DrawSphere(a, 0.015f);
            }

#if UNITY_EDITOR
            if (_drawPointNumbers)
            {
                for (int i = 0; i < _outline.Count; i++)
                {
                    Vector3 p = transform.TransformPoint(_outline[i]);
                    UnityEditor.Handles.Label(p + Vector3.up * 0.03f, i.ToString());
                }
            }
#endif
        }
    }
}