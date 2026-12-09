using System.Globalization;
using Domain.Models;
using Repository.Data;
using Repository.Helpers;
using Repository.Repositories.IRepositories;

namespace Repository.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository() : base(new AppDbContext<Category>())
        {
        }

        public List<Category> SearchByName(string text)
        {
            return GetAll()
                .Where(c => c.Name.ContainsText(text))
                .ToList();
        }

        public List<Category> SortByName()
        {
            var comparer = StringComparer.Create(new CultureInfo("az-Latn-AZ"), ignoreCase: true);

            return GetAll()
                .OrderBy(c => c.Name, comparer)
                .ToList();
        }

        public bool ExistsByName(string name, int? excludeId = null)
        {
            return GetAll().Any(c=>c.Id!=excludeId && c.Name.EqualsText(name));
        }

    }
}
