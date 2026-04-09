namespace InventorySystem.Models
{
    public enum UserRole { Admin, Staff }

    public class User
    {
        private int _id;
        private string _username;
        private string _passwordHash;
        private string _fullName;

        public int Id
        {
            get => _id;
            set
            {
                if (value <= 0) throw new ArgumentException("User ID must be positive.");
                _id = value;
            }
        }
        public string Username
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Username cannot be empty.");
                _username = value.Trim().ToLower();
            }
        }
        public string FullName
        {
            get => _fullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Full name cannot be empty.");
                _fullName = value.Trim();
            }
        }
        public UserRole Role { get; set; }
        public DateTime DateCreated { get; private set; }
        public DateTime? LastLogin { get; private set; }

        private string HashPassword(string password) =>
            Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password + "_inv_salt"));

        public User(int id, string username, string password, string fullName, UserRole role = UserRole.Staff)
        {
            Id = id; Username = username; _passwordHash = HashPassword(password);
            FullName = fullName; Role = role; DateCreated = DateTime.Now;
        }
        public bool ValidatePassword(string password) => _passwordHash == HashPassword(password);
        public void RecordLogin() => LastLogin = DateTime.Now;
        public override string ToString() =>
            $"[ID:{_id}] {_fullName} (@{_username}) | Role: {Role} | Last Login: {(LastLogin.HasValue ? LastLogin.Value.ToString("g") : "Never")}";
    }
}