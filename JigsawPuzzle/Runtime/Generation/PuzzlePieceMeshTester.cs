using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class PuzzlePieceMeshTester : MonoBehaviour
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
        [SerializeField] private int _edgeResolution = 20;
        [SerializeField] private bool _regenerateOnValidate = true;

        private MeshFilter _meshFilter;

        private void Awake()
        {
            _meshFilter = GetComponent<MeshFilter>();
            GenerateMesh();
        }

        [ContextMenu("Generate Mesh")]
        public void GenerateMesh()
        {
            if (_meshFilter == null)
                _meshFilter = GetComponent<MeshFilter>();

            List<Vector2> outline = PuzzlePieceOutlineGenerator.GeneratePieceOutline(
                _pieceWidth,
                _pieceHeight,
                _topEdge,
                _rightEdge,
                _bottomEdge,
                _leftEdge,
                _edgeResolution);

            Mesh mesh = PuzzleMeshGenerator.GenerateMesh(
                outline,
                Vector2Int.zero,
                1,
                1,
                _pieceWidth,
                _pieceHeight,
                true);
            _meshFilter.sharedMesh = mesh;
        }

        private void OnValidate()
        {
            if (!_regenerateOnValidate)
                return;

            if (!gameObject.scene.IsValid())
                return;

            GenerateMesh();
        }
    }
}