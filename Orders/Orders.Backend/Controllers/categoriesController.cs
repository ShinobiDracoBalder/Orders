using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Orders.Backend.Infrastructure.Interfaces;
using Orders.Shared.DTOs;
using Orders.Shared.Responses;
using System.Net;

namespace Orders.Backend.Controllers;

[Route("api/[controller]")]
[ApiController]
public class categoriesController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepository;

    public categoriesController(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }
    [HttpGet]
    public async Task<ActionResult> Get([FromQuery] PaginationDTO pagination)
    {
        var queryable = await _categoryRepository.GetAsync(pagination);

        if (!queryable.WasSuccess)
        {
            return Ok(queryable);
        }
        return Ok(queryable);
    }


    [HttpGet("totalPages")]
    public async Task<ActionResult> GetPages([FromQuery] PaginationDTO pagination)
    {
        var queryable = await _categoryRepository.GetAsync(pagination);

        var queryableCount = await _categoryRepository.GetTotalRecordsAsync(pagination);
        if (!queryable.WasSuccess)
        {
            return Ok(queryable);
        }

        double count = queryableCount.Result;
        double totalPages = Math.Ceiling(count / pagination.RecordsNumber);

        ActionResponse<object> response = new ActionResponse<object>
        {
            TotalPages = (int)totalPages,
            WasSuccess = true,
            StatusCode = (int)HttpStatusCode.OK
        };

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult> Get(int id)
    {
        var category = await _categoryRepository.GetAsync(id);
        if (!category.WasSuccess && category.StatusCode != (int)HttpStatusCode.OK)
        {
            return Ok(category);
        }

        return Ok(category);
    }


    [HttpPost]
    public async Task<ActionResult> Post(CategoryDTO category)
    {

        try
        {
            var categoryRepository = await _categoryRepository.AddAsync(category);
            return Ok(categoryRepository);
        }
        catch (Exception exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpPut]
    public async Task<ActionResult> Put(CategoryDTO category)
    {
        try
        {
            var categoryRepository = await _categoryRepository.UpdateAsync(category);

            if (!categoryRepository.WasSuccess)
            {
                return Ok(categoryRepository);
            }

            return Ok(category);
        }
        catch (DbUpdateException dbUpdateException)
        {
            if (dbUpdateException.InnerException!.Message.Contains("duplicate"))
            {
                return BadRequest("Ya existe un registro con el mismo nombre.");
            }
            else
            {
                return BadRequest(dbUpdateException.InnerException.Message);
            }
        }
        catch (Exception exception)
        {
            return BadRequest(exception.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var category = await _categoryRepository.GetDeleteAsync(id);
        if (!category.WasSuccess)
        {
            return NotFound(category);
        }
        //return NoContent();
        return Ok(category);
    }
}
