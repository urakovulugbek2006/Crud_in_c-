using Microsoft.AspNetCore.Mvc;
// using CrudAPI.Contracts;
using CrudAPI.Interface;

namespace CrudAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CrudController : ControllerBase
    {
        private readonly ICrudServices _crudServices;

        public CrudController(ICrudServices crudServices)
        {
            _crudServices = crudServices;
        }



        [HttpPost]
        public async Task<IActionResult> CreateTodoAsync(CreateCrudRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _crudServices.CreateCrudAsync(request);
                return Ok(new { message = "Blog post successfully created" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the  crating Todo Item", error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            try
            {
                var todo = await _crudServices.GetAllAsync();
                if (todo == null || !todo.Any())
                {
                    return Ok(new { message = "No Todo Items  found" });
                }
                return Ok(new { message = "Successfully retrieved all blog posts", data = todo });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving all Tood it posts", error = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(Guid id)
        {
            try
            {
                var crud = await _crudServices.GetByIdAsync(id);
                if (crud == null)
                {
                    return NotFound(new { message = $"Crud with ID {id} not found." });
                }
                return Ok(new { message = "Successfully retrieved the Crud item with Id {id}", data = crud });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the Crud item with Id {id}", error = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCrudAsync(Guid id, UpdateCrudRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var crud = await _crudServices.GetByIdAsync(id);
                if (crud == null)
                {
                    return NotFound(new { message = $"Crud with ID {id} not found." });
                }

                await _crudServices.UpdateAsync(id, request);
                return Ok(new { message = "Successfully updated the Crud item with Id {id}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the Crud item with Id {id}", error = ex.Message });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCrudAsync(Guid id)
        {
            try
            {
                await _crudServices.DeleteAsync(id);
                return Ok(new { message = "Successfully deleted the Crud item with Id {id}" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the Crud item with Id {id}", error = ex.Message });
            }
        }

    }
}