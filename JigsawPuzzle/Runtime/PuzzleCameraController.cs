using UnityEngine;

namespace JigsawPuzzle
{
    [RequireComponent(typeof(Camera))]
    public class PuzzleCameraController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PuzzleRuntimeSpawner _spawner;

        [Header("Framing")]
        [SerializeField] private float _padding = 1.5f;

        [Header("FOV Settings")]
        [SerializeField] private float _minFOV = 20f;
        [SerializeField] private float _maxFOV = 90f;

        [Header("Zoom")]
        [SerializeField] private bool _enableZoom = true;
        [SerializeField] private float _zoomSpeed = 30f;

        private Camera _camera;
        private Vector3 _center;
        private float _distance;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void Update()
        {
            if (_enableZoom)
                HandleZoom();
        }

        [ContextMenu("Frame Puzzle")]
        public void FramePuzzle()
        {
            if (_spawner == null)
            {
                Debug.LogWarning("No spawner assigned.");
                return;
            }

            Bounds bounds = _spawner.SolvedBounds;

            if (bounds.size == Vector3.zero)
            {
                Debug.LogWarning("No valid bounds.");
                return;
            }

            _center = bounds.center;

            // Keep camera position (important!)
            _distance = Mathf.Abs(transform.position.z);

            // Center camera
            transform.position = new Vector3(_center.x, _center.y, transform.position.z);
            transform.rotation = Quaternion.identity;

            FitFOVToBounds(bounds);
        }

        private void FitFOVToBounds(Bounds bounds)
        {
            float aspect = Mathf.Max(0.0001f, _camera.aspect);

            float width = bounds.size.x + _padding * 2f;
            float height = bounds.size.y + _padding * 2f;

            // Calculate required vertical FOV
            float fovFromHeight = 2f * Mathf.Atan((height * 0.5f) / _distance) * Mathf.Rad2Deg;

            // Calculate required horizontal FOV and convert to vertical
            float horizontalFOV = 2f * Mathf.Atan((width * 0.5f) / _distance);
            float verticalFromWidth = 2f * Mathf.Atan(Mathf.Tan(horizontalFOV / 2f) / aspect) * Mathf.Rad2Deg;

            float targetFOV = Mathf.Max(fovFromHeight, verticalFromWidth);
            targetFOV = Mathf.Clamp(targetFOV, _minFOV, _maxFOV);

            _camera.fieldOfView = targetFOV;

            Debug.Log($"Framed with FOV: {targetFOV}");
        }

        private void HandleZoom()
        {
            float input = Input.mouseScrollDelta.y;

            if (Input.GetKey(KeyCode.Q))
                input += 1f;

            if (Input.GetKey(KeyCode.E))
                input -= 1f;

            if (Mathf.Abs(input) < 0.001f)
                return;

            float fov = _camera.fieldOfView;
            fov -= input * _zoomSpeed * Time.deltaTime * 20f;

            _camera.fieldOfView = Mathf.Clamp(fov, _minFOV, _maxFOV);

            Debug.Log($"Zoom FOV: {_camera.fieldOfView}");
        }
    }
}