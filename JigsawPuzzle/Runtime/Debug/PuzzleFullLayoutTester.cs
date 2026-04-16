using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    public class PuzzleFullLayoutTester : MonoBehaviour
    {
        [Header("Layout")]
        [SerializeField] private int _rows = 3;
        [SerializeField] private int _columns = 4;
        [SerializeField] private int _seed = 123;

        [Header("Piece Size")]
        [SerializeField] private float _pieceWidth = 1f;
        [SerializeField] private float _pieceHeight = 1f;

        [Header("Preview")]
        [SerializeField] private int _edgeResolution = 20;
        [SerializeField] private bool _regenerateInOnValidate = true;
        [SerializeField] private bool _drawPieceIds = true;

        private List<PuzzlePieceData> _pieces;
        private readonly List<List<Vector2>> _outlines = new();

        [ContextMenu("Generate Full Layout Preview")]
        public void GeneratePreview()
        {
            _pieces = PuzzleLayoutGenerator.Generate(_rows, _columns, _seed);
            _outlines.Clear();

            if (_pieces == null)
                return;

            for (int i = 0; i < _pieces.Count; i++)
            {
                PuzzlePieceData piece = _pieces[i];

                List<Vector2> outline = PuzzlePieceOutlineGenerator.GeneratePieceOutline(
                    _pieceWidth,
                    _pieceHeight,
                    piece.TopEdge,
                    piece.RightEdge,
                    piece.BottomEdge,
                    piece.LeftEdge,
                    _edgeResolution);

                _outlines.Add(outline);
            }
        }

        private void OnValidate()
        {
            if (_regenerateInOnValidate)
                GeneratePreview();
        }

        private void OnDrawGizmos()
        {
            if (_pieces == null || _pieces.Count == 0 || _outlines.Count != _pieces.Count)
                GeneratePreview();

            if (_pieces == null || _pieces.Count == 0 || _outlines.Count != _pieces.Count)
                return;

            Gizmos.color = Color.green;

            for (int i = 0; i < _pieces.Count; i++)
            {
                PuzzlePieceData piece = _pieces[i];
                List<Vector2> outline = _outlines[i];

                Vector3 pieceOrigin = transform.position + new Vector3(
                    piece.GridPosition.x * _pieceWidth,
                    piece.GridPosition.y * _pieceHeight,
                    0f);

                for (int p = 0; p < outline.Count; p++)
                {
                    Vector3 a = pieceOrigin + new Vector3(outline[p].x, outline[p].y, 0f);
                    Vector3 b = pieceOrigin + new Vector3(outline[(p + 1) % outline.Count].x, outline[(p + 1) % outline.Count].y, 0f);

                    Gizmos.DrawLine(a, b);
                }

#if UNITY_EDITOR
                if (_drawPieceIds)
                {
                    Vector3 labelPos = pieceOrigin + new Vector3(_pieceWidth * 0.5f, _pieceHeight * 0.5f, 0f);
                    UnityEditor.Handles.Label(labelPos, $"ID {piece.Id}\n({piece.GridPosition.x},{piece.GridPosition.y})");
                }
#endif
            }
        }
    }
}