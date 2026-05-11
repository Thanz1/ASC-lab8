using System.ComponentModel.DataAnnotations;

namespace ASC.Web.Areas.Configuration.Models;

public class MasterDataKeyViewModel
{
    public string? PartitionKey { get; set; }
    public string? RowKey { get; set; }

    [Required(ErrorMessage = "Key name is required.")]
    [Display(Name = "Key name")]
    public string Name { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
