namespace InventorySystem.Models
{
    public class Category
    {
        private int _id;
        private string _name;
        private string _description;

        public int Id
        {
            get => _id;
            set
            {
                if (value <= 0) throw new ArgumentException("Category ID must be positive.");
                _id = value;
            }
        }
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Category name cannot be empty.");
                _name = value.Trim();
            }
        }
        public string Description
        {
            get => _description;
            set => _description = value?.Trim() ?? string.Empty;
        }
        public DateTime DateCreated { get; private set; }

        public Category(int id, string name, string description = "")
        {
            Id = id; Name = name; Description = description;
            DateCreated = DateTime.Now;
        }
        public override string ToString() =>
            $"[ID:{_id}] {_name} - {_description}";
    }
}