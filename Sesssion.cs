using System;
using System.Collections.Generic;
using System.Text;

namespace ApexPay
{
    internal static class Session
    {
        public static string Role = "";
        public static int EmployeeId = 0;
        public static string DisplayName = "";
        public static string AccountName = "";
        public static Guid? CurrentSessionId;

        public static bool IsLoggedIn => Role != "";

        public static void Clear()
        {
            Role = "";
            EmployeeId = 0;
            DisplayName = "";
            AccountName = "";
            CurrentSessionId = null;
        }
    }
}
