using TMPro;
using UnityEngine;

namespace JigsawPuzzle
{
    public class PuzzleUIStats : MonoBehaviour
    {
        [Header("Optional UI References")]
        [SerializeField] private TMP_Text _clicksText;
        [SerializeField] private TMP_Text _placedText;
        [SerializeField] private TMP_Text _progressText;
        [SerializeField] private TMP_Text _statusText;

        private int _clickCount;
        private int _placedCount;
        private int _totalPieces;
        private bool _isSolved;

        private void OnEnable()
        {
            PuzzlePieceDragHandler.OnPieceSelected += HandlePieceSelected;
            PuzzlePieceDragHandler.OnPiecePlaced += HandlePiecePlaced;
            PuzzlePieceDragHandler.OnProgressChanged += HandleProgressChanged;
            PuzzlePieceDragHandler.OnPuzzleCompleted += HandlePuzzleCompleted;
        }

        private void OnDisable()
        {
            PuzzlePieceDragHandler.OnPieceSelected -= HandlePieceSelected;
            PuzzlePieceDragHandler.OnPiecePlaced -= HandlePiecePlaced;
            PuzzlePieceDragHandler.OnProgressChanged -= HandleProgressChanged;
            PuzzlePieceDragHandler.OnPuzzleCompleted -= HandlePuzzleCompleted;
        }

        private void Start()
        {
            RefreshUI();
        }

        private void HandlePieceSelected(PuzzlePiece piece)
        {
            _clickCount++;
            RefreshUI();
        }

        private void HandlePiecePlaced(PuzzlePiece piece)
        {
            _placedCount++;
            RefreshUI();
        }

        private void HandleProgressChanged(int solved, int total)
        {
            _placedCount = solved;
            _totalPieces = total;
            RefreshUI();
        }

        private void HandlePuzzleCompleted()
        {
            _isSolved = true;
            RefreshUI();
        }

        private void RefreshUI()
        {
            if (_clicksText != null)
                _clicksText.text = $"Clicks: {_clickCount}";

            if (_placedText != null)
                _placedText.text = $"Placed: {_placedCount}";

            if (_progressText != null)
            {
                if (_totalPieces > 0)
                    _progressText.text = $"Progress: {_placedCount}/{_totalPieces}";
                else
                    _progressText.text = $"Progress: {_placedCount}";
            }

            if (_statusText != null)
                _statusText.text = _isSolved ? "Puzzle Solved!" : "Puzzle In Progress";
        }
    }
}