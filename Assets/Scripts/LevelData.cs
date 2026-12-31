using System;
using UnityEngine;

namespace LatTheGhep3
{
    [Serializable]
    public class LevelConfig
    {
        public int levelNumber;
        public string levelName;
        public int rows;
        public int cols;
        public int tileTypeCount;
        public int tilesPerType;
        public float timeLimitSeconds;
        public int flipLimit;
        public int[] tileSpriteIndices;

        public int TotalTiles => tileTypeCount * tilesPerType;

        public static LevelConfig[] CreateDefaultLevels()
        {
            return new LevelConfig[]
            {
                new LevelConfig
                {
                    levelNumber = 1,
                    levelName = "Màn 1",
                    rows = 4,
                    cols = 6,
                    tileTypeCount = 4,
                    tilesPerType = 6,
                    timeLimitSeconds = 120f, // 02:00 cho 24 thẻ (4 loại × 6)
                    flipLimit = 48,          // 2.00× số thẻ
                    tileSpriteIndices = new int[] { 0, 1, 2, 3 }
                },
                new LevelConfig
                {
                    levelNumber = 2,
                    levelName = "Màn 2",
                    rows = 4,
                    cols = 9,
                    tileTypeCount = 6,
                    tilesPerType = 6,
                    timeLimitSeconds = 150f, // 02:30 cho 36 thẻ (6 loại × 6)
                    flipLimit = 66,          // 1.83× số thẻ
                    tileSpriteIndices = new int[] { 0, 1, 2, 3, 4, 5 }
                },
                new LevelConfig
                {
                    levelNumber = 3,
                    levelName = "Màn 3",
                    rows = 4,
                    cols = 12,
                    tileTypeCount = 8,
                    tilesPerType = 6,
                    timeLimitSeconds = 180f, // 03:00 cho 48 thẻ (8 loại × 6)
                    flipLimit = 80,          // 1.67× số thẻ
                    tileSpriteIndices = new int[] { 0, 1, 2, 3, 4, 5, 6, 7 }
                },
                new LevelConfig
                {
                    levelNumber = 4,
                    levelName = "Màn 4",
                    rows = 5,
                    cols = 12,
                    tileTypeCount = 10,
                    tilesPerType = 6,
                    timeLimitSeconds = 210f, // 03:30 cho 60 thẻ (10 loại × 6)
                    flipLimit = 96,          // 1.60× số thẻ
                    tileSpriteIndices = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }
                },
                new LevelConfig
                {
                    levelNumber = 5,
                    levelName = "Màn 5",
                    rows = 6,
                    cols = 12,
                    tileTypeCount = 12,
                    tilesPerType = 6,
                    timeLimitSeconds = 240f, // 04:00 cho 72 thẻ (12 loại × 6 - đủ toàn bộ tile)
                    flipLimit = 108,         // 1.50× số thẻ
                    tileSpriteIndices = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 }
                }
            };
        }
    }
}
