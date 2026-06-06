using AutoMapper;
using Business.DTOs;
using Entity.Models;

namespace Business.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Customer mappings
        CreateMap<Customer, CustomerDto>().ReverseMap();
        CreateMap<CreateCustomerDto, Customer>();
        CreateMap<UpdateCustomerDto, Customer>();

        // Table mappings
        CreateMap<Table, TableDto>().ReverseMap();

        // Reservation mappings
        CreateMap<Reservation, ReservationDto>().ReverseMap();
        CreateMap<CreateReservationDto, Reservation>();

        // MenuItem mappings
        CreateMap<MenuItem, MenuItemDto>().ReverseMap();
        CreateMap<CreateMenuItemDto, MenuItem>();
        CreateMap<UpdateMenuItemDto, MenuItem>();

        // Order mappings
        CreateMap<Order, OrderDto>().ReverseMap();
        CreateMap<CreateOrderDto, Order>();

        // OrderItem mappings
        CreateMap<OrderItem, OrderItemDto>().ReverseMap();
        CreateMap<CreateOrderItemDto, OrderItem>();
    }
}
