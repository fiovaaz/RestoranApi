using Business.DTOs;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace RestaurantWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _service;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService service, ILogger<OrdersController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Tüm siparişleri listele
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var orders = await _service.GetAllOrdersAsync();
            return Ok(orders);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Siparişleri listelerken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Sipariş ID'sine göre sipariş getir
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var order = await _service.GetOrderByIdAsync(id);
            return Ok(order);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sipariş getirirken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Yeni sipariş oluştur
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateOrderDto createDto)
    {
        try
        {
            var order = await _service.CreateOrderAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = ((OrderDto)order).Id }, order);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Sipariş oluştururken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Günlük satış tutarını getir
    /// </summary>
    [HttpGet("daily-sales")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDailySales([FromQuery] DateTime date)
    {
        try
        {
            var sales = await _service.GetDailySalesAsync(date);
            return Ok(sales);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Günlük satış verisi getirirken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }
}
