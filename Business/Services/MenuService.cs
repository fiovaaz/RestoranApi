using AutoMapper;
using Business.DTOs;
using Core.Interfaces;
using DAL.Repositories;
using Entity.Models;
using FluentValidation;

namespace Business.Services;

public class MenuService : IMenuService
{
    private readonly IMenuItemRepository _repository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateMenuItemDto> _createValidator;
    private readonly IValidator<UpdateMenuItemDto> _updateValidator;

    public MenuService(IMenuItemRepository repository, IMapper mapper,
        IValidator<CreateMenuItemDto> createValidator, IValidator<UpdateMenuItemDto> updateValidator)
    {
        _repository = repository;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<dynamic> GetMenuItemByIdAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item == null)
            throw new KeyNotFoundException($"Menü ürünü ID {id} bulunamadı.");
        return _mapper.Map<MenuItemDto>(item);
    }

    public async Task<IEnumerable<dynamic>> GetAllMenuItemsAsync()
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<MenuItemDto>>(items);
    }

    public async Task<dynamic> CreateMenuItemAsync(dynamic createDto)
    {
        var dto = (CreateMenuItemDto)createDto;
        await _createValidator.ValidateAndThrowAsync(dto);

        var item = _mapper.Map<MenuItem>(dto);
        await _repository.AddAsync(item);
        await _repository.SaveChangesAsync();

        return _mapper.Map<MenuItemDto>(item);
    }

    public async Task UpdateMenuItemAsync(int id, dynamic updateDto)
    {
        var dto = (UpdateMenuItemDto)updateDto;
        await _updateValidator.ValidateAndThrowAsync(dto);

        var item = await _repository.GetByIdAsync(id);
        if (item == null)
            throw new KeyNotFoundException($"Menü ürünü ID {id} bulunamadı.");

        _mapper.Map(dto, item);
        await _repository.UpdateAsync(item);
        await _repository.SaveChangesAsync();
    }

    public async Task DeleteMenuItemAsync(int id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item == null)
            throw new KeyNotFoundException($"Menü ürünü ID {id} bulunamadı.");

        await _repository.DeleteAsync(item);
        await _repository.SaveChangesAsync();
    }
}
