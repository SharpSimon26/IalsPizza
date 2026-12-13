using IalsPizza.Domain.Utilities;

namespace IalsPizza.Domain.Entities;

public partial class Table
{
    public Table(string tableCode, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(tableCode))
        {
            throw new ArgumentException("Il codice del tavolo è obbligatorio");
        }

        TableCode = tableCode.Trim();
        IsActive = isActive;
    }

    private Table() { }

    public static Table Rehydrate(int tableId, string tableCode, bool isActive)
    {
        return new Table
        {
            TableId = tableId,
            TableCode = tableCode,
            IsActive = isActive
        };
    }

    public void AssignId(int tableId)
    {
        if (tableId <= 0)
        {
            throw new ArgumentException("L'identificativo del tavolo non è valido.");
        }

        if (TableId > 0)
        {
            throw new InvalidOperationException("L'identificativo del tavolo è già stato assegnato");
        }

        TableId = tableId;
    }

    public void Rename(string newCode)
    {
        if (string.IsNullOrWhiteSpace(newCode))
        {
            throw new ArgumentException("Il nuovo codice del tavolo è obbligatorio.");
        }

        TableCode = newCode.Trim();
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
    }
}
