using Supermarket.DTO;

namespace Supermarket.DAL
{
    public class SupermarketProductDAL
    {
        private static readonly object SyncRoot = new();
        private static readonly List<string> Categories = new()
        {
            "-- Chọn ngành hàng --",
            "Thực phẩm & Đồ uống",
            "Lương thực",
            "Hóa mỹ phẩm",
            "Điện gia dụng",
            "Đồ gia dụng"
        };

        private static readonly List<SupermarketProductDTO> Products = new()
        {
            new SupermarketProductDTO { ProductId = "ST001", ProductName = "Sữa tươi tiệt trùng Vinamilk 1L (Thùng 12 hộp)", CategoryName = "Thực phẩm & Đồ uống", UnitPrice = 395_000m, Quantity = 45 },
            new SupermarketProductDTO { ProductId = "ST002", ProductName = "Gạo ST25 Ông Cua túi 5kg", CategoryName = "Lương thực", UnitPrice = 215_000m, Quantity = 60 },
            new SupermarketProductDTO { ProductId = "ST003", ProductName = "Nước giặt OMO Matic 3.6kg", CategoryName = "Hóa mỹ phẩm", UnitPrice = 198_000m, Quantity = 38 },
            new SupermarketProductDTO { ProductId = "ST004", ProductName = "Nồi chiên không dầu Philips 4.1L", CategoryName = "Điện gia dụng", UnitPrice = 2_490_000m, Quantity = 14 },
            new SupermarketProductDTO { ProductId = "ST005", ProductName = "Bình giữ nhiệt Lock&Lock 800ml", CategoryName = "Đồ gia dụng", UnitPrice = 365_000m, Quantity = 28 }
        };

        private static int _sequence = 5;

        public List<string> GetCategories() => Categories.ToList();

        public List<SupermarketProductDTO> GetAll()
        {
            lock (SyncRoot)
            {
                return Products.ToList();
            }
        }

        public string PeekNextId()
        {
            lock (SyncRoot)
            {
                return $"ST{_sequence + 1:D3}";
            }
        }

        public string GenerateNextId()
        {
            lock (SyncRoot)
            {
                _sequence++;
                return $"ST{_sequence:D3}";
            }
        }

        public void Insert(SupermarketProductDTO product)
        {
            lock (SyncRoot)
            {
                Products.Add(product);
            }
        }

        public bool Delete(string productId)
        {
            lock (SyncRoot)
            {
                var found = Products.FirstOrDefault(p =>
                    string.Equals(p.ProductId, productId, StringComparison.OrdinalIgnoreCase));
                if (found == null) return false;
                Products.Remove(found);
                return true;
            }
        }
    }

    public class ReportDAL
    {
        public List<RevenueReportRowDTO> BuildMonthlyRevenueSnapshot()
        {
            return new List<RevenueReportRowDTO>
            {
                new RevenueReportRowDTO { BranchName = "Siêu thị Hà Đông", CategoryName = "Thực phẩm & Đồ uống", OrderCount = 4_218, Revenue = 1_485_200_000m, GrowthPercent = 12.4 },
                new RevenueReportRowDTO { BranchName = "Siêu thị Cầu Giấy", CategoryName = "Điện gia dụng", OrderCount = 1_640, Revenue = 2_190_500_000m, GrowthPercent = 18.6 },
                new RevenueReportRowDTO { BranchName = "Siêu thị Thanh Xuân", CategoryName = "Hóa mỹ phẩm", OrderCount = 3_115, Revenue = 895_400_000m, GrowthPercent = 8.2 },
                new RevenueReportRowDTO { BranchName = "Siêu thị Long Biên", CategoryName = "Lương thực", OrderCount = 2_890, Revenue = 742_800_000m, GrowthPercent = 6.9 },
                new RevenueReportRowDTO { BranchName = "Siêu thị Đống Đa", CategoryName = "Đồ gia dụng", OrderCount = 2_054, Revenue = 968_300_000m, GrowthPercent = 14.1 }
            };
        }
    }
}
