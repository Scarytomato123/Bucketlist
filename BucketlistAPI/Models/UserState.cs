    public class UserState
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public bool IsLoggedIn => UserId != 0;
    }
