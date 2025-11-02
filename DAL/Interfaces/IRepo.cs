using System.Collections.Generic;

namespace DAL.Interfaces
{
    public interface IRepo<T, ID, RET>
    {
        List<T> GetAll();
        T Get(ID id);
        RET Create(T obj);
        RET Update(T obj);
        RET Delete(ID id);
    }
}
