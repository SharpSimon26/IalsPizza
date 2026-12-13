using System.ComponentModel.DataAnnotations;

namespace IalsPizza.Web.ViewModels.Tables;

public sealed class TableFormViewModel
{
    public int? TableId { get; set; }

    [Required(ErrorMessage = "Inserisci il nome del tavolo")]
    public string TableCode { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
