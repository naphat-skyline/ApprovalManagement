using Microsoft.AspNetCore.Components;
using ApprovalManagement.Services;
using ApprovalManagement.Components.Pages.CustomerResult.Models;

namespace ApprovalManagement.Components.Pages.CustomerResult;

public partial class CustomerResult : IDisposable
{
    [Inject]
    protected NavigationManager Navigation { get; set; } = default!;

    [Inject]
    protected LanguageService Lang { get; set; } = default!;

    [Parameter]
    public string AppNo { get; set; } = "";

    protected CustomerInfo Customer = new();

    protected List<CustomerHistory> Histories = [];

    protected bool ShowWithdrawModal = false;
    protected bool ShowSuccessModal = false;

    protected CustomerHistory? SelectedHistory;

    protected override void OnInitialized()
    {
        Lang.OnLanguageChanged += RefreshPage;

        Customer = new CustomerInfo
        {
            AppNo = AppNo,
            CustomerName = "นายสมชาย ใจดี",
            CurrentStatus = "Step 4 : อนุมัติสินเชื่อ",
            LastTransactionDate = "06/06/2568 14:30"
        };

        Histories =
        [
            new()
            {
                No = 1,
                AppNo = "APP2565001234",
                CustomerName = "นายสมชาย ใจดี",
                AppSource = "Mobile App",
                TransactionDate = "06/06/2568 14:30",
                Status = "Step 4 : อนุมัติสินเชื่อ",
                LastUser = "Admin User"
            },
            new()
            {
                No = 2,
                AppNo = "APP2565001233",
                CustomerName = "นายสมชาย ใจดี",
                AppSource = "Website",
                TransactionDate = "06/06/2568 13:20",
                Status = "Step 3 : พิจารณาสินเชื่อ",
                LastUser = "Verifier User"
            },
            new()
            {
                No = 3,
                AppNo = "APP2565001232",
                CustomerName = "นายสมชาย ใจดี",
                AppSource = "Mobile App",
                TransactionDate = "06/06/2568 11:45",
                Status = "Step 2 : ตรวจสอบเอกสาร",
                LastUser = "Staff User"
            },
            new()
            {
                No = 4,
                AppNo = "APP2565001231",
                CustomerName = "นายสมชาย ใจดี",
                AppSource = "Website",
                TransactionDate = "06/06/2568 10:05",
                Status = "Step 1 : รับคำขอ",
                LastUser = "Staff User"
            },
            new()
            {
                No = 5,
                AppNo = "APP2565001230",
                CustomerName = "นายสมชาย ใจดี",
                AppSource = "Mobile App",
                TransactionDate = "06/06/2568 09:15",
                Status = "Step 1 : รับคำขอ",
                LastUser = "Staff User"
            }
        ];
    }

    private void RefreshPage()
    {
        InvokeAsync(StateHasChanged);
    }

    public void Dispose()
    {
        Lang.OnLanguageChanged -= RefreshPage;
    }

    protected void GoBack()
    {
        Navigation.NavigateTo("/");
    }

    protected void OpenWithdrawModal(CustomerHistory history)
    {
        SelectedHistory = history;
        ShowWithdrawModal = true;
    }

    protected void CloseWithdrawModal()
    {
        ShowWithdrawModal = false;
        SelectedHistory = null;
    }

    protected void ConfirmWithdraw()
    {
        if (SelectedHistory is null)
            return;

        Customer.CurrentStatus = SelectedHistory.Status;

        Customer.LastTransactionDate =
            DateTime.Now.ToString("dd/MM/yyyy HH:mm");

        var selectedIndex = Histories.IndexOf(SelectedHistory);

        Histories = Histories
            .Skip(selectedIndex)
            .ToList();

        ShowWithdrawModal = false;
        ShowSuccessModal = true;
    }

    protected void CloseSuccessModal()
    {
        ShowSuccessModal = false;
    }
}