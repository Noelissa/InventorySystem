using InventorySystem.Models;
using InventorySystem.Services;
using InventorySystem.UI;

namespace InventorySystem
{
    class Program
    {
        private static InventoryManager _manager = new InventoryManager();

        static void Main(string[] args)
        {
            Console.Title = "CLI Inventory Management System";
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ShowSplashScreen();
            if (!LoginScreen()) { ConsoleUI.Error("Too many failed attempts. Exiting."); return; }
            RunMainMenu();
        }

        static void ShowSplashScreen()
        {
            Console.Clear();
            ConsoleUI.WriteLineColored(@"
  +==================================================================+
  |                                                                  |
  |         CLI INVENTORY MANAGEMENT SYSTEM  v1.0                   |
  |                                                                  |
  |              Built with C# / OOP / .NET 8                       |
  |                                                                  |
  +==================================================================+", ConsoleColor.Cyan);
            ConsoleUI.Info("Default credentials:  admin / admin123   |   staff1 / staff123");
            Console.WriteLine();
        }

        static bool LoginScreen()
        {
            for (int attempt = 1; attempt <= 3; attempt++)
            {
                ConsoleUI.DrawSectionTitle($"LOGIN  (Attempt {attempt}/3)");
                string username = ConsoleUI.Prompt("Username");
                string password = ConsoleUI.PromptPassword("Password");
                if (_manager.Login(username, password))
                {
                    ConsoleUI.Success($"Welcome, {_manager.CurrentUser.FullName}! Role: {_manager.CurrentUser.Role}");
                    System.Threading.Thread.Sleep(900);
                    return true;
                }
                ConsoleUI.Error("Invalid username or password.");
            }
            return false;
        }

        static void RunMainMenu()
        {
            while (true)
            {
                Console.Clear();
                ConsoleUI.DrawHeader("INVENTORY MANAGEMENT SYSTEM");
                ConsoleUI.WriteLineColored($"\n  Logged in as: {_manager.CurrentUser.FullName} ({_manager.CurrentUser.Role})\n", ConsoleColor.DarkCyan);
                ConsoleUI.DrawSectionTitle("MAIN MENU");
                ConsoleUI.MenuItem(1, "Manage Categories");
                ConsoleUI.MenuItem(2, "Manage Suppliers");
                ConsoleUI.MenuItem(3, "Manage Products");
                ConsoleUI.MenuItem(4, "Stock Operations");
                ConsoleUI.MenuItem(5, "Reports & Analytics");
                ConsoleUI.MenuItemStr("0", "Logout & Exit");
                ConsoleUI.DrawLine();
                string choice = ConsoleUI.Prompt("Select option");
                switch (choice.Trim())
                {
                    case "1": ManageCategoriesMenu(); break;
                    case "2": ManageSuppliersMenu(); break;
                    case "3": ManageProductsMenu(); break;
                    case "4": StockOperationsMenu(); break;
                    case "5": ReportsMenu(); break;
                    case "0": _manager.Logout(); ConsoleUI.Success("Logged out. Goodbye!"); return;
                    default: ConsoleUI.Error("Invalid option."); ConsoleUI.PressAnyKey(); break;
                }
            }
        }

        static void ManageCategoriesMenu()
        {
            while (true)
            {
                Console.Clear(); ConsoleUI.DrawHeader("CATEGORY MANAGEMENT");
                ConsoleUI.MenuItem(1, "View All Categories");
                ConsoleUI.MenuItem(2, "Add Category");
                ConsoleUI.MenuItemStr("0", "Back"); ConsoleUI.DrawLine();
                string choice = ConsoleUI.Prompt("Select option");
                switch (choice.Trim())
                {
                    case "1": ViewCategories(); break;
                    case "2": AddCategory(); break;
                    case "0": return;
                    default: ConsoleUI.Error("Invalid option."); ConsoleUI.PressAnyKey(); break;
                }
            }
        }

        static void ViewCategories()
        {
            ConsoleUI.DrawSectionTitle("ALL CATEGORIES");
            var cats = _manager.GetAllCategories();
            if (cats.Count == 0) ConsoleUI.Warning("No categories found.");
            else foreach (var c in cats) ConsoleUI.Info(c.ToString());
            ConsoleUI.PressAnyKey();
        }

        static void AddCategory()
        {
            ConsoleUI.DrawSectionTitle("ADD CATEGORY");
            try
            {
                string name = ConsoleUI.Prompt("Category Name");
                string desc = ConsoleUI.Prompt("Description (optional)");
                _manager.AddCategory(name, desc);
                ConsoleUI.Success($"Category '{name}' added successfully.");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.PressAnyKey();
        }

        static void ManageSuppliersMenu()
        {
            while (true)
            {
                Console.Clear(); ConsoleUI.DrawHeader("SUPPLIER MANAGEMENT");
                ConsoleUI.MenuItem(1, "View All Suppliers");
                ConsoleUI.MenuItem(2, "Add Supplier");
                ConsoleUI.MenuItemStr("0", "Back"); ConsoleUI.DrawLine();
                string choice = ConsoleUI.Prompt("Select option");
                switch (choice.Trim())
                {
                    case "1": ViewSuppliers(); break;
                    case "2": AddSupplier(); break;
                    case "0": return;
                    default: ConsoleUI.Error("Invalid option."); ConsoleUI.PressAnyKey(); break;
                }
            }
        }

        static void ViewSuppliers()
        {
            ConsoleUI.DrawSectionTitle("ALL SUPPLIERS");
            var suppliers = _manager.GetAllSuppliers();
            if (suppliers.Count == 0) ConsoleUI.Warning("No suppliers found.");
            else foreach (var s in suppliers) ConsoleUI.Info(s.ToString());
            ConsoleUI.PressAnyKey();
        }

        static void AddSupplier()
        {
            ConsoleUI.DrawSectionTitle("ADD SUPPLIER");
            try
            {
                string name = ConsoleUI.Prompt("Supplier Name");
                string contact = ConsoleUI.Prompt("Contact Person (optional)");
                string email = ConsoleUI.Prompt("Email (optional)");
                string phone = ConsoleUI.Prompt("Phone (optional)");
                _manager.AddSupplier(name, contact, email, phone);
                ConsoleUI.Success($"Supplier '{name}' added successfully.");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.PressAnyKey();
        }

        static void ManageProductsMenu()
        {
            while (true)
            {
                Console.Clear(); ConsoleUI.DrawHeader("PRODUCT MANAGEMENT");
                ConsoleUI.MenuItem(1, "View All Products");
                ConsoleUI.MenuItem(2, "Search Products");
                ConsoleUI.MenuItem(3, "Add Product");
                ConsoleUI.MenuItem(4, "Update Product");
                ConsoleUI.MenuItem(5, "Delete Product");
                ConsoleUI.MenuItemStr("0", "Back"); ConsoleUI.DrawLine();
                string choice = ConsoleUI.Prompt("Select option");
                switch (choice.Trim())
                {
                    case "1": ViewAllProducts(); break;
                    case "2": SearchProducts(); break;
                    case "3": AddProduct(); break;
                    case "4": UpdateProduct(); break;
                    case "5": DeleteProduct(); break;
                    case "0": return;
                    default: ConsoleUI.Error("Invalid option."); ConsoleUI.PressAnyKey(); break;
                }
            }
        }

        static void ViewAllProducts()
        {
            ConsoleUI.DrawSectionTitle("ALL PRODUCTS");
            var products = _manager.GetAllProducts();
            if (products.Count == 0) { ConsoleUI.Warning("No products found."); ConsoleUI.PressAnyKey(); return; }
            PrintProductTableHeader();
            foreach (var p in products) PrintProductRow(p);
            PrintProductTableFooter();
            ConsoleUI.PressAnyKey();
        }

        static void SearchProducts()
        {
            ConsoleUI.DrawSectionTitle("SEARCH PRODUCTS");
            string keyword = ConsoleUI.Prompt("Enter keyword");
            var results = _manager.SearchProducts(keyword);
            if (results.Count == 0) ConsoleUI.Warning($"No products matching '{keyword}'.");
            else
            {
                ConsoleUI.Info($"\n  Found {results.Count} result(s):\n");
                PrintProductTableHeader();
                foreach (var p in results) PrintProductRow(p);
                PrintProductTableFooter();
            }
            ConsoleUI.PressAnyKey();
        }

        static void AddProduct()
        {
            ConsoleUI.DrawSectionTitle("ADD NEW PRODUCT");
            try
            {
                ViewCategoriesInline();
                int catId = ConsoleUI.PromptInt("Category ID", 1);
                ViewSuppliersInline();
                int supId = ConsoleUI.PromptInt("Supplier ID", 1);
                string name = ConsoleUI.Prompt("Product Name");
                string desc = ConsoleUI.Prompt("Description");
                decimal price = ConsoleUI.PromptDecimal("Unit Price (PHP)", 0);
                int qty = ConsoleUI.PromptInt("Initial Quantity", 0);
                int threshold = ConsoleUI.PromptInt("Low Stock Threshold", 0);
                _manager.AddProduct(name, desc, price, qty, catId, supId, threshold);
                ConsoleUI.Success($"Product '{name}' added successfully!");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.PressAnyKey();
        }

        static void UpdateProduct()
        {
            ConsoleUI.DrawSectionTitle("UPDATE PRODUCT");
            try
            {
                int id = ConsoleUI.PromptInt("Enter Product ID to update", 1);
                var existing = _manager.GetProductById(id);
                if (existing == null) { ConsoleUI.Error("Product not found."); ConsoleUI.PressAnyKey(); return; }
                ConsoleUI.Info($"\n  Current: {existing}");
                ConsoleUI.Info("  (Press Enter to keep existing value)\n");
                string name = ConsoleUI.Prompt($"Name [{existing.Name}]");
                if (string.IsNullOrWhiteSpace(name)) name = existing.Name;
                string desc = ConsoleUI.Prompt($"Description [{existing.Description}]");
                if (string.IsNullOrWhiteSpace(desc)) desc = existing.Description;
                string priceStr = ConsoleUI.Prompt($"Price [{existing.Price:F2}]");
                decimal price = string.IsNullOrWhiteSpace(priceStr) ? existing.Price : decimal.Parse(priceStr);
                ViewCategoriesInline();
                string catStr = ConsoleUI.Prompt($"Category ID [{existing.CategoryId}]");
                int catId = string.IsNullOrWhiteSpace(catStr) ? existing.CategoryId : int.Parse(catStr);
                ViewSuppliersInline();
                string supStr = ConsoleUI.Prompt($"Supplier ID [{existing.SupplierId}]");
                int supId = string.IsNullOrWhiteSpace(supStr) ? existing.SupplierId : int.Parse(supStr);
                string threshStr = ConsoleUI.Prompt($"Low Stock Threshold [{existing.LowStockThreshold}]");
                int threshold = string.IsNullOrWhiteSpace(threshStr) ? existing.LowStockThreshold : int.Parse(threshStr);
                _manager.UpdateProduct(id, name, desc, price, catId, supId, threshold);
                ConsoleUI.Success("Product updated successfully!");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.PressAnyKey();
        }

        static void DeleteProduct()
        {
            ConsoleUI.DrawSectionTitle("DELETE PRODUCT");
            try
            {
                int id = ConsoleUI.PromptInt("Enter Product ID to delete", 1);
                var product = _manager.GetProductById(id);
                if (product == null) { ConsoleUI.Error("Product not found."); ConsoleUI.PressAnyKey(); return; }
                ConsoleUI.Warning($"You are about to delete: {product.Name}");
                string confirm = ConsoleUI.Prompt("Type 'YES' to confirm");
                if (confirm.Trim().ToUpper() == "YES")
                { _manager.DeleteProduct(id); ConsoleUI.Success("Product deleted successfully."); }
                else ConsoleUI.Info("Deletion cancelled.");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.PressAnyKey();
        }

        static void StockOperationsMenu()
        {
            while (true)
            {
                Console.Clear(); ConsoleUI.DrawHeader("STOCK OPERATIONS");
                ConsoleUI.MenuItem(1, "Restock Product (Add Stock)");
                ConsoleUI.MenuItem(2, "Deduct Stock (Issue / Sell)");
                ConsoleUI.MenuItemStr("0", "Back"); ConsoleUI.DrawLine();
                string choice = ConsoleUI.Prompt("Select option");
                switch (choice.Trim())
                {
                    case "1": RestockProduct(); break;
                    case "2": DeductStock(); break;
                    case "0": return;
                    default: ConsoleUI.Error("Invalid option."); ConsoleUI.PressAnyKey(); break;
                }
            }
        }

        static void RestockProduct()
        {
            ConsoleUI.DrawSectionTitle("RESTOCK PRODUCT");
            try
            {
                int id = ConsoleUI.PromptInt("Product ID", 1);
                var product = _manager.GetProductById(id);
                if (product == null) { ConsoleUI.Error("Product not found."); ConsoleUI.PressAnyKey(); return; }
                ConsoleUI.Info($"  Current stock: {product.Quantity}  |  {product.Name}");
                int qty = ConsoleUI.PromptInt("Quantity to add", 1);
                string remarks = ConsoleUI.Prompt("Remarks (optional)");
                _manager.RestockProduct(id, qty, remarks);
                ConsoleUI.Success($"Restocked! New quantity: {_manager.GetProductById(id).Quantity}");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.PressAnyKey();
        }

        static void DeductStock()
        {
            ConsoleUI.DrawSectionTitle("DEDUCT STOCK");
            try
            {
                int id = ConsoleUI.PromptInt("Product ID", 1);
                var product = _manager.GetProductById(id);
                if (product == null) { ConsoleUI.Error("Product not found."); ConsoleUI.PressAnyKey(); return; }
                ConsoleUI.Info($"  Current stock: {product.Quantity}  |  {product.Name}");
                int qty = ConsoleUI.PromptInt("Quantity to deduct", 1, product.Quantity);
                string remarks = ConsoleUI.Prompt("Remarks (optional)");
                _manager.DeductStock(id, qty, remarks);
                var updated = _manager.GetProductById(id);
                ConsoleUI.Success($"Stock deducted! Remaining: {updated.Quantity}");
                if (updated.IsLowStock) ConsoleUI.Warning($"LOW STOCK ALERT: {updated.Name} is below threshold ({updated.LowStockThreshold})!");
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.PressAnyKey();
        }

        static void ReportsMenu()
        {
            while (true)
            {
                Console.Clear(); ConsoleUI.DrawHeader("REPORTS & ANALYTICS");
                ConsoleUI.MenuItem(1, "Transaction History (All)");
                ConsoleUI.MenuItem(2, "Transaction History (By Product)");
                ConsoleUI.MenuItem(3, "Low Stock Items");
                ConsoleUI.MenuItem(4, "Total Inventory Value");
                ConsoleUI.MenuItemStr("0", "Back"); ConsoleUI.DrawLine();
                string choice = ConsoleUI.Prompt("Select option");
                switch (choice.Trim())
                {
                    case "1": ViewAllTransactions(); break;
                    case "2": ViewTransactionsByProduct(); break;
                    case "3": ViewLowStockItems(); break;
                    case "4": ViewTotalInventoryValue(); break;
                    case "0": return;
                    default: ConsoleUI.Error("Invalid option."); ConsoleUI.PressAnyKey(); break;
                }
            }
        }

        static void ViewAllTransactions()
        {
            ConsoleUI.DrawSectionTitle("TRANSACTION HISTORY");
            var txns = _manager.GetAllTransactions();
            if (txns.Count == 0) ConsoleUI.Warning("No transactions recorded.");
            else
            {
                ConsoleUI.Info($"  Total records: {txns.Count}\n");
                txns.Sort((a, b) => b.Id.CompareTo(a.Id));
                foreach (var t in txns) ConsoleUI.Info(t.ToString());
            }
            ConsoleUI.PressAnyKey();
        }

        static void ViewTransactionsByProduct()
        {
            ConsoleUI.DrawSectionTitle("TRANSACTIONS BY PRODUCT");
            try
            {
                int id = ConsoleUI.PromptInt("Product ID", 1);
                var product = _manager.GetProductById(id);
                if (product == null) { ConsoleUI.Error("Product not found."); ConsoleUI.PressAnyKey(); return; }
                var txns = _manager.GetTransactionsByProduct(id);
                ConsoleUI.Info($"\n  Product: {product.Name} | Records: {txns.Count}\n");
                if (txns.Count == 0) ConsoleUI.Warning("No transactions for this product.");
                else { txns.Sort((a, b) => b.Id.CompareTo(a.Id)); foreach (var t in txns) ConsoleUI.Info(t.ToString()); }
            }
            catch (Exception ex) { ConsoleUI.Error(ex.Message); }
            ConsoleUI.PressAnyKey();
        }

        static void ViewLowStockItems()
        {
            ConsoleUI.DrawSectionTitle("LOW STOCK ITEMS");
            var lowStock = _manager.GetLowStockProducts();
            if (lowStock.Count == 0) ConsoleUI.Success("All products are sufficiently stocked!");
            else
            {
                ConsoleUI.Warning($"  {lowStock.Count} item(s) are low on stock:\n");
                PrintProductTableHeader();
                foreach (var p in lowStock) PrintProductRow(p);
                PrintProductTableFooter();
            }
            ConsoleUI.PressAnyKey();
        }

        static void ViewTotalInventoryValue()
        {
            ConsoleUI.DrawSectionTitle("TOTAL INVENTORY VALUE");
            var products = _manager.GetAllProducts();
            decimal total = _manager.GetTotalInventoryValue();
            ConsoleUI.Info($"  Products: {products.Count} | Total units: {products.Sum(p => p.Quantity):N0}");
            Console.WriteLine();
            ConsoleUI.WriteLineColored($"  TOTAL INVENTORY VALUE: {total:C}", ConsoleColor.Green);
            Console.WriteLine();
            ConsoleUI.Info("  Breakdown:");
            foreach (var p in products)
                ConsoleUI.Info($"    {p.Name,-28} {p.Quantity,5} x {p.Price,10:C} = {p.TotalValue,12:C}");
            ConsoleUI.PressAnyKey();
        }

        static void PrintProductTableHeader()
        {
            ConsoleUI.DrawLine();
            ConsoleUI.WriteLineColored(
                $"  {"ID",-4} {"Name",-22} {"Price",10} {"Qty",6} {"Threshold",10} {"Category",-12} {"Low?",5}",
                ConsoleColor.White);
            ConsoleUI.DrawLine();
        }
        static void PrintProductRow(Product p)
        {
            var cat = _manager.GetCategoryById(p.CategoryId);
            string catName = cat?.Name ?? "N/A";
            string lowFlag = p.IsLowStock ? "YES" : "no";
            ConsoleColor color = p.IsLowStock ? ConsoleColor.Yellow : ConsoleColor.Gray;
            ConsoleUI.WriteLineColored(
                $"  {p.Id,-4} {p.Name,-22} {p.Price,10:C} {p.Quantity,6} {p.LowStockThreshold,10} {catName,-12} {lowFlag,5}",
                color);
        }
        static void PrintProductTableFooter() => ConsoleUI.DrawLine();
        static void ViewCategoriesInline()
        {
            ConsoleUI.Info("  Available Categories:");
            foreach (var c in _manager.GetAllCategories()) ConsoleUI.Info($"    {c.Id}. {c.Name}");
        }
        static void ViewSuppliersInline()
        {
            ConsoleUI.Info("  Available Suppliers:");
            foreach (var s in _manager.GetAllSuppliers()) ConsoleUI.Info($"    {s.Id}. {s.Name}");
        }
    }
}
