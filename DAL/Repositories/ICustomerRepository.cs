using Core.Interfaces;
using Entity.Models;

namespace DAL.Repositories;

public interface ICustomerRepository : IRepository<Customer>
{
    Task<Customer?> GetCustomerWithReservationsAsync(int customerId);
    Task<Customer?> GetCustomerWithOrdersAsync(int customerId);
}
