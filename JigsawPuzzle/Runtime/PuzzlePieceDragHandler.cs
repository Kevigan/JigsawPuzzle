using System;
using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    public class PuzzlePieceDragHandler : MonoBehaviour
    {
        public static event Action<PuzzlePiece> OnPieceSelected;
        public static event Action<PuzzlePieceGroup> OnPiecesMerged;
        public static event Action<PuzzlePiece> OnPiecePlaced;
        public static event Action<int, int> OnProgressChanged;
        public static event Action OnPuzzleCompleted;

        [Header("Settings")]
        [SerializeField] private LayerMask _pieceLayer;
        [SerializeField] private float _dragPlaneZ = 0f;
        [SerializeField] private float _snapDistance = 0.5f;

        [Header("Puzzle")]
        [SerializeField] private PuzzleRuntimeSpawner _spawner;

        private Camera _camera;
        private PuzzlePiece _selectedPiece;
        private PuzzlePieceGroup _selectedGroup;
        private Vector3 _groupGrabOffset;

        private readonly List<PuzzlePiece> _highlightedPieces = new();

        private bool _completionEventRaised;

        private void Awake()
        {
            _camera = Camera.main;
        }

        private void Start()
        {
            RaiseProgressChanged();
            CheckPuzzleCompleted();
        }

        private void Update()
        {
            if (Input.GetMouseButtonDown(0))
                TrySelectPiece();

            if (Input.GetMouseButton(0) && _selectedPiece != null && _selectedGroup != null)
                DragSelectedGroup();

            if (Input.GetMouseButtonUp(0))
                ReleaseSelectedPiece();
        }

        private void TrySelectPiece()
        {
            ClearHighlightedGroup();

            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

            if (!Physics.Raycast(ray, out RaycastHit hit, 100f, _pieceLayer))
                return;

            _selectedPiece = hit.collider.GetComponent<PuzzlePiece>();

            if (_selectedPiece == null)
            {
                _selectedPiece = null;
                _selectedGroup = null;
                return;
            }

            _selectedGroup = _selectedPiece.Group;

            if (_selectedGroup != null)
            {
                PuzzlePiece[] groupPieces = _selectedGroup.GetComponentsInChildren<PuzzlePiece>();

                for (int i = 0; i < groupPieces.Length; i++)
                {
                    if (groupPieces[i] != null && groupPieces[i].IsSolved)
                    {
                        _selectedPiece = null;
                        _selectedGroup = null;
                        return;
                    }
                }
            }

            _selectedGroup = _selectedPiece.Group;

            if (_selectedGroup == null)
            {
                _selectedPiece = null;
                return;
            }

            HighlightGroup(_selectedPiece);

            Vector3 localHitPoint = GetMousePointInParentLocalSpace(transform);
            _groupGrabOffset = _selectedGroup.transform.localPosition - localHitPoint;

            OnPieceSelected?.Invoke(_selectedPiece);
        }

        private void DragSelectedGroup()
        {
            Vector3 localMousePoint = GetMousePointInParentLocalSpace(transform);
            Vector3 targetLocalPosition = localMousePoint + _groupGrabOffset;
            targetLocalPosition.z = 0f;

            _selectedGroup.transform.localPosition = targetLocalPosition;
        }

        private void ReleaseSelectedPiece()
        {
            if (_selectedPiece == null || _selectedGroup == null)
            {
                ClearSelection();
                return;
            }

            bool merged = TrySnapGroupToNeighbors(_selectedGroup);
            bool placed = false;

            // Important:
            // after merging, the selected group may now also be in solved position
            placed = TrySnapGroupToSolved(_selectedGroup);

            if (merged || placed)
                RaiseProgressChanged();

            if (_spawner != null && _spawner.IsPuzzleComplete())
            {
                //Debug.Log("Puzzle complete!");
                RaisePuzzleCompletedOnce();
            }

            ClearSelection();
        }

        private bool TrySnapGroupToNeighbors(PuzzlePieceGroup group)
        {
            PuzzlePiece[] movingPieces = group.GetComponentsInChildren<PuzzlePiece>();

            for (int i = 0; i < movingPieces.Length; i++)
            {
                PuzzlePiece movingPiece = movingPieces[i];
                if (movingPiece == null)
                    continue;

                for (int j = 0; j < _spawner.SpawnedPieces.Count; j++)
                {
                    GameObject obj = _spawner.SpawnedPieces[j];
                    if (obj == null)
                        continue;

                    PuzzlePiece other = obj.GetComponent<PuzzlePiece>();
                    if (other == null || other.Group == null)
                        continue;

                    if (other.Group == group)
                        continue;

                    if (TrySnapPair(movingPiece, other))
                        return true;
                }
            }

            return false;
        }

        private bool TrySnapPair(PuzzlePiece a, PuzzlePiece b)
        {
            Vector2Int dir = b.Data.GridPosition - a.Data.GridPosition;

            Vector3 expectedOffset = Vector3.zero;

            if (dir == Vector2Int.right)
                expectedOffset = new Vector3(1f, 0f, 0f);
            else if (dir == Vector2Int.left)
                expectedOffset = new Vector3(-1f, 0f, 0f);
            else if (dir == Vector2Int.up)
                expectedOffset = new Vector3(0f, 1f, 0f);
            else if (dir == Vector2Int.down)
                expectedOffset = new Vector3(0f, -1f, 0f);
            else
                return false;

            expectedOffset = new Vector3(
                expectedOffset.x * _spawner.PieceWidth,
                expectedOffset.y * _spawner.PieceHeight,
                0f);

            Vector3 aActual = a.Group.transform.localPosition + a.transform.localPosition;
            Vector3 bActual = b.Group.transform.localPosition + b.transform.localPosition;

            Vector3 currentOffset = bActual - aActual;

            float distance = Vector2.Distance(
                new Vector2(currentOffset.x, currentOffset.y),
                new Vector2(expectedOffset.x, expectedOffset.y));

            if (distance > _snapDistance)
                return false;

            Vector3 desiredAWorld = bActual - expectedOffset;
            Vector3 groupDelta = desiredAWorld - aActual;

            a.Group.transform.localPosition += groupDelta;

            MergeGroups(a.Group, b.Group);

            if (_selectedGroup != null)
                OnPiecesMerged?.Invoke(_selectedGroup);

            return true;
        }

        private void MergeGroups(PuzzlePieceGroup sourceGroup, PuzzlePieceGroup targetGroup)
        {
            if (sourceGroup == null || targetGroup == null || sourceGroup == targetGroup)
                return;

            List<PuzzlePiece> piecesToMove = new List<PuzzlePiece>(sourceGroup.GetComponentsInChildren<PuzzlePiece>());

            for (int i = 0; i < piecesToMove.Count; i++)
            {
                PuzzlePiece piece = piecesToMove[i];
                if (piece == null)
                    continue;

                Vector3 worldPos = piece.transform.position;
                Quaternion worldRot = piece.transform.rotation;

                piece.transform.SetParent(targetGroup.transform, true);
                piece.transform.position = worldPos;
                piece.transform.rotation = worldRot;

                targetGroup.AddPiece(piece);
            }

            Destroy(sourceGroup.gameObject);
            _selectedGroup = targetGroup;
        }

        private bool TrySnapGroupToSolved(PuzzlePieceGroup group)
        {
            PuzzlePiece[] pieces = group.GetComponentsInChildren<PuzzlePiece>();

            for (int i = 0; i < pieces.Length; i++)
            {
                PuzzlePiece piece = pieces[i];
                if (piece == null)
                    continue;

                Vector3 actualPosition = group.transform.localPosition + piece.transform.localPosition;

                float distance = Vector2.Distance(
                    new Vector2(actualPosition.x, actualPosition.y),
                    new Vector2(piece.SolvedLocalPosition.x, piece.SolvedLocalPosition.y));

                if (distance <= _snapDistance)
                {
                    Vector3 delta = piece.SolvedLocalPosition - actualPosition;
                    group.transform.localPosition += delta;

                    for (int j = 0; j < pieces.Length; j++)
                    {
                        if (pieces[j] != null)
                        {
                            bool wasSolved = pieces[j].IsSolved;
                            pieces[j].SnapToSolved();

                            if (!wasSolved)
                                OnPiecePlaced?.Invoke(pieces[j]);
                        }
                    }

                    return true;
                }
            }

            return false;
        }

        private void HighlightGroup(PuzzlePiece piece)
        {
            if (piece == null)
                return;

            Transform root = piece.Group != null ? piece.Group.transform : piece.transform.parent;
            if (root == null)
                return;

            PuzzlePiece[] groupPieces = root.GetComponentsInChildren<PuzzlePiece>();

            for (int i = 0; i < groupPieces.Length; i++)
            {
                PuzzlePiece groupPiece = groupPieces[i];
                if (groupPiece == null)
                    continue;

                SetPieceHighlight(groupPiece, true);
                _highlightedPieces.Add(groupPiece);
            }
        }

        private void ClearHighlightedGroup()
        {
            for (int i = 0; i < _highlightedPieces.Count; i++)
            {
                if (_highlightedPieces[i] != null)
                    SetPieceHighlight(_highlightedPieces[i], false);
            }

            _highlightedPieces.Clear();
        }

        private void SetPieceHighlight(PuzzlePiece piece, bool visible)
        {
            if (piece == null)
                return;

            PuzzlePieceSelectionOutline outline = piece.GetComponent<PuzzlePieceSelectionOutline>();
            if (outline != null)
                outline.SetVisible(visible);
        }

        private void ClearSelection()
        {
            ClearHighlightedGroup();
            _selectedPiece = null;
            _selectedGroup = null;
        }

        private Vector3 GetMousePointInParentLocalSpace(Transform parent)
        {
            Plane plane = new Plane(Vector3.forward, new Vector3(0f, 0f, _dragPlaneZ));
            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

            if (!plane.Raycast(ray, out float enter))
                return Vector3.zero;

            Vector3 worldPoint = ray.GetPoint(enter);

            if (parent == null)
                return worldPoint;

            return parent.InverseTransformPoint(worldPoint);
        }

        private void RaiseProgressChanged()
        {
            if (_spawner == null)
                return;

            int total = _spawner.SpawnedPieces.Count;
            int solved = 0;

            for (int i = 0; i < _spawner.SpawnedPieces.Count; i++)
            {
                GameObject obj = _spawner.SpawnedPieces[i];
                if (obj == null)
                    continue;

                PuzzlePiece piece = obj.GetComponent<PuzzlePiece>();
                if (piece != null && piece.IsSolved)
                    solved++;
            }

            OnProgressChanged?.Invoke(solved, total);
        }

        private void CheckPuzzleCompleted()
        {
            if (_spawner == null)
                return;

            if (_spawner.IsPuzzleComplete())
                RaisePuzzleCompletedOnce();
        }

        private void RaisePuzzleCompletedOnce()
        {
            if (_completionEventRaised)
                return;

            _completionEventRaised = true;
            OnPuzzleCompleted?.Invoke();
        }
    }
}