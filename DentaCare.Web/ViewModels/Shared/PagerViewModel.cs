namespace DentaCare.Web.ViewModels.Shared;

/// <summary>Reusable pager. PageUrl builds the link for a page number, so each list decides its own URL.</summary>
public record PagerViewModel(int PageNumber, int TotalPages, Func<int, string> PageUrl);