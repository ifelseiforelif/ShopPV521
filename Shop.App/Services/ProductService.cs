using Microsoft.EntityFrameworkCore;
using Shop.App.Data;
using Shop.App.Repositories;
using Shop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.App.Services;

public class ProductService(ProductRepository _repository)
{
   public ICollection<Product> GetAllProducts()
    {
        return _repository.GetProducts();
    }
}
