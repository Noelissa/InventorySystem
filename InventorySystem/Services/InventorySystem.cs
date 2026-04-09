using InventorySystem.Models;

namespace InventorySystem.Services
{
    public class InventoryManager
    {
        private List<Product> _products = new List<Product>();
        private List<Category> _categories = new List<Category>();
        private List<Supplier> _suppliers = new List<Supplier>();
        private List<User> _users = new List<User>();
        private List<TransactionRecord> _transactions = new List<TransactionRecord>();

        private int _nextProductId = 1, _nextCategoryId = 1, _nextSupplierId = 1;
        private int _nextUserId = 1, _nextTransactionId = 1;

        public User CurrentUser { get; private set; }

        public InventoryManager() { SeedData(); }

        public bool Login(string username, string password)
        {
            var user = _users.Find(u => u.Username == username.ToLower());
            if (user != null && user.ValidatePassword(password))
            {
                user.RecordLogin(); CurrentUser = user; return true;
            }
            return false;
        }
        public void Logout() => CurrentUser = null;

        public void AddCategory(string name, string description = "")
        {
            if (_categories.Exists(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Category '{name}' already exists.");
            _categories.Add(new Category(_nextCategoryId++, name, description));
        }
        public List<Category> GetAllCategories() => new List<Category>(_categories);
        public Category GetCategoryById(int id) => _categories.Find(c => c.Id == id);

        public void AddSupplier(string name, string contactPerson = "", string email = "", string phone = "")
        {
            if (_suppliers.Exists(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Supplier '{name}' already exists.");
            _suppliers.Add(new Supplier(_nextSupplierId++, name, contactPerson, email, phone));
        }
        public List<Supplier> GetAllSuppliers() => new List<Supplier>(_suppliers);
        public Supplier GetSupplierById(int id) => _suppliers.Find(s => s.Id == id);

        public void AddProduct(string name, string description, decimal price, int quantity,
            int categoryId, int supplierId, int lowStockThreshold = 5)
        {
            if (GetCategoryById(categoryId) == null) throw new ArgumentException($"Category ID {categoryId} does not exist.");
            if (GetSupplierById(supplierId) == null) throw new ArgumentException($"Supplier ID {supplierId} does not exist.");
            if (_products.Exists(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Product '{name}' already exists.");
            var product = new Product(_nextProductId++, name, description, price, quantity, categoryId, supplierId, lowStockThreshold);
            _products.Add(product);
            LogTransaction(product.Id, product.Name, TransactionType.ProductAdded, quantity, 0, quantity, "Initial stock added.");
        }
        public List<Product> GetAllProducts() => new List<Product>(_products);
        public Product GetProductById(int id) => _products.Find(p => p.Id == id);
        public List<Product> SearchProducts(string keyword)
        {
            string kw = keyword.ToLower();
            return _products.FindAll(p => p.Name.ToLower().Contains(kw) || p.Description.ToLower().Contains(kw));
        }
        public void UpdateProduct(int productId, string name, string description, decimal price, int categoryId, int supplierId, int lowStockThreshold)
        {
            var product = GetProductById(productId) ?? throw new KeyNotFoundException($"Product ID {productId} not found.");
            if (GetCategoryById(categoryId) == null) throw new ArgumentException($"Category ID {categoryId} does not exist.");
            if (GetSupplierById(supplierId) == null) throw new ArgumentException($"Supplier ID {supplierId} does not exist.");
            if (_products.Exists(p => p.Id != productId && p.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Another product named '{name}' already exists.");
            product.Name = name; product.Description = description; product.Price = price;
            product.CategoryId = categoryId; product.SupplierId = supplierId; product.LowStockThreshold = lowStockThreshold;
            LogTransaction(product.Id, product.Name, TransactionType.ProductUpdated, 0, product.Quantity, product.Quantity, "Product details updated.");
        }
        public void DeleteProduct(int productId)
        {
            var product = GetProductById(productId) ?? throw new KeyNotFoundException($"Product ID {productId} not found.");
            LogTransaction(product.Id, product.Name, TransactionType.ProductDeleted, -product.Quantity, product.Quantity, 0, "Product removed.");
            _products.Remove(product);
        }
        public void RestockProduct(int productId, int quantity, string remarks = "")
        {
            if (quantity <= 0) throw new ArgumentException("Restock quantity must be greater than zero.");
            var product = GetProductById(productId) ?? throw new KeyNotFoundException($"Product ID {productId} not found.");
            int before = product.Quantity; product.Quantity += quantity;
            LogTransaction(product.Id, product.Name, TransactionType.StockIn, quantity, before, product.Quantity, remarks);
        }
        public void DeductStock(int productId, int quantity, string remarks = "")
        {
            if (quantity <= 0) throw new ArgumentException("Deduction quantity must be greater than zero.");
            var product = GetProductById(productId) ?? throw new KeyNotFoundException($"Product ID {productId} not found.");
            if (product.Quantity < quantity) throw new InvalidOperationException($"Insufficient stock. Available: {product.Quantity}.");
            int before = product.Quantity; product.Quantity -= quantity;
            LogTransaction(product.Id, product.Name, TransactionType.StockOut, -quantity, before, product.Quantity, remarks);
        }
        public List<Product> GetLowStockProducts() => _products.FindAll(p => p.IsLowStock);
        public decimal GetTotalInventoryValue() => _products.Sum(p => p.TotalValue);
        public List<TransactionRecord> GetAllTransactions() => new List<TransactionRecord>(_transactions);
        public List<TransactionRecord> GetTransactionsByProduct(int productId) =>
            _transactions.FindAll(t => t.ProductId == productId);

        private void LogTransaction(int productId, string productName, TransactionType type,
            int qtyChanged, int before, int after, string remarks = "")
        {
            string performer = CurrentUser?.Username ?? "system";
            _transactions.Add(new TransactionRecord(_nextTransactionId++, productId, productName,
                type, qtyChanged, before, after, performer, remarks));
        }
        private void SeedData()
        {
            _users.Add(new User(_nextUserId++, "admin", "admin123", "System Administrator", UserRole.Admin));
            _users.Add(new User(_nextUserId++, "staff1", "staff123", "Juan dela Cruz", UserRole.Staff));
            AddCategory("Electronics", "Electronic devices and accessories");
            AddCategory("Office Supplies", "Stationery and office equipment");
            AddCategory("Beverages", "Drinks and refreshments");
            AddSupplier("TechWorld Inc.", "Maria Santos", "maria@techworld.ph", "0917-123-4567");
            AddSupplier("OfficeHub PH", "Jose Reyes", "jose@officehub.ph", "0918-765-4321");
            AddSupplier("Beverages Direct", "Ana Gonzales", "ana@bevdirect.ph", "0919-111-2222");
            var seeds = new[] {
                new { Name="USB-C Hub", Desc="7-in-1 USB-C hub", Price=850m, Qty=30, CatId=1, SupId=1, T=5 },
                new { Name="Wireless Mouse", Desc="2.4GHz wireless mouse", Price=650m, Qty=4, CatId=1, SupId=1, T=5 },
                new { Name="Ballpen Box", Desc="Box of 12 black ballpens", Price=55m, Qty=80, CatId=2, SupId=2, T=10 },
                new { Name="Sticky Notes", Desc="3x3 inch sticky note pads", Price=35m, Qty=3, CatId=2, SupId=2, T=10 },
                new { Name="Bottled Water (24s)", Desc="Case of 24 x 500ml water", Price=200m, Qty=50, CatId=3, SupId=3, T=8 },
            };
            foreach (var s in seeds)
            {
                var p = new Product(_nextProductId++, s.Name, s.Desc, s.Price, s.Qty, s.CatId, s.SupId, s.T);
                _products.Add(p);
                _transactions.Add(new TransactionRecord(_nextTransactionId++, p.Id, p.Name,
                    TransactionType.ProductAdded, s.Qty, 0, s.Qty, "system", "Initial seed data."));
            }
        }
    }
}