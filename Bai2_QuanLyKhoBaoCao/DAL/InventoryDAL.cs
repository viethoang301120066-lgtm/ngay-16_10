using InventoryManager.DTO;

namespace InventoryManager.DAL
{
    public class InventoryDAL
    {
        private static readonly List<string> Categories = new()
        {
            "-- Chọn loại sản phẩm --",
            "Laptop",
            "Màn hình",
            "Linh kiện",
            "Thiết bị văn phòng",
            "Phụ kiện"
        };

        private readonly List<InventoryProductDTO> _products = new()
        {
            new InventoryProductDTO { ProductId = "KH001", ProductName = "Laptop Dell Latitude 5440", CategoryName = "Laptop", UnitPrice = 22_500_000m, Quantity = 12, ImagePath = null },
            new InventoryProductDTO { ProductId = "KH002", ProductName = "Màn hình LG UltraWide 29 inch", CategoryName = "Màn hình", UnitPrice = 6_490_000m, Quantity = 18, ImagePath = null },
            new InventoryProductDTO { ProductId = "KH003", ProductName = "Ổ cứng SSD Samsung 990 PRO 1TB", CategoryName = "Linh kiện", UnitPrice = 2_950_000m, Quantity = 35, ImagePath = null },
            new InventoryProductDTO { ProductId = "KH004", ProductName = "Máy in Laser HP Neverstop 1000w", CategoryName = "Thiết bị văn phòng", UnitPrice = 4_350_000m, Quantity = 8, ImagePath = null },
            new InventoryProductDTO { ProductId = "KH005", ProductName = "Tai nghe Bluetooth JBL Tune 770NC", CategoryName = "Phụ kiện", UnitPrice = 2_190_000m, Quantity = 25, ImagePath = null }
        };

        private int _sequence = 5;

        public List<string> GetCategories() => Categories.ToList();

        public List<InventoryProductDTO> GetAll() => _products.ToList();

        public string PeekNextId() => $"KH{_sequence + 1:D3}";

        public string GenerateNextId()
        {
            _sequence++;
            return $"KH{_sequence:D3}";
        }

        public void Insert(InventoryProductDTO product) => _products.Add(product);

        public void ReplaceAll(IEnumerable<InventoryProductDTO> products)
        {
            _products.Clear();
            _products.AddRange(products);
            _sequence = Math.Max(_sequence, _products.Count);
        }

        public bool Delete(string productId)
        {
            var existing = _products.FirstOrDefault(p =>
                string.Equals(p.ProductId, productId, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                return false;
            }

            _products.Remove(existing);
            return true;
        }
    }
}
