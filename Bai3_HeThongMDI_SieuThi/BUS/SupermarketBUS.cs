using System.Globalization;
using System.Text;
using Supermarket.DAL;
using Supermarket.DTO;

namespace Supermarket.BUS
{
    public class SupermarketProductBUS
    {
        private readonly SupermarketProductDAL _dal = new();

        public List<string> GetCategories() => _dal.GetCategories();
        public List<SupermarketProductDTO> GetAllProducts() => _dal.GetAll();
        public string GetNextProductIdPreview() => _dal.PeekNextId();

        public (bool Success, string Message, SupermarketProductDTO? Created) AddProduct(
            string name, string category, decimal price, int quantity, string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Tên sản phẩm không được để trống.", null);
            if (string.IsNullOrWhiteSpace(category) || category.StartsWith("--"))
                return (false, "Vui lòng chọn ngành hàng.", null);
            if (price < 0)
                return (false, "Đơn giá không được nhỏ hơn 0.", null);

            var item = new SupermarketProductDTO
            {
                ProductId = _dal.GenerateNextId(),
                ProductName = name.Trim(),
                CategoryName = category.Trim(),
                UnitPrice = price,
                Quantity = quantity,
                ImagePath = imagePath
            };
            _dal.Insert(item);
            return (true, $"Đã thêm sản phẩm '{item.ProductName}' ({item.ProductId}).", item);
        }

        public (bool Success, string Message) UpdateProduct(
            SupermarketProductDTO target, string name, string category, decimal price, int quantity, string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(name))
                return (false, "Tên sản phẩm không được để trống.");
            if (string.IsNullOrWhiteSpace(category) || category.StartsWith("--"))
                return (false, "Vui lòng chọn ngành hàng.");
            if (price < 0)
                return (false, "Đơn giá không được nhỏ hơn 0.");

            target.ProductName = name.Trim();
            target.CategoryName = category.Trim();
            target.UnitPrice = price;
            target.Quantity = quantity;
            target.ImagePath = imagePath;
            return (true, $"Đã cập nhật sản phẩm '{target.ProductId}'.");
        }

        public bool DeleteProduct(string productId) => _dal.Delete(productId);

        public void ExportToCsv(IEnumerable<SupermarketProductDTO> items, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("MaSP,TenSanPham,NganhHang,DonGia,SoLuong,ThanhTien");
            foreach (var p in items)
            {
                sb.AppendLine($"\"{p.ProductId}\",\"{p.ProductName.Replace("\"", "\"\"")}\",\"{p.CategoryName}\",{p.UnitPrice.ToString("0", CultureInfo.InvariantCulture)},{p.Quantity},{p.TotalValue.ToString("0", CultureInfo.InvariantCulture)}");
            }
            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }
    }

    public class RevenueReportBUS
    {
        private readonly ReportDAL _reportDal = new();
        private static readonly string[] Counters =
        {
            "Quầy POS 01 - Hà Đông",
            "Quầy POS 02 - Cầu Giấy",
            "Quầy POS 03 - Thanh Xuân",
            "Quầy POS 04 - Long Biên",
            "Quầy POS 05 - Đống Đa"
        };

        /// <summary>
        /// Scenario B: Tải báo cáo doanh thu bất đồng bộ (async/await + Task.Run + Task.Delay 3.5-4.5s)
        /// không khóa giao diện người dùng (UI Thread).
        /// </summary>
        public async Task<List<RevenueReportRowDTO>> LoadRevenueReportAsync(
            IProgress<ReportProgressDTO>? progress,
            CancellationToken cancellationToken)
        {
            return await Task.Run(async () =>
            {
                int steps = 80;
                for (int i = 1; i <= steps; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    await Task.Delay(50, cancellationToken).ConfigureAwait(false); // ~4.0 giây

                    int percent = (int)Math.Round(i * 100.0 / steps);
                    string desc = percent switch
                    {
                        <= 25 => "Đang kết nối máy chủ dữ liệu doanh thu các chi nhánh siêu thị...",
                        <= 55 => "Đang tổng hợp hàng trăm nghìn hóa đơn POS theo ngành hàng...",
                        <= 85 => "Đang tính toán tỷ lệ tăng trưởng doanh thu so với tháng trước...",
                        _ => "Đang hoàn thiện bảng báo cáo thống kê doanh thu..."
                    };

                    progress?.Report(new ReportProgressDTO
                    {
                        Percent = percent,
                        StepDescription = desc
                    });
                }

                return _reportDal.BuildMonthlyRevenueSnapshot();
            }, CancellationToken.None);
        }

        /// <summary>
        /// Scenario C: Sinh gói dữ liệu đồng bộ đơn hàng theo thời gian thực mỗi 2 giây từ Background Thread.
        /// </summary>
        public LiveOrderSyncDTO FetchLiveOrderSnapshot(int cycle, Random random)
        {
            string counter = Counters[random.Next(Counters.Length)];
            int newOrders = random.Next(2, 14);
            decimal revenue = newOrders * random.Next(180, 620) * 1_000m;

            return new LiveOrderSyncDTO
            {
                SyncCycle = cycle,
                SyncedAt = DateTime.Now,
                CounterName = counter,
                NewOrders = newOrders,
                OrderRevenue = revenue,
                Note = $"Đồng bộ thành công {newOrders} đơn hàng mới từ {counter}."
            };
        }
    }
}
