using Business.DTOs;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace RestaurantWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MenuController : ControllerBase
{
    private readonly IMenuService _service;
    private readonly ILogger<MenuController> _logger;

    public MenuController(IMenuService service, ILogger<MenuController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Tüm menü ürünlerini listele
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var items = await _service.GetAllMenuItemsAsync();
            return Ok(items);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Menü ürünlerini listelerken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Menü ürünü ID'sine göre getir
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var item = await _service.GetMenuItemByIdAsync(id);
            return Ok(item);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Menü ürünü getirirken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Yeni menü ürünü ekle
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateMenuItemDto createDto)
    {
        try
        {
            var item = await _service.CreateMenuItemAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = ((MenuItemDto)item).Id }, item);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Menü ürünü oluştururken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Menü ürünü güncelle
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateMenuItemDto updateDto)
    {
        try
        {
            await _service.UpdateMenuItemAsync(id, updateDto);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Menü ürünü güncellerken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Menü ürünü sil
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.DeleteMenuItemAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Menü ürünü silerken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }
}
