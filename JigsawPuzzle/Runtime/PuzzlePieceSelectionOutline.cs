using System.Collections.Generic;
using UnityEngine;

namespace JigsawPuzzle
{
    [RequireComponent(typeof(MeshFilter))]
    public class PuzzlePieceSelectionOutline : MonoBehaviour
    {
        [Header("Outline")]
        [SerializeField] private float _width = 0.035f;
        [SerializeField] private float _zOffset = -0.02f;
        [SerializeField] private Color _color = Color.yellow;
        [SerializeField] private Material _lineMaterial;

        private LineRenderer _lineRenderer;

        private void Awake()
        {
            EnsureLineRenderer();
            ApplyVisualSettings();
            BuildOutlineFromMesh();
            SetVisible(false);
        }

        public void Configure(float width, float zOffset, Color color, Material lineMaterial)
        {
            _width = width;
            _zOffset = zOffset;
            _color = color;
            _lineMaterial = lineMaterial;

            EnsureLineRenderer();
            ApplyVisualSettings();
            BuildOutlineFromMesh();
            SetVisible(false);
        }

        public void SetVisible(bool visible)
        {
            if (_lineRenderer == null)
                EnsureLineRenderer();

            _lineRenderer.enabled = visible;
        }

        [ContextMenu("Rebuild Outline")]
        public void BuildOutlineFromMesh()
        {
            EnsureLineRenderer();

            MeshFilter meshFilter = GetComponent<MeshFilter>();
            if (meshFilter == null || meshFilter.sharedMesh == null)
                return;

            Vector3[] vertices = meshFilter.sharedMesh.vertices;
            if (vertices == null || vertices.Length < 3)
                return;

            List<Vector3> outlinePoints = ExtractOrderedOutline(vertices);

            if (outlinePoints.Count < 3)
                return;

            _lineRenderer.loop = true;
            _lineRenderer.positionCount = outlinePoints.Count;

            for (int i = 0; i < outlinePoints.Count; i++)
            {
                Vector3 p = outlinePoints[i];
                p.z = _zOffset;
                _lineRenderer.SetPosition(i, p);
            }
        }

        private void EnsureLineRenderer()
        {
            if (_lineRenderer == null)
                _lineRenderer = GetComponent<LineRenderer>();

            if (_lineRenderer == null)
                _lineRenderer = gameObject.AddComponent<LineRenderer>();

            _lineRenderer.useWorldSpace = false;
            _lineRenderer.loop = true;
            _lineRenderer.alignment = LineAlignment.TransformZ;
            _lineRenderer.textureMode = LineTextureMode.Stretch;
            _lineRenderer.numCornerVertices = 4;
            _lineRenderer.numCapVertices = 4;
            _lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _lineRenderer.receiveShadows = false;
        }

        private void ApplyVisualSettings()
        {
            if (_lineRenderer == null)
                return;

            _lineRenderer.startWidth = _width;
            _lineRenderer.endWidth = _width;

            Material materialToUse = _lineMaterial != null
                ? _lineMaterial
                : new Material(Shader.Find("Sprites/Default"));

            _lineRenderer.sharedMaterial = materialToUse;
            _lineRenderer.startColor = _color;
            _lineRenderer.endColor = _color;
        }

        private List<Vector3> ExtractOrderedOutline(Vector3[] vertices)
        {
            List<Vector3> result = new List<Vector3>();

            if (vertices == null || vertices.Length < 3)
                return result;

            for (int i = 0; i < vertices.Length; i++)
            {
                Vector3 current = vertices[i];

                if (ContainsApprox(result, current))
                    continue;

                result.Add(current);
            }

            return result;
        }

        private bool ContainsApprox(List<Vector3> list, Vector3 point)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (Vector3.Distance(list[i], point) <= 0.0001f)
                    return true;
            }

            return false;
        }
    }
}