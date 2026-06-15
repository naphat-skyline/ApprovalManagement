namespace ApprovalManagement.Services;

public class LanguageService
{
    public string CurrentLanguage { get; private set; } = "th";

    public event Action? OnLanguageChanged;

    public void SetLanguage(string language)
    {
        CurrentLanguage = language;
        OnLanguageChanged?.Invoke();
    }

    public string T(string key)
    {
        return CurrentLanguage switch
        {
            "en" => key switch
            {
                "SearchTitle" => "Search APPNO.",
                "SearchDescription" => "Please enter APPNO. to search information",
                "SearchButton" => "Search",

                "AppNoPlaceholder" => "Enter APPNO.",
                "No" => "No.",

                "CustomerInfo" => "Customer Information",

                "AppNo" => "APPNO.",
                "CustomerName" => "Customer Name",
                "CurrentStatus" => "Current Status",
                "LastTransactionDate" => "Last Transaction Date",

                "Back" => "Back to Search APPNO.",

                "ConfirmWithdraw" => "Confirm Withdraw Step",
                "Cancel" => "Cancel",
                "Confirm" => "Confirm",

                "AppSource" => "APP Source",
                "LastUser" => "Last User",

                "WithdrawBackTo" => "Do you want to withdraw back to",
                "WithdrawWarning" => "After confirmation, the system will revert to the selected step and all subsequent step data will be cancelled.",

                "WithdrawSuccessTitle" => "Withdraw Successful",
                "WithdrawSuccessDesc" => "The workflow has been successfully reverted.",

                "Show" => "Show",
                "Items" => "items",
                "PaginationInfo" => "1-5 of 25 items",

                "Ok" => "OK",

                _ => key
            },

            "th" => key switch
            {
                "SearchTitle" => "ค้นหา APPNO.",
                "SearchDescription" => "กรุณากรอกหมายเลข APPNO. เพื่อค้นหาข้อมูล",
                "SearchButton" => "ค้นหา",

                "AppNoPlaceholder" => "กรอกหมายเลข APPNO.",
                "No" => "ลำดับ",

                "CustomerInfo" => "ข้อมูลลูกค้า",

                "AppNo" => "APPNO.",
                "CustomerName" => "ชื่อลูกค้า",
                "CurrentStatus" => "สถานะปัจจุบัน",
                "LastTransactionDate" => "วันที่ทำรายการล่าสุด",

                "Back" => "กลับไปค้นหา APPNO.",

                "ConfirmWithdraw" => "ยืนยันการถอนขั้นตอน",
                "Cancel" => "ยกเลิก",
                "Confirm" => "ยืนยัน",

                "AppSource" => "จาก APP",
                "LastUser" => "ผู้ทำรายการล่าสุด",

                "WithdrawBackTo" => "คุณต้องการถอนขั้นตอนกลับไปยัง",
                "WithdrawWarning" => "เมื่อยืนยันแล้ว ระบบจะย้อนสถานะกลับไปยังขั้นตอนที่เลือก และข้อมูลในขั้นตอนถัดไปจะถูกยกเลิก",

                "WithdrawSuccessTitle" => "ถอนขั้นตอนสำเร็จ",
                "WithdrawSuccessDesc" => "ระบบได้ทำการถอนขั้นตอนเรียบร้อยแล้ว",

                "Show" => "แสดง",
                "Items" => "รายการ",
                "PaginationInfo" => "1-5 จาก 25 รายการ",

                "Ok" => "ตกลง",

                _ => key
            },

            _ => key
        };
    }
}