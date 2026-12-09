using Domain.Models;

namespace Repository.Repositories.IRepositories
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        List<Category> SearchByName(string text);

        List<Category> SortByName();

        public bool ExistsByName(string name, int? excludeId=null);
        
       
    }
}
