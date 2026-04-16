using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    public class PuzzleFullMeshTester : MonoBehaviour
    {
        [Header("Puzzle")]
        [SerializeField] private int _targetPieceCount = 24;
        [SerializeField] private int _seed = 123;

        [Header("Piece Shape")]
        [SerializeField, Range(0.20f, 0.75f)] private float _edgeWidth = 0.38f;
        [SerializeField, Range(0.08f, 0.35f)] private float _edgeDepth = 0.24f;
        [SerializeField, Range(-0.25f, 0.25f)] private float _edgeOffset = 0f;

        [Header("Sizing")]
        [SerializeField] private float _totalPuzzleWidth = 6f;

        [Header("Rendering")]
        [SerializeField] private Material _material;
        [SerializeField] private Texture2D _texture;
        [SerializeField] private bool _doubleSided = false;

        [Header("Preview")]
        [SerializeField] private int _edgeResolution = 20;
        [SerializeField] private bool _regenerateOnValidate = true;
        [SerializeField] private bool _logChosenGrid = true;

        private readonly List<GameObject> _spawned = new();

        [ContextMenu("Generate Full Puzzle Mesh")]
        public void Generate()
        {
            Clear();

            if (_material == null)
            {
                Debug.LogWarning("PuzzleFullMeshTester: No material assigned.");
                return;
            }

            if (_texture == null)
            {
                Debug.LogWarning("PuzzleFullMeshTester: No texture assigned.");
                return;
            }

            if (_targetPieceCount <= 0)
            {
                Debug.LogWarning("PuzzleFullMeshTester: Target Piece Count must be greater than zero.");
                return;
            }

            float imageAspect = (float)_texture.width / _texture.height;

            GetBestGrid(_targetPieceCount, imageAspect, out int rows, out int columns);

            float totalPuzzleHeight = _totalPuzzleWidth / imageAspect;
            float pieceWidth = _totalPuzzleWidth / columns;
            float pieceHeight = totalPuzzleHeight / rows;

            if (_logChosenGrid)
            {
                Debug.Log(
                    $"PuzzleFullMeshTester: Using grid {rows} x {columns} = {rows * columns} pieces " +
                    $"for target {_targetPieceCount}. Piece size: {pieceWidth:F3} x {pieceHeight:F3}");
            }

            List<PuzzlePieceData> pieces = PuzzleLayoutGenerator.Generate(
                rows,
                columns,
                _seed,
                _edgeWidth,
                _edgeDepth);

            foreach (PuzzlePieceData piece in pieces)
            {
                List<Vector2> outline = PuzzlePieceOutlineGenerator.GeneratePieceOutline(
                    pieceWidth,
                    pieceHeight,
                    piece.TopEdge,
                    piece.RightEdge,
                    piece.BottomEdge,
                    piece.LeftEdge,
                    _edgeResolution);

                Mesh mesh = PuzzleMeshGenerator.GenerateMesh(
                    outline,
                    piece.GridPosition,
                    rows,
                    columns,
                    pieceWidth,
                    pieceHeight,
                    _doubleSided);

                GameObject go = new GameObject($"Piece_{piece.Id}");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = new Vector3(
                    piece.GridPosition.x * pieceWidth + pieceWidth * 0.5f,
                    piece.GridPosition.y * pieceHeight + pieceHeight * 0.5f,
                    0f);

                MeshFilter meshFilter = go.AddComponent<MeshFilter>();
                MeshRenderer meshRenderer = go.AddComponent<MeshRenderer>();

                meshFilter.sharedMesh = mesh;

                Material materialInstance = new Material(_material);
                materialInstance.mainTexture = _texture;
                meshRenderer.sharedMaterial = materialInstance;

                _spawned.Add(go);
            }
        }

        private void OnValidate()
        {
            if (_regenerateOnValidate && gameObject.scene.IsValid())
                Generate();
        }

        private void Clear()
        {
            for (int i = _spawned.Count - 1; i >= 0; i--)
            {
                if (_spawned[i] != null)
                    DestroyImmediate(_spawned[i]);
            }

            _spawned.Clear();
        }

        private static void GetBestGrid(int targetPieceCount, float imageAspect, out int bestRows, out int bestColumns)
        {
            bestRows = 1;
            bestColumns = targetPieceCount;

            float bestScore = float.MaxValue;

            int maxRowsToCheck = Mathf.Max(1, targetPieceCount);

            for (int rows = 1; rows <= maxRowsToCheck; rows++)
            {
                int columns = Mathf.Max(1, Mathf.RoundToInt((float)targetPieceCount / rows));
                int actualPieceCount = rows * columns;

                float pieceAspect = imageAspect * ((float)rows / columns);
                float squareError = Mathf.Abs(1f - pieceAspect);
                float pieceCountError = Mathf.Abs(actualPieceCount - targetPieceCount);

                float score = squareError * 10f + pieceCountError;

                if (score < bestScore)
                {
                    bestScore = score;
                    bestRows = rows;
                    bestColumns = columns;
                }
            }
        }
    }
}