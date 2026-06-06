using Business.DTOs;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace RestaurantWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;
    private readonly ILogger<CustomersController> _logger;

    public CustomersController(ICustomerService service, ILogger<CustomersController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Tüm müşterileri listele
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var customers = await _service.GetAllCustomersAsync();
            return Ok(customers);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Müşterileri listelerken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Müşteri ID'sine göre müşteri getir
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var customer = await _service.GetCustomerByIdAsync(id);
            return Ok(customer);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Müşteri getirirken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Yeni müşteri ekle
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateCustomerDto createDto)
    {
        try
        {
            var customer = await _service.CreateCustomerAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = ((CustomerDto)customer).Id }, customer);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Müşteri oluştururken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Müşteri bilgilerini güncelle
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerDto updateDto)
    {
        try
        {
            await _service.UpdateCustomerAsync(id, updateDto);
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
            _logger.LogError(ex, "Müşteri güncellerken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Müşteri sil
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _service.DeleteCustomerAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Müşteri silerken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }
}
