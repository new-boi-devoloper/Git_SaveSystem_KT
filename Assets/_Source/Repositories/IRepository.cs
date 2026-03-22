using System.Collections.Generic;

namespace _Source.Data
{
    public interface IRepository<T>
    {
        IEnumerable<T> GetPool();
        public void Create(T item);
        public void Delete(T item);
        public void Update(T item);
    }
}