using DentaCare.Web.Models.Entities;
using DentaCare.Web.ViewModels.Admin.Branches;

namespace DentaCare.Web.Mapping;

public static class BranchMapping
{
    // Egypt's week starts on Saturday, so the form lists days in this order.
    private static readonly DayOfWeek[] WeekOrder =
    {
        DayOfWeek.Saturday, DayOfWeek.Sunday, DayOfWeek.Monday, DayOfWeek.Tuesday,
        DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday
    };

    public static BranchListItemViewModel ToListItem(this Branch b) => new()
    {
        Id = b.Id,
        NameEn = b.NameEn,
        NameAr = b.NameAr,
        Phone = b.Phone,
        DisplayOrder = b.DisplayOrder,
        IsActive = b.IsActive
    };

    public static List<BranchWorkingHourViewModel> DefaultWeek() =>
        WeekOrder.Select(d => new BranchWorkingHourViewModel
        {
            DayOfWeek = d,
            IsClosed = d == DayOfWeek.Friday,
            OpenTime = d == DayOfWeek.Friday ? null : new TimeOnly(10, 0),
            CloseTime = d == DayOfWeek.Friday ? null : new TimeOnly(21, 0)
        }).ToList();

    public static BranchFormViewModel ToForm(this Branch b)
    {
        var form = new BranchFormViewModel
        {
            Id = b.Id,
            NameEn = b.NameEn,
            NameAr = b.NameAr,
            AddressEn = b.AddressEn,
            AddressAr = b.AddressAr,
            Phone = b.Phone,
            WhatsAppE164 = b.WhatsAppE164,
            Latitude = b.Latitude,
            Longitude = b.Longitude,
            DisplayOrder = b.DisplayOrder,
            IsActive = b.IsActive
        };

        // Always show all 7 days, even if a row is missing in the DB.
        form.WorkingHours = WeekOrder.Select(d =>
        {
            var row = b.WorkingHours.FirstOrDefault(h => h.DayOfWeek == d);
            return new BranchWorkingHourViewModel
            {
                Id = row?.Id,
                DayOfWeek = d,
                IsClosed = row?.IsClosed ?? true,
                OpenTime = row?.OpenTime,
                CloseTime = row?.CloseTime
            };
        }).ToList();

        return form;
    }

    // Copies form values onto an entity (new or tracked). Never touches Id/IsDeleted/timestamps.
    public static void ApplyTo(this BranchFormViewModel vm, Branch b)
    {
        b.NameEn = vm.NameEn.Trim();
        b.NameAr = vm.NameAr.Trim();
        b.AddressEn = vm.AddressEn.Trim();
        b.AddressAr = vm.AddressAr.Trim();
        b.Phone = string.IsNullOrWhiteSpace(vm.Phone) ? null : vm.Phone.Trim();
        b.WhatsAppE164 = string.IsNullOrWhiteSpace(vm.WhatsAppE164) ? null : vm.WhatsAppE164.Trim();
        b.Latitude = vm.Latitude;
        b.Longitude = vm.Longitude;
        b.DisplayOrder = vm.DisplayOrder;
        b.IsActive = vm.IsActive;

        foreach (var h in vm.WorkingHours)
        {
            // Match by DayOfWeek, not by Id: the unique index is (BranchId, DayOfWeek),
            // so this guarantees we update the existing row instead of inserting a duplicate.
            var row = b.WorkingHours.FirstOrDefault(x => x.DayOfWeek == h.DayOfWeek);
            if (row is null)
            {
                row = new BranchWorkingHour { DayOfWeek = h.DayOfWeek };
                b.WorkingHours.Add(row);
            }

            row.IsClosed = h.IsClosed;
            row.OpenTime = h.IsClosed ? null : h.OpenTime;
            row.CloseTime = h.IsClosed ? null : h.CloseTime;
        }
    }
}