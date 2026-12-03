using DeviceManager.DAL;
using DeviceManager.DTO;

namespace DeviceManager.BUS
{
    public class DeviceBUS
    {
        private readonly DeviceDAL _dal = new();

        public List<DeviceCategoryDTO> GetCategories() => _dal.GetCategories();

        public List<DeviceDTO> GetAllDevices() => _dal.GetAll();

        public string GetNextDeviceIdPreview() => _dal.PeekNextDeviceId();

        public (bool Success, string Message, DeviceDTO? CreatedDevice) AddDevice(
            string deviceName, int categoryId, decimal price, int quantity)
        {
            if (string.IsNullOrWhiteSpace(deviceName))
            {
                return (false, "Tên thiết bị không được để trống.", null);
            }

            if (categoryId <= 0)
            {
                return (false, "Vui lòng chọn loại thiết bị.", null);
            }

            if (price < 0)
            {
                return (false, "Đơn giá không được nhỏ hơn 0.", null);
            }

            var newDevice = new DeviceDTO
            {
                DeviceId = _dal.GenerateNextDeviceId(),
                DeviceName = deviceName.Trim(),
                CategoryId = categoryId,
                CategoryName = _dal.GetCategoryName(categoryId),
                Price = price,
                Quantity = quantity
            };

            _dal.Insert(newDevice);
            return (true, $"Đã thêm thiết bị '{newDevice.DeviceName}' ({newDevice.DeviceId}).", newDevice);
        }

        public (bool Success, string Message) UpdateDevice(
            DeviceDTO target, string deviceName, int categoryId, decimal price, int quantity)
        {
            if (string.IsNullOrWhiteSpace(deviceName))
            {
                return (false, "Tên thiết bị không được để trống.");
            }

            if (categoryId <= 0)
            {
                return (false, "Vui lòng chọn loại thiết bị.");
            }

            if (price < 0)
            {
                return (false, "Đơn giá không được nhỏ hơn 0.");
            }

            target.DeviceName = deviceName.Trim();
            target.CategoryId = categoryId;
            target.CategoryName = _dal.GetCategoryName(categoryId);
            target.Price = price;
            target.Quantity = quantity;

            _dal.Update(target);
            return (true, $"Đã cập nhật thiết bị '{target.DeviceId}' thành công.");
        }

        public (bool Success, string Message) DeleteDevice(string deviceId)
        {
            if (!_dal.Delete(deviceId))
            {
                return (false, $"Không tìm thấy thiết bị '{deviceId}'.");
            }

            return (true, $"Đã xóa thiết bị '{deviceId}'.");
        }
    }
}
