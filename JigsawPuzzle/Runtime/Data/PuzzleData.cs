using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    [CreateAssetMenu(fileName = "PuzzleData", menuName = "Jigsaw Puzzle/Puzzle Data")]
    public class PuzzleData : ScriptableObject
    {
        [SerializeField] private Texture2D _sourceTexture;
        [SerializeField] private int _rows;
        [SerializeField] private int _columns;
        [SerializeField] private List<PuzzlePieceData> _pieces = new();

        public Texture2D SourceTexture => _sourceTexture;
        public int Rows => _rows;
        public int Columns => _columns;
        public IReadOnlyList<PuzzlePieceData> Pieces => _pieces;

        public void Initialize(Texture2D sourceTexture, int rows, int columns, List<PuzzlePieceData> pieces)
        {
            _sourceTexture = sourceTexture;
            _rows = rows;
            _columns = columns;
            _pieces = pieces;
        }

        public PuzzlePieceData GetPiece(int id)
        {
            if (id < 0 || id >= _pieces.Count)
                return null;

            return _pieces[id];
        }
    }
}