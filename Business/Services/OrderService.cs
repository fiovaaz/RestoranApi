using AutoMapper;
using Business.DTOs;
using Core.Interfaces;
using DAL.Repositories;
using Entity.Models;
using FluentValidation;

namespace Business.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMenuItemRepository _menuItemRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateOrderDto> _validator;

    public OrderService(IOrderRepository orderRepository, IMenuItemRepository menuItemRepository,
        IMapper mapper, IValidator<CreateOrderDto> validator)
    {
        _orderRepository = orderRepository;
        _menuItemRepository = menuItemRepository;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<dynamic> GetOrderByIdAsync(int id)
    {
        var order = await _orderRepository.GetOrderWithItemsAsync(id);
        if (order == null)
            throw new KeyNotFoundException($"Sipariş ID {id} bulunamadı.");
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<IEnumerable<dynamic>> GetAllOrdersAsync()
    {
        var orders = await _orderRepository.GetAllAsync();
        var mappedOrders = new List<OrderDto>();
        foreach (var order in orders)
        {
            var orderWithItems = await _orderRepository.GetOrderWithItemsAsync(order.Id);
            if (orderWithItems != null)
                mappedOrders.Add(_mapper.Map<OrderDto>(orderWithItems));
        }
        return mappedOrders;
    }

    public async Task<dynamic> CreateOrderAsync(dynamic createDto)
    {
        var dto = (CreateOrderDto)createDto;
        await _validator.ValidateAndThrowAsync(dto);

        var order = new Order
        {
            CustomerId = dto.CustomerId,
            OrderDate = DateTime.Now,
            TotalAmount = 0
        };

        var orderItems = new List<OrderItem>();
        decimal totalAmount = 0;

        foreach (var item in dto.Items)
        {
            var menuItem = await _menuItemRepository.GetByIdAsync(item.MenuItemId);
            if (menuItem == null)
                throw new KeyNotFoundException($"Menü ürünü ID {item.MenuItemId} bulunamadı.");

            var orderItem = new OrderItem
            {
                MenuItemId = item.MenuItemId,
                Quantity = item.Quantity,
                UnitPrice = menuItem.Price,
                SubTotal = menuItem.Price * item.Quantity
            };

            orderItems.Add(orderItem);
            totalAmount += orderItem.SubTotal;
        }

        order.TotalAmount = totalAmount;
        order.OrderItems = orderItems;

        await _orderRepository.AddAsync(order);
        await _orderRepository.SaveChangesAsync();

        return _mapper.Map<OrderDto>(order);
    }

    public async Task<dynamic> GetDailySalesAsync(DateTime date)
    {
        var totalSales = await _orderRepository.GetDailySalesAsync(date);
        return new DailySalesDto
        {
            Date = date.Date,
            TotalSales = totalSales
        };
    }
}
