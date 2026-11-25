using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using Orders.Core.Constants;
using Orders.Core.Dtos;
using Orders.Core.Resources;
using Orders.Core.ViewModels;
using Orders.Infrastructure.Services.Categories;

namespace Orders.API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class CategoryController : BaseController
    {
        private readonly ICategoryService _categoryService;
        private readonly IStringLocalizer<Messages> _localizedMessages;
        public CategoryController(ICategoryService categoryService, IStringLocalizer<Messages> localizedMessages)
        {
            _categoryService = categoryService;
            _localizedMessages = localizedMessages;
        }

        [HttpGet]
        public async Task<ActionResult> GetAll(string? serachkey = null)
        {
            var categories =await _categoryService.GetAll(serachkey);
            return Ok(GetResponse(categories, _localizedMessages[MessagesKey.WelcomeMessage]));

        }

        [HttpGet]
        public async Task<ActionResult> Get(int id)
        {
            var category =await _categoryService.Get(id);
            return Ok(GetResponse(category));
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateCategoryDto dto)
        {
            var savedId =await _categoryService.Create(dto);
            return Ok(GetResponse(savedId));
        }

        [HttpPut]
        public async Task<ActionResult> Update(UpdateCategoryDto dto)
        {
            var savedId =await _categoryService.Update(dto);
            return Ok(GetResponse(savedId));
        }

        [HttpDelete]
        public async Task<ActionResult> Delete(int id)
        {
            var deletedId = await _categoryService.Delete(id);
            return Ok(GetResponse(deletedId));
        }

    }
}
