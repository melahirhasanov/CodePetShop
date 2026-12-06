using Domain.Models;

namespace Repository.Data
{
    public class AppDbContext<T> where T : BaseEntity
    {
        private static readonly List<T> _datas = [];

        public List<T> Datas => _datas;
    }
}
