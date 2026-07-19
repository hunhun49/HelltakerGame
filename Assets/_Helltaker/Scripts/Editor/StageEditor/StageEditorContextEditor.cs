using Helltaker.Stage;
using UnityEditor;
using UnityEngine;

namespace Helltaker.Editor
{
    [CustomEditor(typeof(StageEditorContext))]
    public sealed class StageEditorContextEditor : UnityEditor.Editor
    {
        private StageEditorContext context;

        private void OnEnable()
        {
            context = (StageEditorContext)target;
        }

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EditorGUILayout.Space();

            if (GUILayout.Button("Refresh Background"))
            {
                Undo.RecordObject(
                    context.BackgroundRenderer,
                    "Refresh Stage Background"
                );

                context.RefreshBackground();

                if (context.BackgroundRenderer != null)
                {
                    EditorUtility.SetDirty(context.BackgroundRenderer);
                }
            }
        }

        private void OnSceneGUI()
        {
            StageData stageData = context.StageData;

            if (stageData == null)
            {
                return;
            }

            DrawGrid(stageData);
        }

        private static void DrawGrid(StageData stageData)
        {
            int width = stageData.Width;
            int height = stageData.Height;
            float cellSize = stageData.CellSize;
            Vector2 origin = stageData.Origin;

            if (width <= 0 || height <= 0 || cellSize <= 0f)
            {
                return;
            }

            Handles.color = new Color(0f, 1f, 0f, 0.65f);

            for (int y = 0; y <= height; y++)
            {
                Vector3 start = new Vector3(
                    origin.x,
                    origin.y + y * cellSize,
                    0f
                );

                Vector3 end = new Vector3(
                    origin.x + width * cellSize,
                    origin.y + y * cellSize,
                    0f
                );

                Handles.DrawLine(start, end);
            }

            for (int x = 0; x <= width; x++)
            {
                Vector3 start = new Vector3(
                    origin.x + x * cellSize,
                    origin.y,
                    0f
                );

                Vector3 end = new Vector3(
                    origin.x + x * cellSize,
                    origin.y + height * cellSize,
                    0f
                );

                Handles.DrawLine(start, end);
            }
        }
    }
}