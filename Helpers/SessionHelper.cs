using RetailStore.Models;

namespace RetailStore.Helpers
{
    public static class SessionHelper
    {
        public static User CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;
        public static bool IsAdmin => CurrentUser?.Role == "Admin";
        public static bool IsManager => CurrentUser?.Role is "Admin" or "Manager";
        public static bool IsCashier => CurrentUser?.Role == "Cashier";

        public static void Logout() => CurrentUser = null;

        public static bool CanAccess(string page)
        {
            string role = CurrentUser?.Role ?? "";

            switch (role)
            {
                case "Admin":
                    return true;

                case "Manager":
                    return page != "Employees";

                case "Cashier":
                    return page == "Sales";

                default:
                    return false;
            }
        }
    }
}