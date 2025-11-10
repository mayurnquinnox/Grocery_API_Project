using EasyGroceries.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EasyGroceries.Application.Interfaces;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<List<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
}
