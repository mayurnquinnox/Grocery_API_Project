using EasyGroceries.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyGroceries.Application.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
}
