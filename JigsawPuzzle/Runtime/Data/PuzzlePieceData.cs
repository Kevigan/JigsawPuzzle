using System;
using UnityEngine;

namespace JigsawPuzzle
{
    [Serializable]
    public class PuzzlePieceData
    {
        [SerializeField] private int _id;
        [SerializeField] private Vector2Int _gridPosition;

        [SerializeField] private PuzzleEdgeData _topEdge;
        [SerializeField] private PuzzleEdgeData _rightEdge;
        [SerializeField] private PuzzleEdgeData _bottomEdge;
        [SerializeField] private PuzzleEdgeData _leftEdge;

        [SerializeField] private int _topNeighborId = -1;
        [SerializeField] private int _rightNeighborId = -1;
        [SerializeField] private int _bottomNeighborId = -1;
        [SerializeField] private int _leftNeighborId = -1;

        public int Id => _id;
        public Vector2Int GridPosition => _gridPosition;

        public PuzzleEdgeData TopEdge => _topEdge;
        public PuzzleEdgeData RightEdge => _rightEdge;
        public PuzzleEdgeData BottomEdge => _bottomEdge;
        public PuzzleEdgeData LeftEdge => _leftEdge;

        public int TopNeighborId => _topNeighborId;
        public int RightNeighborId => _rightNeighborId;
        public int BottomNeighborId => _bottomNeighborId;
        public int LeftNeighborId => _leftNeighborId;

        public PuzzlePieceData(int id, Vector2Int gridPosition)
        {
            _id = id;
            _gridPosition = gridPosition;
        }

        public void SetEdge(PuzzleEdgeDirection direction, PuzzleEdgeData edge)
        {
            switch (direction)
            {
                case PuzzleEdgeDirection.Top:
                    _topEdge = edge;
                    break;
                case PuzzleEdgeDirection.Right:
                    _rightEdge = edge;
                    break;
                case PuzzleEdgeDirection.Bottom:
                    _bottomEdge = edge;
                    break;
                case PuzzleEdgeDirection.Left:
                    _leftEdge = edge;
                    break;
            }
        }

        public PuzzleEdgeData GetEdge(PuzzleEdgeDirection direction)
        {
            switch (direction)
            {
                case PuzzleEdgeDirection.Top:
                    return _topEdge;
                case PuzzleEdgeDirection.Right:
                    return _rightEdge;
                case PuzzleEdgeDirection.Bottom:
                    return _bottomEdge;
                case PuzzleEdgeDirection.Left:
                    return _leftEdge;
                default:
                    return null;
            }
        }

        public void SetNeighbor(PuzzleEdgeDirection direction, int neighborId)
        {
            switch (direction)
            {
                case PuzzleEdgeDirection.Top:
                    _topNeighborId = neighborId;
                    break;
                case PuzzleEdgeDirection.Right:
                    _rightNeighborId = neighborId;
                    break;
                case PuzzleEdgeDirection.Bottom:
                    _bottomNeighborId = neighborId;
                    break;
                case PuzzleEdgeDirection.Left:
                    _leftNeighborId = neighborId;
                    break;
            }
        }
    }
}