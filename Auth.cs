namespace StudentExamManagement
{
    public static class Auth
    {
        public static bool IsAuthenticated { get; set; } = false;
        public static string CurrentUser { get; set; }
        public static string CurrentUserRole { get; set; }
    }
}}