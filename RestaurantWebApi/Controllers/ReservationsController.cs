using Business.DTOs;
using Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace RestaurantWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    private readonly IReservationService _service;
    private readonly ILogger<ReservationsController> _logger;

    public ReservationsController(IReservationService service, ILogger<ReservationsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// Tüm rezervasyonları listele
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var reservations = await _service.GetAllReservationsAsync();
            return Ok(reservations);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rezervasyonları listelerken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Rezervasyon ID'sine göre rezervasyon getir
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        try
        {
            var reservation = await _service.GetReservationByIdAsync(id);
            return Ok(reservation);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rezervasyon getirirken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Yeni rezervasyon oluştur
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateReservationDto createDto)
    {
        try
        {
            var reservation = await _service.CreateReservationAsync(createDto);
            return CreatedAtAction(nameof(GetById), new { id = ((ReservationDto)reservation).Id }, reservation);
        }
        catch (FluentValidation.ValidationException ex)
        {
            return BadRequest(new { errors = ex.Errors.Select(e => e.ErrorMessage) });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rezervasyon oluştururken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }

    /// <summary>
    /// Rezervasyonu iptal et
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            await _service.CancelReservationAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex.Message);
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Rezervasyon iptal edilirken hata oluştu.");
            return StatusCode(StatusCodes.Status500InternalServerError, new { message = "Bir hata oluştu." });
        }
    }
}
