namespace InventorySystem.Models
{
    public class Supplier
    {
        private int _id;
        private string _name;
        private string _contactPerson;
        private string _email;
        private string _phone;

        public int Id
        {
            get => _id;
            set
            {
                if (value <= 0) throw new ArgumentException("Supplier ID must be positive.");
                _id = value;
            }
        }
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Supplier name cannot be empty.");
                _name = value.Trim();
            }
        }
        public string ContactPerson
        {
            get => _contactPerson;
            set => _contactPerson = value?.Trim() ?? string.Empty;
        }
        public string Email
        {
            get => _email;
            set
            {
                if (!string.IsNullOrWhiteSpace(value) && !value.Contains('@'))
                    throw new ArgumentException("Invalid email format.");
                _email = value?.Trim() ?? string.Empty;
            }
        }
        public string Phone
        {
            get => _phone;
            set => _phone = value?.Trim() ?? string.Empty;
        }
        public DateTime DateAdded { get; private set; }

        public Supplier(int id, string name, string contactPerson = "", string email = "", string phone = "")
        {
            Id = id; Name = name; ContactPerson = contactPerson;
            Email = email; Phone = phone; DateAdded = DateTime.Now;
        }
        public override string ToString() =>
            $"[ID:{_id}] {_name} | Contact: {_contactPerson} | Email: {_email} | Phone: {_phone}";
    }
}