using System;
using UnityEngine;

namespace JigsawPuzzle
{
    [Serializable]
    public class PuzzleEdgeData
    {
        [SerializeField] private PuzzleEdgeType _type;
        [SerializeField] private float _width;
        [SerializeField] private float _depth;
        [SerializeField] private int _seed;

        public PuzzleEdgeType Type => _type;
        public float Width => _width;
        public float Depth => _depth;
        public int Seed => _seed;

        public bool IsFlat => _type == PuzzleEdgeType.Flat;

        public PuzzleEdgeData(PuzzleEdgeType type, float width, float depth, int seed)
        {
            _type = type;
            _width = width;
            _depth = depth;
            _seed = seed;
        }

        public PuzzleEdgeData CreateOpposite()
        {
            PuzzleEdgeType oppositeType = _type switch
            {
                PuzzleEdgeType.Tab => PuzzleEdgeType.Socket,
                PuzzleEdgeType.Socket => PuzzleEdgeType.Tab,
                _ => PuzzleEdgeType.Flat
            };

            return new PuzzleEdgeData(oppositeType, _width, _depth, _seed);
        }

        public override string ToString()
        {
            return $"{_type}[w:{_width:F2}, d:{_depth:F2}, s:{_seed}]";
        }
    }
}