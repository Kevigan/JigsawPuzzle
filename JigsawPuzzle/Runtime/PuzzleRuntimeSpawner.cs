using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    public class PuzzleRuntimeSpawner : MonoBehaviour
    {
        [Header("Puzzle Data")]
        [SerializeField] private PuzzleData _puzzleData;

        [Header("Presentation")]
        [SerializeField] private PuzzleCameraController _cameraController;

        [Header("Rendering")]
        [SerializeField] private Material _material;
        [SerializeField] private bool _doubleSided = false;

        [Header("Sizing")]
        [SerializeField] private float _totalPuzzleWidth = 6f;

        [Header("Generation")]
        [SerializeField] private int _edgeResolution = 20;
        [SerializeField] private bool _spawnOnStart = true;

        [Header("Scatter")]
        [SerializeField] private bool _scatterPieces = true;
        [SerializeField] private bool _useAutoScatter = true;
        [SerializeField] private float _autoScatterPadding = 2.5f;
        [SerializeField] private bool _avoidSolvedArea = true;
        [SerializeField] private Vector2 _scatterAreaMin = new Vector2(-4f, -3f);
        [SerializeField] private Vector2 _scatterAreaMax = new Vector2(4f, 3f);

        [Header("Border")]
        [SerializeField] private bool _showBorder = true;
        [SerializeField] private float _borderWidth = 0.06f;
        [SerializeField] private float _borderZOffset = 0.02f;
        [SerializeField] private Material _borderMaterial;
        [SerializeField] private Color _borderColor = Color.red;

        [Header("Selection Outline")]
        [SerializeField] private float _selectionOutlineWidth = 0.035f;
        [SerializeField] private float _selectionOutlineZOffset = -0.02f;
        [SerializeField] private Color _selectionOutlineColor = Color.yellow;
        [SerializeField] private Material _selectionOutlineMaterial;

        private readonly List<GameObject> _spawnedPieces = new();
        private readonly Dictionary<int, PuzzlePiece> _piecesById = new();

        private GameObject _borderObject;

        private Bounds _solvedBounds;
        private Bounds _presentationBounds;

        public IReadOnlyList<GameObject> SpawnedPieces => _spawnedPieces;
        public float PieceWidth { get; private set; }
        public float PieceHeight { get; private set; }
        public Bounds SolvedBounds => _solvedBounds;

        private void Start()
        {
            if (_spawnOnStart)
                SpawnPuzzle();
        }

        [ContextMenu("Spawn Puzzle")]
        public void SpawnPuzzle()
        {
            Clear();

            if (_puzzleData == null)
            {
                Debug.LogWarning("PuzzleRuntimeSpawner: No PuzzleData assigned.");
                return;
            }

            if (_puzzleData.SourceTexture == null)
            {
                Debug.LogWarning("PuzzleRuntimeSpawner: PuzzleData has no source texture.");
                return;
            }

            if (_material == null)
            {
                Debug.LogWarning("PuzzleRuntimeSpawner: No material assigned.");
                return;
            }

            int rows = _puzzleData.Rows;
            int columns = _puzzleData.Columns;

            if (rows <= 0 || columns <= 0)
            {
                Debug.LogWarning("PuzzleRuntimeSpawner: PuzzleData has invalid rows/columns.");
                return;
            }

            float imageAspect = (float)_puzzleData.SourceTexture.width / _puzzleData.SourceTexture.height;
            float totalPuzzleHeight = _totalPuzzleWidth / imageAspect;

            float pieceWidth = _totalPuzzleWidth / columns;
            float pieceHeight = totalPuzzleHeight / rows;

            PieceWidth = pieceWidth;
            PieceHeight = pieceHeight;

            _solvedBounds = new Bounds(
                new Vector3(_totalPuzzleWidth * 0.5f, totalPuzzleHeight * 0.5f, 0f),
                new Vector3(_totalPuzzleWidth, totalPuzzleHeight, 0.1f));

            _presentationBounds = _solvedBounds;

            if (_showBorder)
                CreateBorder(_totalPuzzleWidth, totalPuzzleHeight);

            for (int i = 0; i < _puzzleData.Pieces.Count; i++)
            {
                PuzzlePieceData piece = _puzzleData.Pieces[i];

                if (piece == null)
                    continue;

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

                GameObject pieceObject = CreatePieceObject(
                    piece,
                    mesh,
                    pieceWidth,
                    pieceHeight);

                _spawnedPieces.Add(pieceObject);

                PuzzlePiece puzzlePiece = pieceObject.GetComponent<PuzzlePiece>();
                if (puzzlePiece != null)
                    _piecesById[puzzlePiece.Id] = puzzlePiece;

                if (pieceObject.transform.parent != null)
                    _presentationBounds.Encapsulate(pieceObject.transform.parent.localPosition);
                else
                    _presentationBounds.Encapsulate(pieceObject.transform.localPosition);
            }

            _presentationBounds.Expand(new Vector3(PieceWidth * 2f, PieceHeight * 2f, 0.1f));

            if (_cameraController != null)
                _cameraController.FramePuzzle();
        }

        [ContextMenu("Clear Puzzle")]
        public void Clear()
        {
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                DestroyImmediate(transform.GetChild(i).gameObject);
            }

            _spawnedPieces.Clear();
            _piecesById.Clear();
            _borderObject = null;
            _solvedBounds = new Bounds(Vector3.zero, Vector3.zero);
            _presentationBounds = new Bounds(Vector3.zero, Vector3.zero);
        }

        public PuzzlePiece GetPieceById(int id)
        {
            _piecesById.TryGetValue(id, out PuzzlePiece piece);
            return piece;
        }

        public Bounds GetPresentationBounds()
        {
            return _presentationBounds.size == Vector3.zero
                ? _solvedBounds
                : _presentationBounds;
        }

        private GameObject CreatePieceObject(
            PuzzlePieceData piece,
            Mesh mesh,
            float pieceWidth,
            float pieceHeight)
        {
            Vector3 solvedLocalPosition = GetSolvedLocalPosition(piece, pieceWidth, pieceHeight);
            Vector3 spawnLocalPosition = _scatterPieces
                ? GetRandomScatterPosition()
                : solvedLocalPosition;

            GameObject groupObject = new GameObject($"Group_{piece.Id}");
            groupObject.transform.SetParent(transform, false);
            groupObject.transform.localPosition = spawnLocalPosition;

            PuzzlePieceGroup group = groupObject.AddComponent<PuzzlePieceGroup>();

            GameObject go = new GameObject($"Piece_{piece.Id}");
            go.transform.SetParent(groupObject.transform, false);
            go.transform.localPosition = Vector3.zero;
            go.layer = LayerMask.NameToLayer("PuzzlePiece");

            MeshFilter meshFilter = go.AddComponent<MeshFilter>();
            MeshRenderer meshRenderer = go.AddComponent<MeshRenderer>();
            meshFilter.sharedMesh = mesh;

            MeshCollider collider = go.AddComponent<MeshCollider>();
            collider.sharedMesh = mesh;
            collider.convex = true;

            Material materialInstance = new Material(_material);
            materialInstance.mainTexture = _puzzleData.SourceTexture;
            meshRenderer.sharedMaterial = materialInstance;

            PuzzlePiece puzzlePiece = go.AddComponent<PuzzlePiece>();
            puzzlePiece.Initialize(piece, solvedLocalPosition);

            PuzzlePieceSelectionOutline outline = go.AddComponent<PuzzlePieceSelectionOutline>();
            outline.Configure(
                _selectionOutlineWidth,
                _selectionOutlineZOffset,
                _selectionOutlineColor,
                _selectionOutlineMaterial);

            group.AddPiece(puzzlePiece);

            return go;
        }

        private Vector3 GetSolvedLocalPosition(PuzzlePieceData piece, float pieceWidth, float pieceHeight)
        {
            return new Vector3(
                piece.GridPosition.x * pieceWidth + pieceWidth * 0.5f,
                piece.GridPosition.y * pieceHeight + pieceHeight * 0.5f,
                0f);
        }

        private Vector3 GetRandomScatterPosition()
        {
            if (!_useAutoScatter)
            {
                float manualX = Random.Range(_scatterAreaMin.x, _scatterAreaMax.x);
                float manualY = Random.Range(_scatterAreaMin.y, _scatterAreaMax.y);
                return new Vector3(manualX, manualY, 0f);
            }

            Bounds scatterBounds = _solvedBounds;
            scatterBounds.Expand(new Vector3(_autoScatterPadding * 2f, _autoScatterPadding * 2f, 0f));

            const int maxAttempts = 50;

            for (int i = 0; i < maxAttempts; i++)
            {
                float x = Random.Range(scatterBounds.min.x, scatterBounds.max.x);
                float y = Random.Range(scatterBounds.min.y, scatterBounds.max.y);
                Vector3 candidate = new Vector3(x, y, 0f);

                if (!_avoidSolvedArea)
                    return candidate;

                if (!IsInsideSolvedArea(candidate))
                    return candidate;
            }

            float fallbackX = Random.Range(scatterBounds.min.x, scatterBounds.max.x);
            float fallbackY = Random.Range(scatterBounds.min.y, scatterBounds.max.y);
            return new Vector3(fallbackX, fallbackY, 0f);
        }

        private bool IsInsideSolvedArea(Vector3 localPosition)
        {
            float marginX = PieceWidth * 0.5f;
            float marginY = PieceHeight * 0.5f;

            return localPosition.x > (_solvedBounds.min.x - marginX) &&
                   localPosition.x < (_solvedBounds.max.x + marginX) &&
                   localPosition.y > (_solvedBounds.min.y - marginY) &&
                   localPosition.y < (_solvedBounds.max.y + marginY);
        }

        private void CreateBorder(float totalWidth, float totalHeight)
        {
            _borderObject = new GameObject("PuzzleBorder");
            _borderObject.transform.SetParent(transform, false);
            _borderObject.transform.localPosition = Vector3.zero;

            LineRenderer lineRenderer = _borderObject.AddComponent<LineRenderer>();
            lineRenderer.useWorldSpace = false;
            lineRenderer.loop = true;
            lineRenderer.positionCount = 4;
            lineRenderer.startWidth = _borderWidth;
            lineRenderer.endWidth = _borderWidth;
            lineRenderer.alignment = LineAlignment.TransformZ;
            lineRenderer.numCornerVertices = 2;
            lineRenderer.numCapVertices = 2;

            Material lineMaterial = _borderMaterial != null
                ? _borderMaterial
                : new Material(Shader.Find("Sprites/Default"));

            lineRenderer.sharedMaterial = lineMaterial;
            lineRenderer.startColor = _borderColor;
            lineRenderer.endColor = _borderColor;

            float z = _borderZOffset;

            Vector3 bottomLeft = new Vector3(0f, 0f, z);
            Vector3 topLeft = new Vector3(0f, totalHeight, z);
            Vector3 topRight = new Vector3(totalWidth, totalHeight, z);
            Vector3 bottomRight = new Vector3(totalWidth, 0f, z);

            lineRenderer.SetPosition(0, bottomLeft);
            lineRenderer.SetPosition(1, topLeft);
            lineRenderer.SetPosition(2, topRight);
            lineRenderer.SetPosition(3, bottomRight);
        }

        public bool IsPuzzleComplete()
        {
            if (_spawnedPieces.Count == 0)
            {
                //Debug.Log("Completion failed: no spawned pieces.");
                return false;
            }

            for (int i = 0; i < _spawnedPieces.Count; i++)
            {
                if (_spawnedPieces[i] == null)
                {
                    //Debug.Log($"Completion failed: spawned piece at index {i} is null.");
                    return false;
                }

                PuzzlePiece piece = _spawnedPieces[i].GetComponent<PuzzlePiece>();

                if (piece == null)
                {
                    //Debug.Log($"Completion failed: spawned piece at index {i} is missing PuzzlePiece.");
                    return false;
                }

                if (piece.Group == null)
                {
                    //Debug.Log($"Completion failed: piece {piece.Id} has no group.");
                    return false;
                }

                Vector3 actualPosition =
                    piece.Group.transform.localPosition +
                    piece.transform.localPosition;

                float distance = Vector2.Distance(
                    new Vector2(actualPosition.x, actualPosition.y),
                    new Vector2(piece.SolvedLocalPosition.x, piece.SolvedLocalPosition.y));

                if (distance > 0.01f)
                {
                    //Debug.Log(
                        //$"Completion failed: piece {piece.Id} is off solved position by {distance:F6}. " +
                        //$"Actual: {actualPosition}, Solved: {piece.SolvedLocalPosition}");
                    return false;
                }
            }

            //Debug.Log("Completion success: all pieces are in solved positions.");
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.matrix = transform.localToWorldMatrix;

            if (_solvedBounds.size != Vector3.zero)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(_solvedBounds.center, _solvedBounds.size);
            }

            if (_presentationBounds.size != Vector3.zero)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireCube(_presentationBounds.center, _presentationBounds.size);
            }
        }
    }
}