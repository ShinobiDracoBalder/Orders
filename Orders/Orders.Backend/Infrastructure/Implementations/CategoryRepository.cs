using Azure;
using Microsoft.EntityFrameworkCore;
using Orders.Backend.Data;
using Orders.Backend.Helpers;
using Orders.Backend.Infrastructure.Interfaces;
using Orders.Shared.DTOs;
using Orders.Shared.Entites;
using Orders.Shared.Responses;
using System.Net;

namespace Orders.Backend.Infrastructure.Implementations;

public class CategoryRepository : ICategoryRepository
{
    private readonly ILogger<CategoryRepository> _logger;
    private readonly DataContext _dataContext;

    public CategoryRepository(ILogger<CategoryRepository> logger, DataContext dataContext)
    {
        _logger = logger;
        _dataContext = dataContext;
    }

    public async Task<ActionResponse<Category>> AddAsync(CategoryDTO categoryDTO)
    {

        Category category = new Category
        {
            Name = categoryDTO.Name,
        };

        _dataContext.Add(category);
        try
        {
            await _dataContext.SaveChangesAsync();

            return new ActionResponse<Category>
            {
                WasSuccess = true,
                StatusCode = (int)HttpStatusCode.OK,
            };
        }
        catch (DbUpdateException dbUpdateException)
        {
            if (dbUpdateException.InnerException!.Message.Contains("duplicate"))
            {
                return new ActionResponse<Category>
                {
                    WasSuccess = false,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = "Ya existe un registro con el mismo nombre."
                };
            }
            else
            {
                return new ActionResponse<Category>
                {
                    WasSuccess = false,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = dbUpdateException.InnerException.Message
                };
            }
        }
        catch (Exception exception)
        {
            return new ActionResponse<Category>
            {
                WasSuccess = false,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = exception.Message
            };
        }
    }

    public async Task<ActionResponse<Category>> GetAsync(int id)
    {
        try
        {
            var category = await _dataContext.Categories
                //.Include(c => c.ProductCategories)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
            {
                return new ActionResponse<Category>
                {
                    WasSuccess = false,
                    Message = "ERR001",
                    StatusCode = (int)HttpStatusCode.NotFound,
                };
            }

            return new ActionResponse<Category>
            {
                WasSuccess = true,
                StatusCode = (int)HttpStatusCode.OK,
                Result = category
            };
        }
        catch (Exception ex)
        {
            return new ActionResponse<Category>
            {
                WasSuccess = false,
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Message = ex.Message,
            };
        }
    }

    public async Task<ActionResponse<IEnumerable<Category>>> GetAsync()
    {
        try
        {
            var categories = await _dataContext.Categories
               //.Include(c => c.ProductCategories)
               .OrderBy(c => c.Name)
               .ToListAsync();

            if (categories.Count == 0)
            {
                return new ActionResponse<IEnumerable<Category>>
                {
                    WasSuccess = false,
                    StatusCode = (int)HttpStatusCode.NotFound,

                };
            }

            return new ActionResponse<IEnumerable<Category>>
            {
                WasSuccess = true,
                StatusCode = (int)HttpStatusCode.OK,
                Result = categories
            };
        }
        catch (Exception ex)
        {
            return new ActionResponse<IEnumerable<Category>>
            {
                WasSuccess = false,
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Message = ex.Message,
            };
        }
    }

    public async Task<ActionResponse<IEnumerable<Category>>> GetAsync(PaginationDTO pagination)
    {
        try
        {
            var queryable = _dataContext.Categories
           //.Include(x => x.ProductCategories)
           .AsQueryable();

            if (!await queryable.AnyAsync())
            {
                return new ActionResponse<IEnumerable<Category>>
                {
                    WasSuccess = false,
                    StatusCode = (int)HttpStatusCode.NotFound,
                };
            }

            if (!string.IsNullOrWhiteSpace(pagination.Filter))
            {
                queryable = queryable.Where(x => x.Name.ToLower().Contains(pagination.Filter.ToLower()));
            }

            return new ActionResponse<IEnumerable<Category>>
            {
                WasSuccess = true,
                Result = await queryable
                    .OrderBy(x => x.Name)
                    .Paginate(pagination)
                    .ToListAsync()
            };
        }
        catch (Exception ex)
        {

            return new ActionResponse<IEnumerable<Category>>
            {
                WasSuccess = false,
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Message = ex.Message,
            };
        }
    }

    public async Task<ActionResponse<List<Category>>> GetComboAsync()
    {
        try
        {
            _logger.LogInformation("Inicio del método GetComboAsync.");

            var categories = await _dataContext.Categories.ToListAsync();

            _logger.LogInformation($"Se recuperaron {categories.Count} categorías.");

            return new ActionResponse<List<Category>>
            {
                WasSuccess = true,
                StatusCode = (int)HttpStatusCode.OK,
                Message = "Listado de categorías obtenido correctamente.",
                Result = categories
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener la lista de categorías.");

            return new ActionResponse<List<Category>>
            {
                WasSuccess = false,
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Message = "Ocurrió un error interno al obtener las categorías.",
                Result = null
            };
        }
    }
    public Task<ActionResponse<Category>> GetDeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination)
    {
        try
        {
            var queryable = _dataContext.Countries.AsQueryable();

            if (!await queryable.AnyAsync())
            {
                return new ActionResponse<int>
                {
                    WasSuccess = false,
                    Result = (int)0,
                    StatusCode = (int)HttpStatusCode.NotFound,
                };
            }

            if (!string.IsNullOrWhiteSpace(pagination.Filter))
            {
                queryable = queryable.Where(x => x.Name.ToLower().Contains(pagination.Filter.ToLower()));
            }

            double count = await queryable.CountAsync();
            return new ActionResponse<int>
            {
                WasSuccess = true,
                Result = (int)count
            };
        }
        catch (Exception ex)
        {
            return new ActionResponse<int>
            {
                WasSuccess = false,
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Message = ex.Message,
                Result = (int)-1
            };
        }
    }

    public async Task<ActionResponse<Category>> UpdateAsync(CategoryDTO categoryDTO)
    {
        try
        {

            var _category = await _dataContext.Categories.FirstOrDefaultAsync(c => c.Id.Equals(categoryDTO.Id));
            if (_category == null)
            {
                return new ActionResponse<Category>
                {
                    WasSuccess = false,
                    StatusCode = (int)HttpStatusCode.NotFound,
                    Message = "No existe un registro con el mismo nombre."
                };
            }
            _category!.Name = categoryDTO.Name;
            _dataContext.Update(_category);

            await _dataContext.SaveChangesAsync();
            return new ActionResponse<Category>
            {
                WasSuccess = true,
                StatusCode = (int)HttpStatusCode.OK,
                Result = _category
            };
        }
        catch (DbUpdateException dbUpdateException)
        {
            if (dbUpdateException.InnerException!.Message.Contains("duplicate"))
            {
                return new ActionResponse<Category>
                {
                    WasSuccess = false,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = "Ya existe un registro con el mismo nombre."
                };
            }
            else
            {
                return new ActionResponse<Category>
                {
                    WasSuccess = false,
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = dbUpdateException.InnerException.Message
                };
            }
        }
        catch (Exception exception)
        {
            return new ActionResponse<Category>
            {
                WasSuccess = false,
                StatusCode = (int)HttpStatusCode.BadRequest,
                Message = exception.Message
            };
        }
    }

    Task<IEnumerable<Category>> ICategoryRepository.GetComboAsync()
    {
        throw new NotImplementedException();
    }
}
