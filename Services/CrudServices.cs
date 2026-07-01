using AutoMapper;
using Microsoft.EntityFrameworkCore;
using CrudAPI.AppDataContext;
// using CrudAPI.Contracts;
using CrudAPI.Interface;
using CrudAPI.Models;

namespace CrudAPI.Services
{
    public class CrudServices : ICrudServices
    {
        private readonly CrudDbContext _context;
        private readonly ILogger<CrudServices> _logger;
        private readonly IMapper _mapper;

        public CrudServices(CrudDbContext context, ILogger<CrudServices> logger, IMapper mapper)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
        }

        public async Task CreateCrudAsync(CreateCrudRequest request)
        {
            try
            {
                var crud = _mapper.Map<Crud>(request);
                crud.CreatedAt = DateTime.Now;
                _context.Cruds.Add(crud);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while creating the Crud.");
                throw new Exception("An error occurred while creating the Crud.", ex);
            }
        }

        public async Task<IEnumerable<Crud>> GetAllAsync()
        {
            var crud = await _context.Cruds.ToListAsync();
            if (crud == null)
            {
                throw new Exception(" No Crud items found");
            }
            return crud;

        }

        public async Task<Crud> GetByIdAsync(Guid id)
        {
            var crud = await _context.Cruds.FindAsync(id);
            if (crud == null)
            {
                throw new KeyNotFoundException($"Crud with ID {id} not found.");
            }
            return crud;
        }

        public Task CreateAsync(CreateCrudRequest request)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateAsync(Guid id, UpdateCrudRequest request)
        {
            try
            {
                var crud = await _context.Cruds.FindAsync(id);
                if (crud == null)
                {
                    throw new KeyNotFoundException($"Crud with ID {id} not found.");
                }

                if (request.Name != null)
                {
                    crud.Name = request.Name;
                }

                if (request.Surname != null)
                {
                    crud.Surname = request.Surname;
                }

                crud.UpdatedAt = DateTime.Now;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while updating the Crud with id {Id}.", id);
                throw;
            }
        }

        public async Task DeleteAsync(Guid id)
        {
            var crud = await _context.Cruds.FindAsync(id);
            if (crud != null)
            {
                _context.Cruds.Remove(crud);
                await _context.SaveChangesAsync();
            }
            else
            {
                throw new Exception($"Crud with ID {id} not found.");
            }
        }
    }
}