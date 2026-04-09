namespace InventorySystem.Models
{
    public class Product
    {
        private int _id;
        private string _name;
        private string _description;
        private decimal _price;
        private int _quantity;
        private int _lowStockThreshold;
        private int _categoryId;
        private int _supplierId;

        public int Id
        {
            get => _id;
            set
            {
                if (value <= 0) throw new ArgumentException("Product ID must be positive.");
                _id = value;
            }
        }
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Product name cannot be empty.");
                _name = value.Trim();
            }
        }
        public string Description
        {
            get => _description;
            set => _description = value?.Trim() ?? string.Empty;
        }
        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0) throw new ArgumentException("Price cannot be negative.");
                _price = value;
            }
        }
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (value < 0) throw new ArgumentException("Quantity cannot be negative.");
                _quantity = value;
            }
        }
        public int LowStockThreshold
        {
            get => _lowStockThreshold;
            set
            {
                if (value < 0) throw new ArgumentException("Low stock threshold cannot be negative.");
                _lowStockThreshold = value;
            }
        }
        public int CategoryId { get => _categoryId; set => _categoryId = value; }
        public int SupplierId { get => _supplierId; set => _supplierId = value; }
        public DateTime DateAdded { get; private set; }
        public bool IsLowStock => _quantity <= _lowStockThreshold;
        public decimal TotalValue => _price * _quantity;

        public Product(int id, string name, string description, decimal price, int quantity, int categoryId, int supplierId, int lowStockThreshold = 5)
        {
            Id = id; Name = name; Description = description; Price = price;
            Quantity = quantity; CategoryId = categoryId; SupplierId = supplierId;
            LowStockThreshold = lowStockThreshold; DateAdded = DateTime.Now;
        }
        public override string ToString() =>
            $"[ID:{_id}] {_name} | Price: {_price:C} | Qty: {_quantity} | Total Value: {TotalValue:C}";
    }
}