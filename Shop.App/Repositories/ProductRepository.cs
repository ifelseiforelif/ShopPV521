using Microsoft.EntityFrameworkCore;
using Shop.App.Data;
using Shop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.App.Repositories;

public class ProductRepository(ShopDbContext _context)
{
    public ICollection<Product> GetProducts()
    {
     
        return _context.Products.Include(p => p.CategoryProducts)
            .ThenInclude(cp => cp.Category)
            .ToList();
    }
}
