using DeviceManager.DTO;

namespace DeviceManager.DAL
{
    public class DeviceDAL
    {
        private readonly List<DeviceCategoryDTO> _categories = new()
        {
            new DeviceCategoryDTO { CategoryId = 0, CategoryName = "-- Chọn loại thiết bị --" },
            new DeviceCategoryDTO { CategoryId = 1, CategoryName = "Điện thoại" },
            new DeviceCategoryDTO { CategoryId = 2, CategoryName = "Laptop" },
            new DeviceCategoryDTO { CategoryId = 3, CategoryName = "Máy tính bảng" },
            new DeviceCategoryDTO { CategoryId = 4, CategoryName = "Thiết bị mạng" },
            new DeviceCategoryDTO { CategoryId = 5, CategoryName = "Phụ kiện" }
        };

        private readonly List<DeviceDTO> _devices = new()
        {
            new DeviceDTO { DeviceId = "TB001", DeviceName = "iPhone 16 Pro 256GB", CategoryId = 1, CategoryName = "Điện thoại", Price = 28_990_000m, Quantity = 14 },
            new DeviceDTO { DeviceId = "TB002", DeviceName = "Laptop ASUS Zenbook 14 OLED", CategoryId = 2, CategoryName = "Laptop", Price = 24_500_000m, Quantity = 9 },
            new DeviceDTO { DeviceId = "TB003", DeviceName = "iPad Air M2 11 inch", CategoryId = 3, CategoryName = "Máy tính bảng", Price = 16_990_000m, Quantity = 12 },
            new DeviceDTO { DeviceId = "TB004", DeviceName = "Router Wi-Fi 6 TP-Link Archer AX73", CategoryId = 4, CategoryName = "Thiết bị mạng", Price = 2_650_000m, Quantity = 22 },
            new DeviceDTO { DeviceId = "TB005", DeviceName = "Bàn phím cơ Keychron K2 Pro", CategoryId = 5, CategoryName = "Phụ kiện", Price = 2_390_000m, Quantity = 18 }
        };

        private int _sequence = 5;

        public List<DeviceCategoryDTO> GetCategories() => _categories.ToList();

        public string GetCategoryName(int categoryId)
        {
            return _categories.FirstOrDefault(c => c.CategoryId == categoryId)?.CategoryName ?? string.Empty;
        }

        public List<DeviceDTO> GetAll() => _devices.ToList();

        public string PeekNextDeviceId() => $"TB{_sequence + 1:D3}";

        public string GenerateNextDeviceId()
        {
            _sequence++;
            return $"TB{_sequence:D3}";
        }

        public void Insert(DeviceDTO device)
        {
            _devices.Add(device);
        }

        public bool Update(DeviceDTO device)
        {
            var existing = _devices.FirstOrDefault(d =>
                string.Equals(d.DeviceId, device.DeviceId, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                return false;
            }

            existing.DeviceName = device.DeviceName;
            existing.CategoryId = device.CategoryId;
            existing.CategoryName = device.CategoryName;
            existing.Price = device.Price;
            existing.Quantity = device.Quantity;
            return true;
        }

        public bool Delete(string deviceId)
        {
            var existing = _devices.FirstOrDefault(d =>
                string.Equals(d.DeviceId, deviceId, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                return false;
            }

            _devices.Remove(existing);
            return true;
        }
    }
}
