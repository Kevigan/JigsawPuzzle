using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    public static class PuzzleLayoutGenerator
    {
        public static List<PuzzlePieceData> Generate(
            int rows,
            int columns,
            int randomSeed = 0,
            float edgeWidth = 0.38f,
            float edgeDepth = 0.24f)
        {
            List<PuzzlePieceData> pieces = CreatePieces(rows, columns);
            AssignNeighbors(pieces, rows, columns);
            AssignEdges(pieces, rows, columns, randomSeed, edgeWidth, edgeDepth);
            return pieces;
        }

        private static List<PuzzlePieceData> CreatePieces(int rows, int columns)
        {
            List<PuzzlePieceData> pieces = new List<PuzzlePieceData>(rows * columns);

            int id = 0;
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    pieces.Add(new PuzzlePieceData(id, new Vector2Int(x, y)));
                    id++;
                }
            }

            return pieces;
        }

        private static void AssignNeighbors(List<PuzzlePieceData> pieces, int rows, int columns)
        {
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    PuzzlePieceData piece = pieces[GetIndex(x, y, columns)];

                    piece.SetNeighbor(
                        PuzzleEdgeDirection.Top,
                        y < rows - 1 ? GetIndex(x, y + 1, columns) : -1);

                    piece.SetNeighbor(
                        PuzzleEdgeDirection.Right,
                        x < columns - 1 ? GetIndex(x + 1, y, columns) : -1);

                    piece.SetNeighbor(
                        PuzzleEdgeDirection.Bottom,
                        y > 0 ? GetIndex(x, y - 1, columns) : -1);

                    piece.SetNeighbor(
                        PuzzleEdgeDirection.Left,
                        x > 0 ? GetIndex(x - 1, y, columns) : -1);
                }
            }
        }

        private static void AssignEdges(
            List<PuzzlePieceData> pieces,
            int rows,
            int columns,
            int randomSeed,
            float edgeWidth,
            float edgeDepth)
        {
            Random.InitState(randomSeed);

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    PuzzlePieceData piece = pieces[GetIndex(x, y, columns)];

                    if (x == 0)
                    {
                        piece.SetEdge(PuzzleEdgeDirection.Left, CreateFlatEdge());
                    }
                    else
                    {
                        PuzzlePieceData leftNeighbor = pieces[GetIndex(x - 1, y, columns)];
                        PuzzleEdgeData matchingEdge = leftNeighbor.GetEdge(PuzzleEdgeDirection.Right).CreateOpposite();
                        piece.SetEdge(PuzzleEdgeDirection.Left, matchingEdge);
                    }

                    if (y == 0)
                    {
                        piece.SetEdge(PuzzleEdgeDirection.Bottom, CreateFlatEdge());
                    }
                    else
                    {
                        PuzzlePieceData bottomNeighbor = pieces[GetIndex(x, y - 1, columns)];
                        PuzzleEdgeData matchingEdge = bottomNeighbor.GetEdge(PuzzleEdgeDirection.Top).CreateOpposite();
                        piece.SetEdge(PuzzleEdgeDirection.Bottom, matchingEdge);
                    }

                    if (x == columns - 1)
                    {
                        piece.SetEdge(PuzzleEdgeDirection.Right, CreateFlatEdge());
                    }
                    else
                    {
                        piece.SetEdge(
                            PuzzleEdgeDirection.Right,
                            CreateUniformEdge(edgeWidth, edgeDepth));
                    }

                    if (y == rows - 1)
                    {
                        piece.SetEdge(PuzzleEdgeDirection.Top, CreateFlatEdge());
                    }
                    else
                    {
                        piece.SetEdge(
                            PuzzleEdgeDirection.Top,
                            CreateUniformEdge(edgeWidth, edgeDepth));
                    }
                }
            }
        }

        private static PuzzleEdgeData CreateFlatEdge()
        {
            return new PuzzleEdgeData(
                PuzzleEdgeType.Flat,
                0f,
                0f,
                0);
        }

        private static PuzzleEdgeData CreateUniformEdge(
                float edgeWidth,
                float edgeDepth)
        {
            int seed = Random.Range(1, int.MaxValue);

            PuzzleEdgeType type = Random.value > 0.5f
                ? PuzzleEdgeType.Tab
                : PuzzleEdgeType.Socket;

            return new PuzzleEdgeData(
                type,
                edgeWidth,
                edgeDepth,
                seed);
        }

        private static int GetIndex(int x, int y, int columns)
        {
            return y * columns + x;
        }
    }
}