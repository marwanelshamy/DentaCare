using System.ComponentModel.DataAnnotations;

namespace DentaCare.Web.ViewModels.Admin.Branches;

// One row per weekday inside the branch form.
public class BranchWorkingHourViewModel
{
    public int? Id { get; set; }

    public DayOfWeek DayOfWeek { get; set; }

    public bool IsClosed { get; set; }

    [DataType(DataType.Time)]
    public TimeOnly? OpenTime { get; set; }

    [DataType(DataType.Time)]
    public TimeOnly? CloseTime { get; set; }
}