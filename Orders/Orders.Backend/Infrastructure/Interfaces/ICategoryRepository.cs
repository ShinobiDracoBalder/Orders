using Orders.Shared.DTOs;
using Orders.Shared.Entites;
using Orders.Shared.Responses;

namespace Orders.Backend.Infrastructure.Interfaces;

public interface ICategoryRepository
{
    Task<ActionResponse<Category>> GetAsync(int id);

    Task<ActionResponse<IEnumerable<Category>>> GetAsync();

    Task<ActionResponse<IEnumerable<Category>>> GetAsync(PaginationDTO pagination);

    Task<ActionResponse<int>> GetTotalRecordsAsync(PaginationDTO pagination);

    Task<IEnumerable<Category>> GetComboAsync();

    Task<ActionResponse<Category>> AddAsync(CategoryDTO categoryDTO);

    Task<ActionResponse<Category>> UpdateAsync(CategoryDTO categoryDTO);

    Task<ActionResponse<Category>> GetDeleteAsync(int id);

}
