using SystemManagement.Models;

namespace SystemManagement
{
    public static class Session
    {
        public static MUser? CurrentUser { get; set; }
    }
}