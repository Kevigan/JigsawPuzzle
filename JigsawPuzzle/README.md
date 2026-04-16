Jigsaw Puzzle Tool

A runtime jigsaw puzzle system for Unity.
It lets you generate PuzzleData from an image in the editor, then spawn and play the puzzle at runtime with dragging, snapping, grouping, progress events, and puzzle completion detection.

Editor Tool

Open the generator from the Unity menu and create a PuzzleData asset.

What it does

The editor tool creates a PuzzleData asset that stores:

the source texture
row / column count
generated puzzle pieces
edge layout for all pieces
What to set
Source Texture
The image used for the puzzle.
Rows / Columns
Defines how many pieces the puzzle will have.
Seed
Controls the generated edge pattern so the same values create the same layout.
Edge Width / Edge Depth
Controls the size of tabs and sockets in the generated shape data
Asset Name / Save Folder
Defines where the generated PuzzleData asset is saved.
What to do with the created asset

After generating the asset, assign it to PuzzleRuntimeSpawner in your scene.
That spawner reads the PuzzleData and creates all puzzle pieces at runtime




Scene Setup

Your scene should contain these components:

1. PuzzleRuntimeSpawner

This is the main runtime generator. It creates the puzzle pieces, materials, colliders, selection outlines, groups, and optional border

Assign:

Puzzle Data → your generated PuzzleData
Camera Controller → optional PuzzleCameraController
Material → required puzzle material
optional spawn / scatter / border settings

Important:

the source texture is taken from the PuzzleData
the material must be assigned or spawning will fail
2. PuzzleCameraController

This frames the puzzle automatically and handles zoom input

Assign:

Spawner → reference to PuzzleRuntimeSpawner
3. PuzzlePieceDragHandler

This handles selecting, dragging, snapping, solved placement, grouping, and puzzle events

Assign:

Spawner → reference to PuzzleRuntimeSpawner
Piece Layer → the layer used by puzzle pieces----->>>>> DON´T FORGET THIS
optional drag / snap settings

Important:

spawned pieces are automatically assigned to the layer named PuzzlePiece in the runtime spawner
the drag handler’s LayerMask must include that layer or clicking will not work




Events

PuzzlePieceDragHandler exposes these static events:

OnPieceSelected
Fired when a piece is selected.
OnPiecesMerged
Fired when two groups snap together.
OnPiecePlaced
Fired when a piece becomes solved.
OnProgressChanged
Fired with (solved, total) progress values.
OnPuzzleCompleted
Fired once when the whole puzzle is solved.

using UnityEngine;

namespace JigsawPuzzle
{
    public class PuzzleEventExample : MonoBehaviour
    {
        private void OnEnable()
        {
            PuzzlePieceDragHandler.OnPieceSelected += HandleSelected;
            PuzzlePieceDragHandler.OnPiecesMerged += HandleMerged;
            PuzzlePieceDragHandler.OnPiecePlaced += HandlePlaced;
            PuzzlePieceDragHandler.OnProgressChanged += HandleProgress;
            PuzzlePieceDragHandler.OnPuzzleCompleted += HandleCompleted;
        }

        private void OnDisable()
        {
            PuzzlePieceDragHandler.OnPieceSelected -= HandleSelected;
            PuzzlePieceDragHandler.OnPiecesMerged -= HandleMerged;
            PuzzlePieceDragHandler.OnPiecePlaced -= HandlePlaced;
            PuzzlePieceDragHandler.OnProgressChanged -= HandleProgress;
            PuzzlePieceDragHandler.OnPuzzleCompleted -= HandleCompleted;
        }

        private void HandleSelected(PuzzlePiece piece)
        {
            Debug.Log("Selected: " + piece.Id);
        }

        private void HandleMerged(PuzzlePieceGroup group)
        {
            Debug.Log("Merged group.");
        }

        private void HandlePlaced(PuzzlePiece piece)
        {
            Debug.Log("Placed: " + piece.Id);
        }

        private void HandleProgress(int solved, int total)
        {
            Debug.Log($"Progress: {solved}/{total}");
        }

        private void HandleCompleted()
        {
            Debug.Log("Puzzle completed.");
        }
    }
}




Controls
Left Mouse Button → select and drag pieces
Mouse Wheel → zoom camera
Q / E → zoom camera in / out




Basic Workflow
1 Generate a PuzzleData asset with the editor tool.
2 Add PuzzleRuntimeSpawner to the scene.
3 Assign the generated PuzzleData and a material.
4 Add PuzzleCameraController and reference the spawner.
5 Add PuzzlePieceDragHandler and reference the spawner.
6 Make sure the drag handler layer mask includes PuzzlePiece.
7 Press Play.