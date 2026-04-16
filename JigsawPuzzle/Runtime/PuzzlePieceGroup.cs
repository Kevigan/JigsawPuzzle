using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    public class PuzzlePieceGroup : MonoBehaviour
    {
        private readonly List<PuzzlePiece> _pieces = new();

        public IReadOnlyList<PuzzlePiece> Pieces => _pieces;
        public int PieceCount => _pieces.Count;

        public void AddPiece(PuzzlePiece piece)
        {
            if (piece == null || _pieces.Contains(piece))
                return;

            _pieces.Add(piece);
            piece.SetGroup(this);
        }

        public void RemovePiece(PuzzlePiece piece)
        {
            if (piece == null)
                return;

            _pieces.Remove(piece);
        }

        public bool Contains(PuzzlePiece piece)
        {
            return piece != null && _pieces.Contains(piece);
        }

        public void MergeFrom(PuzzlePieceGroup other)
        {
            if (other == null || other == this)
                return;

            List<PuzzlePiece> incoming = new List<PuzzlePiece>(other._pieces);

            for (int i = 0; i < incoming.Count; i++)
            {
                PuzzlePiece piece = incoming[i];

                if (piece == null)
                    continue;

                piece.transform.SetParent(transform, true);
                piece.transform.localPosition = new Vector3(
                    piece.transform.localPosition.x,
                    piece.transform.localPosition.y,
                    0f);

                AddPiece(piece);
            }

            other._pieces.Clear();
            Destroy(other.gameObject);
        }
    }
}