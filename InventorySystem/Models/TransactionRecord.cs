namespace InventorySystem.Models
{
    public enum TransactionType
    {
        StockIn, StockOut, ProductAdded, ProductUpdated, ProductDeleted
    }

    public class TransactionRecord
    {
        private int _id;
        public int Id
        {
            get => _id;
            set
            {
                if (value <= 0) throw new ArgumentException("Transaction ID must be positive.");
                _id = value;
            }
        }
        public int ProductId { get; private set; }
        public string ProductName { get; private set; }
        public TransactionType Type { get; private set; }
        public int QuantityChanged { get; private set; }
        public int QuantityBefore { get; private set; }
        public int QuantityAfter { get; private set; }
        public string PerformedBy { get; private set; }
        public string Remarks { get; private set; }
        public DateTime Timestamp { get; private set; }

        public TransactionRecord(int id, int productId, string productName, TransactionType type,
            int quantityChanged, int quantityBefore, int quantityAfter,
            string performedBy, string remarks = "")
        {
            Id = id; ProductId = productId;
            ProductName = productName ?? throw new ArgumentNullException(nameof(productName));
            Type = type; QuantityChanged = quantityChanged;
            QuantityBefore = quantityBefore; QuantityAfter = quantityAfter;
            PerformedBy = performedBy ?? "System";
            Remarks = remarks ?? string.Empty;
            Timestamp = DateTime.Now;
        }
        public override string ToString()
        {
            string typeLabel = Type switch
            {
                TransactionType.StockIn => "[+] STOCK IN ",
                TransactionType.StockOut => "[-] STOCK OUT",
                TransactionType.ProductAdded => "[*] ADDED    ",
                TransactionType.ProductUpdated => "[~] UPDATED  ",
                TransactionType.ProductDeleted => "[X] DELETED  ",
                _ => "[?] UNKNOWN  "
            };
            return $"#{_id:D4} | {Timestamp:yyyy-MM-dd HH:mm} | {typeLabel} | " +
                   $"Product: {ProductName} (ID:{ProductId}) | " +
                   $"Qty: {QuantityBefore} -> {QuantityAfter} ({(QuantityChanged >= 0 ? "+" : "")}{QuantityChanged}) | " +
                   $"By: {PerformedBy}" +
                   (string.IsNullOrEmpty(Remarks) ? "" : $" | Note: {Remarks}");
        }
    }
}