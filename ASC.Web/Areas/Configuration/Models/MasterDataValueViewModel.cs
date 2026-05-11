using System.ComponentModel.DataAnnotations;

namespace ASC.Web.Areas.Configuration.Models;

public class MasterDataValueViewModel
{
    public string? PartitionKey { get; set; }
    public string? RowKey { get; set; }

    [Required(ErrorMessage = "Value name is required.")]
    [Display(Name = "Value name")]
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
