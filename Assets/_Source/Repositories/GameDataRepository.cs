// _Source/Repositories/GameDataRepository.cs
using System.Collections.Generic;
using System.Linq;
using _Source.Data;
using UnityEngine;

namespace _Source.Repositories
{
    public class GameDataRepository : IRepository<GameData>
    {
        private GameData _currentData;
        private bool _hasData = false;

        public IEnumerable<GameData> GetPool()
        {
            if (_hasData)
                return new List<GameData> { _currentData };
            return Enumerable.Empty<GameData>();
        }

        public void Create(GameData item)
        {
            _currentData = item;
            _hasData = true;
            // Debug.Log($"{GetType().Name} | Created: points={item.points}, playTime={item.playTime}");
        }

        public void Delete(GameData item)
        {
            _hasData = false;
            _currentData = null;
            // Debug.Log($"{GetType().Name} | Deleted");
        }

        public void Update(GameData item)
        {
            if (!_hasData)
                Create(item);
            else
            {
                _currentData = item;
                // Debug.Log($"{GetType().Name} | Updated: points={item.points}, playTime={item.playTime}");
            }
        }

        public GameData GetData()
        {
            if (_hasData && _currentData != null)
                return _currentData;
            var defaultData = new GameData(0, 0);
            // Debug.Log($"{GetType().Name} | Returning default data");
            return defaultData;
        }
    }
}