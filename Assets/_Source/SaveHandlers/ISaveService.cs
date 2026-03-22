// Интерфейс для сервиса сохранения

using _Source.Data;

namespace _Source.SaveHandlers
{
    public interface ISaveService
    {
        bool Save(GameData data, string path = null);
        GameData Load(string path = null);
        void Reset();
    }
}