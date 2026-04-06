using Code_Pulse.Data;
using Code_Pulse.Interface;
using Code_Pulse.Models.Domain;
using Code_Pulse.Models.DTOs.Categories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Code_Pulse.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _repository;
        public CategoriesController(ICategoryRepository repository)
        {
            _repository = repository;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCagetegory(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                UrlHanle = dto.UrlHanle,
            };

            await _repository.CreateAsync(category);

            var response = new ReadCategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                UrlHanle = category.UrlHanle,
            };

            return Ok(response);
        }
    }
}
