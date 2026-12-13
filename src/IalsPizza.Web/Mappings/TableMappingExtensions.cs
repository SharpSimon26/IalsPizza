using IalsPizza.Application.DTOs.Table;
using IalsPizza.Web.ViewModels.Tables;

namespace IalsPizza.Web.Mappings;

public static class TableMappingExtensions
{
    public static CreateTableRequest ToCreateRequest(this TableFormViewModel viewModel)
    {
        return new CreateTableRequest(
            viewModel.TableCode,
            viewModel.IsActive);
    }

    public static UpdateTableRequest ToUpdateRequest(this TableFormViewModel viewModel)
    {
        return new UpdateTableRequest(
            viewModel.TableId.GetValueOrDefault(),
            viewModel.TableCode,
            viewModel.IsActive);
    }

    public static TableFormViewModel ToFormViewModel(this TableViewModel viewModel)
    {
        return new TableFormViewModel
        {
            TableId = viewModel.TableId,
            TableCode = viewModel.TableCode,
            IsActive = viewModel.IsActive
        };
    }

    public static TableViewModel ToViewModel(this TableDto dto)
    {
        return new TableViewModel(
            TableId: dto.TableId,
            TableCode: dto.TableCode,
            IsActive: dto.IsActive,
            OrderId: dto.OrderId,
            DishCount: dto.DishCount,
            OpenedAt: dto.OpenedAt);
    }

    public static List<TableViewModel> ToViewModelList(this IEnumerable<TableDto> dtos)
    {
        return dtos.Select(dto => dto.ToViewModel())
                   .ToList();
    }
}
