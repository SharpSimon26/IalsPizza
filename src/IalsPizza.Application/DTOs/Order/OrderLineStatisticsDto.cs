namespace IalsPizza.Application.DTOs.Order;

public sealed record OrderLineStatisticsDto(
    int OrderLineStatusId,
    string OrderLineStatusName,
    int LineCount);