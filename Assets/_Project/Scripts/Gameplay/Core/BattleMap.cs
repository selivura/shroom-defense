using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ShroomDefense.Gameplay
{
    public class BattleMap : MonoBehaviour
    {
        /// <summary>
        /// Each row has columns. Negative index columns are player cells, positive - enemy.
        /// </summary>
        public List<Row> Rows = new() { new(), new(), new() };
        public Vector2 UnitWorldDistance = new(1.1f, 1.1f);

        public float _distanceFromCenter = 1.1f;

        public Vector2 Offset = new Vector2(0, 3);

        public Vector2Int MinBounds = new(-5, 0);
        public Vector2Int MaxBounds = new(5, 2);

        [SerializeField] private MapWorldCell _mapWorldCellPrefab;

        public void GenerateMap()
        {
            int boundSizeX = MaxBounds.x - MinBounds.x + 1;
            int boundSizeY = MaxBounds.y - MinBounds.y + 1;
            for (int x = 0; x < boundSizeX; x++)
            {
                var posX = MinBounds.x + x;
                if(posX == 0)
                {
                    continue;
                }
                for (int y = 0; y < boundSizeY; y++)
                {
                    var posY = MinBounds.y + y;
                    var cell = Instantiate(_mapWorldCellPrefab, MapToWorldPos(new Vector2Int(posX, posY)), Quaternion.identity, transform);
                    cell.MapPosition = new Vector2Int(posX, posY);
                }
            }
        }

        public void PlaceUnitAt(Vector2Int coordinates, Unit unit)
        {
            if(!ValidatePosition(coordinates))
            {
                throw new InvalidOperationException($"Coordinates {coordinates} are not in scope of the current map");
            }
            var row = Rows[coordinates.y];
            if (row.Units.ContainsKey(coordinates.x))
            {
                Debug.LogWarning("Tried to place unit in cell where another unit already sits");
                return;
            }
            row.Units[coordinates.x] = unit;

            unit.transform.position = MapToWorldPos(new Vector2Int(coordinates.x, coordinates.y));
        }

        public bool ClearCell(Vector2Int position)
        {
            return Rows[position.y].Units.Remove(position.x);
        }
        public bool IsOccupied(Vector2Int position)
        {
            return Rows[position.y].Units.ContainsKey(position.x);
        }
        public bool ValidatePosition(Vector2Int coordinates)
        {
            if (coordinates.x == 0)
            {
                return false;
            }
            if (coordinates.y < 0 || coordinates.y >= Rows.Count)
            {
                return false;
            }
            return true;
        }

        public int DeadPlayerUnitsCount { get; private set; } = 0;
        public int DeadEnemyUnitsCount { get; private set; } = 0;
        public int TotalVictimsCount { get; private set; } = 0;
        public void OnUnitDied(Vector2Int position)
        {
            if (position.x < 0) DeadPlayerUnitsCount++;
            else if (position.x > 0) DeadEnemyUnitsCount++;
        }

        public void RegisterVictim()
        {
            TotalVictimsCount++;
        }

        private void OnDrawGizmosSelected()
        {
            // Draw squares for cell positions
            Gizmos.color = Color.blue;

            int boundSizeX = MaxBounds.x - MinBounds.x + 1;
            int boundSizeY = MaxBounds.y - MinBounds.y + 1;
            for (int x = 0; x < boundSizeX; x++)
            {
                var posX = MinBounds.x + x;
                if (posX == 0)
                {
                    continue;
                }
                for (int y = 0; y < boundSizeY; y++)
                {
                    var posY = MinBounds.y + y;
                    Gizmos.DrawWireCube(MapToWorldPos(new Vector2Int(posX, posY)), new Vector2(1.5f,1.5f));
                    
                }
            }
        }

        public Vector2 MapToWorldPos(Vector2Int world)
        {
            return new Vector2(
                Offset.x
                + transform.position.x
                + _distanceFromCenter * Mathf.Sign(world.x)
                + world.x * UnitWorldDistance.x,
                Offset.y
                + transform.position.y
                + -world.y * UnitWorldDistance.y);
        }
    }

    [Serializable]
    public class Row
    {
        [SerializeField] public Dictionary<int, Unit> Units = new();
    }
}
