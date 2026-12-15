using IalsPizza.Application.DTOs.Order;
using IalsPizza.Web.ViewModels.Orders;

namespace IalsPizza.Web.Mappings;

public static class OrderMappingExtensions
{
    public static List<OrderViewModel> ToViewModelList(this IEnumerable<OrderSummaryDto> dtos)
    {
        return dtos.Select(dto => dto.ToViewModel())
                   .ToList();
    }

    public static OrderViewModel ToViewModel(this OrderSummaryDto dto)
    {
        return new OrderViewModel(
            OrderId: dto.OrderId,
            TableCode: dto.TableCode,
            DishCount: dto.DishCount,
            OpenedAt: dto.OrderDate,
            Status: dto.Status
        );
    }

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
