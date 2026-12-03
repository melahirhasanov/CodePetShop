using Domain.Models;
using Repository.Data;
using Repository.Repositories.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{
    public class ProductRepository : BaseRepository<Product>, IProductsRepository
    {
        public ProductRepository(AppDbContext<Product> context) : base(context)
        {
        }

    }
}
