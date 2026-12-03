

using Domain.Models;

namespace Repository.Repositories.IRepositories
{

    public  interface IBaseRepository<T> where T : BaseEntity
    {
        void Create(T entity);

        void Update(T entity);

        T Delete(T entity);

        void DeleteById(int id);

        T GetById(int id);

        List<T> GetAll();

    }
}
