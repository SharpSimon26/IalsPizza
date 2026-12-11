using IalsPizza.Application.DTOs.Order;
using IalsPizza.Domain.Entities;

namespace IalsPizza.Application.Mappings;

public static class OrderMappingExtensions
{
    public static OrderDetailDto ToDto(this Order order)
    {
        return new OrderDetailDto(
            OrderId: order.OrderID,
            TableId: order.TableID,
            TableCode: order.TableID.ToString(),
            OrderDate: order.OrderDate,
            ClosedAt: order.ClosedAt,
            OrderLines: order.OrderLines
                .Select(o => new OrderLineDto(
                    OrderLineId: o.OrderLineID,
                    OrderLineStatusId: o.OrderLineStatusID,
                    DishId: o.DishID,
                    DishName: o.DishName,
                    Quantity: o.Quantity,
                    UnitPrice: o.UnitPrice,
                    OrderLineNotes: o.OrderLineNotes,
                    OrderLineDate: o.OrderLineDate))
                .ToList());
    }
}
