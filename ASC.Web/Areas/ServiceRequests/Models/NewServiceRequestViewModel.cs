using System.ComponentModel.DataAnnotations;

namespace ASC.Web.Areas.ServiceRequests.Models;

public class NewServiceRequestViewModel
{
    [Required]
    public string VehicleName { get; set; } = string.Empty;

    [Required]
    public string VehicleType { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Requested Services")]
    public string RequestedServices { get; set; } = string.Empty;

    [Display(Name = "Preferred Service Engineer")]
    public string? ServiceEngineer { get; set; }

    public List<string> VehicleNameOptions { get; set; } = new();
    public List<string> VehicleTypeOptions { get; set; } = new();
    public List<string> EngineerOptions { get; set; } = new();
}
