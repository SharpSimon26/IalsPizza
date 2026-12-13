using IalsPizza.Application.DTOs.Order;
using IalsPizza.Web.ViewModels.Orders;

namespace IalsPizza.Web.Mappings;

public static class OrderLineMappingExtensions
{
    public static List<OrderLineStatisticsViewModel> ToViewModel(this IReadOnlyList<OrderLineStatisticsDto> dtos)
    {
        return dtos.Select(dto => new OrderLineStatisticsViewModel(
            OrderLineStatusId: dto.OrderLineStatusId,
            OrderLineStatusName: dto.OrderLineStatusName,
            LineCount: dto.LineCount
        )).ToList();
    }

    public static OrderLineViewModel ToViewModel(this OrderLineDto dto)
    {
        return new OrderLineViewModel(
            OrderLineId: dto.OrderLineId,
            DishId: dto.DishId,
            DishName: dto.DishName,
            Quantity: dto.Quantity,
            UnitPrice: dto.UnitPrice,
            Notes: dto.OrderLineNotes,
            Status: (LineStatus)dto.OrderLineStatusId);
    }

    public static CreateOrderLineRequest ToCreateRequest(this OrderLineViewModel viewModel)
    {
        return new CreateOrderLineRequest(
            DishId: viewModel.DishId,
            OrderLineNotes: viewModel.Notes);
    }
}
