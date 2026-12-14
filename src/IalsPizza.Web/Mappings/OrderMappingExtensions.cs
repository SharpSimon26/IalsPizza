using IalsPizza.Application.DTOs.Order;
using IalsPizza.Web.ViewModels.Orders;

namespace IalsPizza.Web.Mappings;

public static class OrderMappingExtensions
{
    public static OrderDetailViewModel ToViewModel(this OrderDetailDto dto)
    {
        return new OrderDetailViewModel
        {
            OrderId = dto.OrderId,
            TableId = dto.TableId,
            OrderDate = dto.OrderDate,
            ClosedAt = dto.ClosedAt,
            OrderLines = dto.OrderLines
                .Select(olDto => olDto.ToViewModel())
                .ToList()
        };
    }
}
