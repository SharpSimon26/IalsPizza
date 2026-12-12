using IalsPizza.Application.DTOs.Table;
using IalsPizza.Web.ViewModels.Tables;

namespace IalsPizza.Web.Mappings;

public static class TableMappingExtensions
{
    public static TableViewModel ToViewModel(this TableDto dto)
    {
        return new TableViewModel(
            TableId: dto.TableId,
            TableCode: dto.TableCode,
            OrderId: dto.OrderId,
            DishCount: dto.DishCount,
            OpenedAt: dto.OpenedAt);
    }
}
