// _Source/Data/GameData.cs
using System;

namespace _Source.Data
{
    [Serializable]
    public class GameData
    {
        public int points;
        public float playTime;

        public GameData(int points, float playTime)
        {
            this.points = points;
            this.playTime = playTime;
        }
    }
}