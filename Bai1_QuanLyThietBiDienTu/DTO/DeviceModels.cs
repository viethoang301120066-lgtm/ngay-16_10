using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DeviceManager.DTO
{
    public class DeviceCategoryDTO
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    /// <summary>
    /// Thực thể Thiết bị Điện tử hỗ trợ INotifyPropertyChanged để đồng bộ Data Binding 2 chiều với BindingList&lt;T&gt;.
    /// </summary>
    public class DeviceDTO : INotifyPropertyChanged
    {
        private string _deviceId = string.Empty;
        private string _deviceName = string.Empty;
        private int _categoryId;
        private string _categoryName = string.Empty;
        private decimal _price;
        private int _quantity;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string DeviceId
        {
            get => _deviceId;
            set { if (_deviceId != value) { _deviceId = value; OnPropertyChanged(); } }
        }

        public string DeviceName
        {
            get => _deviceName;
            set { if (_deviceName != value) { _deviceName = value; OnPropertyChanged(); } }
        }

        public int CategoryId
        {
            get => _categoryId;
            set { if (_categoryId != value) { _categoryId = value; OnPropertyChanged(); } }
        }

        public string CategoryName
        {
            get => _categoryName;
            set { if (_categoryName != value) { _categoryName = value; OnPropertyChanged(); } }
        }

        public decimal Price
        {
            get => _price;
            set { if (_price != value) { _price = value; OnPropertyChanged(); } }
        }

        public int Quantity
        {
            get => _quantity;
            set { if (_quantity != value) { _quantity = value; OnPropertyChanged(); } }
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
