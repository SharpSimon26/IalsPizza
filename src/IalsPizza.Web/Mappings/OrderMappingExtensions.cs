using IalsPizza.Application.DTOs.Order;
using IalsPizza.Web.ViewModels;

namespace IalsPizza.Web.Mappings;

public static class OrderMappingExtensions
{
    public static CreateOrderLineRequest ToCreateRequest(this OrderLineViewModel viewModel)
    {
        return new CreateOrderLineRequest(
                DishId: viewModel.DishId,
                OrderLineNotes: viewModel.Notes);
    }
}
