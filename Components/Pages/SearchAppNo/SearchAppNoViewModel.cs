using Microsoft.AspNetCore.Components;

namespace ApprovalManagement.Components.Pages.SearchAppNo;

public class SearchAppNoViewModel
{
    private readonly NavigationManager _navigation;

    public SearchAppNoViewModel(
        NavigationManager navigation)
    {
        _navigation = navigation;
    }

    public string AppNo { get; set; } = string.Empty;

    public void Search()
    {
        if (string.IsNullOrWhiteSpace(AppNo))
            return;

        _navigation.NavigateTo($"/customer/{AppNo}");
    }
}