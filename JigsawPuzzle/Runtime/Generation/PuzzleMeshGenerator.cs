using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    public static class PuzzleMeshGenerator
    {
        public static Mesh GenerateMesh(
            List<Vector2> outline,
            Vector2Int gridPosition,
            int rows,
            int columns,
            float pieceWidth,
            float pieceHeight,
            bool doubleSided = false)
        {
            Mesh mesh = new Mesh();
            mesh.name = $"Puzzle Piece Mesh ({gridPosition.x},{gridPosition.y})";

            if (outline == null || outline.Count < 3)
                return mesh;

            List<int> frontTriangles = PuzzleTriangulator.Triangulate(outline);

            if (frontTriangles.Count < 3)
            {
                Debug.LogWarning("PuzzleMeshGenerator: Triangulation returned no valid triangles.");
                return mesh;
            }

            return doubleSided
                ? BuildDoubleSidedMesh(
                    mesh,
                    outline,
                    frontTriangles,
                    gridPosition,
                    rows,
                    columns,
                    pieceWidth,
                    pieceHeight)
                : BuildSingleSidedMesh(
                    mesh,
                    outline,
                    frontTriangles,
                    gridPosition,
                    rows,
                    columns,
                    pieceWidth,
                    pieceHeight);
        }

        private static Mesh BuildSingleSidedMesh(
            Mesh mesh,
            List<Vector2> outline,
            List<int> triangles,
            Vector2Int gridPosition,
            int rows,
            int columns,
            float pieceWidth,
            float pieceHeight)
        {
            int vertexCount = outline.Count;

            Vector3[] vertices = new Vector3[vertexCount];
            Vector2[] uvs = new Vector2[vertexCount];

            float centerX = pieceWidth * 0.5f;
            float centerY = pieceHeight * 0.5f;

            for (int i = 0; i < vertexCount; i++)
            {
                Vector2 p = outline[i];

                uvs[i] = CalculatePuzzleUV(
                    p,
                    gridPosition,
                    rows,
                    columns,
                    pieceWidth,
                    pieceHeight);

                vertices[i] = new Vector3(
                    p.x - centerX,
                    p.y - centerY,
                    0f);
            }

            mesh.vertices = vertices;
            mesh.triangles = triangles.ToArray();
            mesh.uv = uvs;

            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            return mesh;
        }

        private static Mesh BuildDoubleSidedMesh(
            Mesh mesh,
            List<Vector2> outline,
            List<int> frontTriangles,
            Vector2Int gridPosition,
            int rows,
            int columns,
            float pieceWidth,
            float pieceHeight)
        {
            int vertexCount = outline.Count;

            Vector3[] vertices = new Vector3[vertexCount * 2];
            Vector2[] uvs = new Vector2[vertexCount * 2];
            Vector3[] normals = new Vector3[vertexCount * 2];

            float centerX = pieceWidth * 0.5f;
            float centerY = pieceHeight * 0.5f;

            for (int i = 0; i < vertexCount; i++)
            {
                Vector2 p = outline[i];

                Vector3 v = new Vector3(
                    p.x - centerX,
                    p.y - centerY,
                    0f);

                Vector2 uv = CalculatePuzzleUV(
                    p,
                    gridPosition,
                    rows,
                    columns,
                    pieceWidth,
                    pieceHeight);

                vertices[i] = v;
                uvs[i] = uv;
                normals[i] = Vector3.forward;

                vertices[i + vertexCount] = v;
                uvs[i + vertexCount] = uv;
                normals[i + vertexCount] = Vector3.back;
            }

            List<int> triangles = new List<int>(frontTriangles.Count * 2);
            triangles.AddRange(frontTriangles);

            for (int i = 0; i < frontTriangles.Count; i += 3)
            {
                triangles.Add(frontTriangles[i] + vertexCount);
                triangles.Add(frontTriangles[i + 2] + vertexCount);
                triangles.Add(frontTriangles[i + 1] + vertexCount);
            }

            mesh.vertices = vertices;
            mesh.triangles = triangles.ToArray();
            mesh.uv = uvs;
            mesh.normals = normals;

            mesh.RecalculateBounds();

            return mesh;
        }

        private static Vector2 CalculatePuzzleUV(
            Vector2 localPoint,
            Vector2Int gridPosition,
            int rows,
            int columns,
            float pieceWidth,
            float pieceHeight)
        {
            float totalWidth = pieceWidth * columns;
            float totalHeight = pieceHeight * rows;

            float worldX = localPoint.x + (gridPosition.x * pieceWidth);
            float worldY = localPoint.y + (gridPosition.y * pieceHeight);

            float u = worldX / totalWidth;
            float v = worldY / totalHeight;

            return new Vector2(u, v);
        }
    }
}