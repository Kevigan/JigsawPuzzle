using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace JigsawPuzzle.Editor
{
    public class PuzzleGeneratorEditor : EditorWindow
    {
        private Texture2D _sourceTexture;
        private int _rows = 4;
        private int _columns = 6;
        private int _seed = 123;

        private float _edgeWidth = 0.38f;
        private float _edgeDepth = 0.24f;

        private string _assetName = "NewPuzzleData";
        private string _saveFolder = "Assets";

        [MenuItem("Tools/Jigsaw Puzzle/Puzzle Generator")]
        public static void OpenWindow()
        {
            PuzzleGeneratorEditor window = GetWindow<PuzzleGeneratorEditor>("Puzzle Generator");
            window.minSize = new Vector2(360f, 360f);
        }

        private void OnGUI()
        {
            GUILayout.Space(8);
            EditorGUILayout.LabelField("Jigsaw Puzzle Generator", EditorStyles.boldLabel);
            GUILayout.Space(4);

            EditorGUILayout.HelpBox(
                "Generates a PuzzleData asset from a source texture and puzzle settings.",
                MessageType.Info);

            GUILayout.Space(8);

            DrawSourceSection();
            GUILayout.Space(8);

            DrawGridSection();
            GUILayout.Space(8);

            DrawEdgeSection();
            GUILayout.Space(8);

            DrawSaveSection();
            GUILayout.Space(12);

            GUI.enabled = CanGenerate();
            if (GUILayout.Button("Generate Puzzle Data", GUILayout.Height(32)))
            {
                GeneratePuzzleData();
            }
            GUI.enabled = true;
        }

        private void DrawSourceSection()
        {
            EditorGUILayout.LabelField("Source", EditorStyles.boldLabel);
            _sourceTexture = (Texture2D)EditorGUILayout.ObjectField(
                "Source Texture",
                _sourceTexture,
                typeof(Texture2D),
                false);
        }

        private void DrawGridSection()
        {
            EditorGUILayout.LabelField("Grid", EditorStyles.boldLabel);

            _rows = EditorGUILayout.IntField("Rows", _rows);
            _columns = EditorGUILayout.IntField("Columns", _columns);
            _seed = EditorGUILayout.IntField("Seed", _seed);

            _rows = Mathf.Max(1, _rows);
            _columns = Mathf.Max(1, _columns);

            EditorGUILayout.LabelField("Piece Count", (_rows * _columns).ToString());
        }

        private void DrawEdgeSection()
        {
            EditorGUILayout.LabelField("Edge Shape", EditorStyles.boldLabel);

            _edgeWidth = EditorGUILayout.Slider("Edge Width", _edgeWidth, 0.20f, 0.75f);
            _edgeDepth = EditorGUILayout.Slider("Edge Depth", _edgeDepth, 0.08f, 0.35f);
        }

        private void DrawSaveSection()
        {
            EditorGUILayout.LabelField("Save", EditorStyles.boldLabel);

            _assetName = EditorGUILayout.TextField("Asset Name", _assetName);

            EditorGUILayout.BeginHorizontal();
            _saveFolder = EditorGUILayout.TextField("Save Folder", _saveFolder);

            if (GUILayout.Button("Select", GUILayout.Width(60f)))
            {
                string selectedPath = EditorUtility.OpenFolderPanel("Select Save Folder", "Assets", "");

                if (!string.IsNullOrEmpty(selectedPath))
                {
                    if (selectedPath.StartsWith(Application.dataPath))
                    {
                        _saveFolder = "Assets" + selectedPath.Substring(Application.dataPath.Length);
                    }
                    else
                    {
                        EditorUtility.DisplayDialog(
                            "Invalid Folder",
                            "Please select a folder inside this Unity project's Assets folder.",
                            "OK");
                    }
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        private bool CanGenerate()
        {
            return _sourceTexture != null
                   && _rows > 0
                   && _columns > 0
                   && !string.IsNullOrWhiteSpace(_assetName)
                   && !string.IsNullOrWhiteSpace(_saveFolder);
        }

        private void GeneratePuzzleData()
        {
            if (_sourceTexture == null)
            {
                EditorUtility.DisplayDialog("Missing Texture", "Please assign a source texture.", "OK");
                return;
            }

            if (!AssetDatabase.IsValidFolder(_saveFolder))
            {
                EditorUtility.DisplayDialog("Invalid Folder", "Save folder must exist inside Assets.", "OK");
                return;
            }

            List<PuzzlePieceData> pieces = PuzzleLayoutGenerator.Generate(
                _rows,
                _columns,
                _seed,
                _edgeWidth,
                _edgeDepth);

            PuzzleData puzzleData = ScriptableObject.CreateInstance<PuzzleData>();
            puzzleData.Initialize(_sourceTexture, _rows, _columns, pieces);

            string safeAssetName = string.IsNullOrWhiteSpace(_assetName) ? "NewPuzzleData" : _assetName.Trim();
            string assetPath = AssetDatabase.GenerateUniqueAssetPath($"{_saveFolder}/{safeAssetName}.asset");

            AssetDatabase.CreateAsset(puzzleData, assetPath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = puzzleData;

            Debug.Log($"PuzzleGeneratorEditor: Created PuzzleData at {assetPath}");
        }
    }
}