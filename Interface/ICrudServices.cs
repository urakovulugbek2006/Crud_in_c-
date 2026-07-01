// using CrudAPI.Contracts;
using CrudAPI.Models;

namespace CrudAPI.Interface
{
    public interface ICrudServices
    {
        Task<IEnumerable<Crud>> GetAllAsync();
        Task<Crud> GetByIdAsync(Guid id);
        Task CreateAsync(CreateCrudRequest request);
        Task UpdateAsync(Guid id, UpdateCrudRequest request);
        Task DeleteAsync(Guid id);
        Task CreateCrudAsync(CreateCrudRequest request);
    }
}