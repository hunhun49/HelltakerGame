using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Helltaker.Stage
{
    [CreateAssetMenu(
        fileName = "StageData",
        menuName = "Helltaker/Stage Data"
    )]

    public sealed class StageData : ScriptableObject
    {
        [Header("Background")]
        [SerializeField]
        private Sprite backgroundSprite;

        [Header("Grid")]
        [Min(1)]
        [SerializeField]
        private int width = 8;

        [Min(1)]
        [SerializeField]
        private int height = 8;

        [Min(0.01f)]
        [SerializeField]
        private float cellSize = 1f;

        [SerializeField]
        private Vector2 origin;

        public Sprite BackgroundSprite => backgroundSprite;

        public int Width => width;
        public int Height => height;

        public float CellSize => cellSize;

        public Vector2 Origin => origin;

        public bool IsInside(Vector2Int gridPosition)
        {
            return gridPosition.x >= 0
                && gridPosition.x < width
                && gridPosition.y >= 0
                && gridPosition.y < height;
        }

        public Vector3 GridToWorld(Vector2Int gridPosition)
        {
            float worldX = origin.x + (gridPosition.x + 0.5f) * cellSize;
            float worldY = origin.y + (gridPosition.y + 0.5f) * cellSize;

            return new Vector3(worldX, worldY, 0f);
        }

        public Vector2Int WorldToGrid(Vector3 worldPosition)
        {
            float localX = worldPosition.x - origin.x;
            float localY = worldPosition.y - origin.y;

            int gridX = Mathf.FloorToInt(localX / cellSize);
            int gridY = Mathf.FloorToInt(localY / cellSize);

            return new Vector2Int(gridX, gridY);
        }
    }
}
