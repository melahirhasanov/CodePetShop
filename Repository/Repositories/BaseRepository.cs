

using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext<T> _context;
        public int Count=1;

        public BaseRepository(AppDbContext<T> context)
        {
            _context = new AppDbContext<T>();

        }

        public void Create(T entity)
        {
            if (entity is null) throw new NullReferenceException();
            entity.Id = Count;
            _context._datas.Add(entity);
            Count++;

        }

        public void  Delete()
        {

          _context._datas.Clear();
        }

        public T Delete(T entity)
        {
            throw new NotImplementedException();
        }

        public void DeleteById(int id)
        {
            var data = _context._datas.FirstOrDefault(x => x.Id == id);
            _context._datas.Remove(data);
        }

        public List<T> GetAll()
        {
           return _context._datas.ToList();

        }

        public T GetById(int id)
        {
            var data = _context._datas.FirstOrDefault(x => x.Id == id);
            return data;
        }

        public void Update(T entity)
        {
            throw new NotImplementedException();
        }
    }
}
