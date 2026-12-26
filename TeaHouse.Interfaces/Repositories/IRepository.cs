using System.Collections.Generic;

namespace TeaHouse.Interfaces.Repositories
{
    // базовый репозиторий с CRUD-операциями
    public interface IRepository<T>
    {
        // получить все записи
        IEnumerable<T> GetAll();

        // получить запись по id
        T GetById(int id);

        // создать запись
        void Create(T item);

        // обновить запись
        void Update(T item);

        // удалить запись по id
        void Delete(int id);
    }
}