namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public enum GuestAccountLocalUsageTypeFilters
    {
        Open = 0,
        IncliningBalance = 1,
        DecliningBalance = 2,
        RewardsOnly = 3, //usage type of rewards only can't be used for normal payment. Only for accrual and redemption of rewards
        Voucher = 4,
        OpenAndInclining = 99
    }
}
