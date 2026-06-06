using AutoMapper;
using Business.DTOs;
using Core.Interfaces;
using DAL.Repositories;
using Entity.Models;
using FluentValidation;

namespace Business.Services;

public class ReservationService : IReservationService
{
    private readonly IReservationRepository _reservationRepository;
    private readonly ITableRepository _tableRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateReservationDto> _validator;

    public ReservationService(IReservationRepository reservationRepository, ITableRepository tableRepository,
        IMapper mapper, IValidator<CreateReservationDto> validator)
    {
        _reservationRepository = reservationRepository;
        _tableRepository = tableRepository;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<dynamic> GetReservationByIdAsync(int id)
    {
        var reservation = await _reservationRepository.GetReservationWithDetailsAsync(id);
        if (reservation == null)
            throw new KeyNotFoundException($"Rezervasyon ID {id} bulunamadı.");
        return _mapper.Map<ReservationDto>(reservation);
    }

    public async Task<IEnumerable<dynamic>> GetAllReservationsAsync()
    {
        var reservations = await _reservationRepository.GetAllAsync();
        var reservationsWithDetails = new List<ReservationDto>();

        foreach (var reservation in reservations)
        {
            var detailedReservation = await _reservationRepository.GetReservationWithDetailsAsync(reservation.Id);
            if (detailedReservation != null)
                reservationsWithDetails.Add(_mapper.Map<ReservationDto>(detailedReservation));
        }

        return reservationsWithDetails;
    }

    public async Task<dynamic> CreateReservationAsync(dynamic createDto)
    {
        var dto = (CreateReservationDto)createDto;
        await _validator.ValidateAndThrowAsync(dto);

        // Masanın var olduğunu kontrol et
        var table = await _tableRepository.GetByIdAsync(dto.TableId);
        if (table == null)
            throw new KeyNotFoundException($"Masa ID {dto.TableId} bulunamadı.");

        // Aynı tarih ve saatte zaten rezervasyon var mı kontrol et
        var existingReservations = await _reservationRepository.GetTableReservationsAsync(dto.TableId, dto.ReservationDate);
        if (existingReservations.Any())
            throw new InvalidOperationException($"Masa {dto.TableId} bu tarih ve saatte zaten rezerve edilmiş.");

        var reservation = _mapper.Map<Reservation>(dto);
        await _reservationRepository.AddAsync(reservation);
        await _reservationRepository.SaveChangesAsync();

        // Masa durumunu güncelle: bu tarihte başka rezervasyon varsa IsReserved = true
        var allReservationsForDay = await _reservationRepository.GetTableReservationsByDateAsync(dto.TableId, dto.ReservationDate);
        table.IsReserved = allReservationsForDay.Any();
        await _tableRepository.UpdateAsync(table);
        await _tableRepository.SaveChangesAsync();

        return _mapper.Map<ReservationDto>(reservation);
    }

    public async Task CancelReservationAsync(int id)
    {
        var reservation = await _reservationRepository.GetByIdAsync(id);
        if (reservation == null)
            throw new KeyNotFoundException($"Rezervasyon ID {id} bulunamadı.");

        int tableId = reservation.TableId;
        DateTime reservationDate = reservation.ReservationDate;

        await _reservationRepository.DeleteAsync(reservation);
        await _reservationRepository.SaveChangesAsync();

        // Bu masanın bu tarihinde başka rezervasyon var mı kontrol et
        var remainingReservations = await _reservationRepository.GetTableReservationsByDateAsync(tableId, reservationDate);

        var table = await _tableRepository.GetByIdAsync(tableId);
        if (table != null)
        {
            // Eğer bu tarihte başka rezervasyon yoksa masa serbest
            table.IsReserved = remainingReservations.Any();
            await _tableRepository.UpdateAsync(table);
            await _tableRepository.SaveChangesAsync();
        }
    }
}
