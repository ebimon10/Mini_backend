using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniShop.Models.DTOs;
using MiniShop.Service.Interfaces;

namespace MiniShop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _service;
    private readonly IWebHostEnvironment _env;

    public ProductsController(IProductService service, IWebHostEnvironment env)
    {
        _service = service;
        _env = env;
    }

    private string WebRootPath =>
        _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");

    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll([FromQuery] int? categoryId)
        => Ok(await _service.GetAllAsync(categoryId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id)
        => Ok(await _service.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductDto>> Create(CreateProductDto dto)
    {
        var created = await _service.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.ProductId },
            created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductDto>> Update(int id, UpdateProductDto dto)
        => Ok(await _service.UpdateAsync(id, dto));

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id, WebRootPath);

        return NoContent();
    }

    [HttpPost("{id:int}/images")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<List<ProductImageDto>>> UploadImages(
        int id,
        [FromForm] IFormFileCollection files)
    {
        var result = await _service.UploadImagesAsync(id, files, WebRootPath);

        return StatusCode(StatusCodes.Status201Created, result);
    }

    [HttpDelete("{id:int}/images/{imageId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteImage(int id, int imageId)
    {
        await _service.DeleteImageAsync(id, imageId, WebRootPath);

        return NoContent();
    }
}