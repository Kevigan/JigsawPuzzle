using UnityEngine;

namespace JigsawPuzzle
{
    public class PuzzlePiece : MonoBehaviour
    {
        private PuzzlePieceData _data;
        private PuzzlePieceGroup _group;

        [SerializeField] private Vector3 _solvedLocalPosition;
        [SerializeField] private bool _isSolved;

        public int Id => _data.Id;
        public PuzzlePieceData Data => _data;
        public Vector3 SolvedLocalPosition => _solvedLocalPosition;
        public bool IsSolved => _isSolved;
        public PuzzlePieceGroup Group => _group;

        public void Initialize(PuzzlePieceData data, Vector3 solvedLocalPosition)
        {
            _data = data;
            _solvedLocalPosition = solvedLocalPosition;
            _isSolved = false;
        }

        public void SetGroup(PuzzlePieceGroup group)
        {
            _group = group;
        }

        public void SetSolved(bool solved)
        {
            _isSolved = solved;
        }

        public void SnapToSolved()
        {
            _isSolved = true;
        }
    }
}