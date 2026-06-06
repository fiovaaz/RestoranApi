using AutoMapper;
using Business.DTOs;
using Core.Interfaces;
using DAL.Repositories;
using Entity.Models;
using FluentValidation;

namespace Business.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateCustomerDto> _createValidator;
    private readonly IValidator<UpdateCustomerDto> _updateValidator;

    public CustomerService(ICustomerRepository repository, IMapper mapper, 
        IValidator<CreateCustomerDto> createValidator, IValidator<UpdateCustomerDto> updateValidator)
    {
        _repository = repository;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<dynamic> GetCustomerByIdAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);
        if (customer == null)
            throw new KeyNotFoundException($"Müşteri ID {id} bulunamadı.");
        return _mapper.Map<CustomerDto>(customer);
    }

    public async Task<IEnumerable<dynamic>> GetAllCustomersAsync()
    {
        var customers = await _repository.GetAllAsync();
        return _mapper.Map<List<CustomerDto>>(customers);
    }

    public async Task<dynamic> CreateCustomerAsync(dynamic createDto)
    {
        var dto = (CreateCustomerDto)createDto;
        await _createValidator.ValidateAndThrowAsync(dto);

        var customer = _mapper.Map<Customer>(dto);
        await _repository.AddAsync(customer);
        await _repository.SaveChangesAsync();

        return _mapper.Map<CustomerDto>(customer);
    }

    public async Task UpdateCustomerAsync(int id, dynamic updateDto)
    {
        var dto = (UpdateCustomerDto)updateDto;
        await _updateValidator.ValidateAndThrowAsync(dto);

        var customer = await _repository.GetByIdAsync(id);
        if (customer == null)
            throw new KeyNotFoundException($"Müşteri ID {id} bulunamadı.");

        _mapper.Map(dto, customer);
        await _repository.UpdateAsync(customer);
        await _repository.SaveChangesAsync();
    }

    public async Task DeleteCustomerAsync(int id)
    {
        var customer = await _repository.GetByIdAsync(id);
        if (customer == null)
            throw new KeyNotFoundException($"Müşteri ID {id} bulunamadı.");

        await _repository.DeleteAsync(customer);
        await _repository.SaveChangesAsync();
    }
}
