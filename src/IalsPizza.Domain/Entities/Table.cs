namespace IalsPizza.Domain.Entities;

public partial class Table
{
    public int TableId { get; private set; }
    public string TableCode { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
}
