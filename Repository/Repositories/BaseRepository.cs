using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext<T> _context;
        private static int IdCount = 1;

        public BaseRepository(AppDbContext<T> context)
        {
            _context = context;
        }

        public void Create(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            entity.Id = IdCount++;
            _context.Datas.Add(entity);
        }

        public void Update(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            var index = _context.Datas.FindIndex(x => x.Id == entity.Id);
            if (index != -1)
                _context.Datas[index] = entity;
        }

        public void Delete(T entity)
        {
            ArgumentNullException.ThrowIfNull(entity);

            _context.Datas.Remove(entity);
        }

        public void DeleteById(int id)
        {
            var data = GetById(id);
            if (data is not null)
                _context.Datas.Remove(data);
        }

        public T? GetById(int id)
        {
            return _context.Datas.FirstOrDefault(x => x.Id == id);
        }

        public List<T> GetAll()
        {
            return _context.Datas.ToList();
        }
    }
}
