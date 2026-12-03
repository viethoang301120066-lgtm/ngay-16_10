using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace InventoryManager.DTO
{
    public class InventoryProductDTO : INotifyPropertyChanged
    {
        private string _productId = string.Empty;
        private string _productName = string.Empty;
        private string _categoryName = string.Empty;
        private decimal _unitPrice;
        private int _quantity;
        private string? _imagePath;

        public event PropertyChangedEventHandler? PropertyChanged;

        public string ProductId
        {
            get => _productId;
            set { if (_productId != value) { _productId = value; OnPropertyChanged(); } }
        }

        public string ProductName
        {
            get => _productName;
            set { if (_productName != value) { _productName = value; OnPropertyChanged(); } }
        }

        public string CategoryName
        {
            get => _categoryName;
            set { if (_categoryName != value) { _categoryName = value; OnPropertyChanged(); } }
        }

        public decimal UnitPrice
        {
            get => _unitPrice;
            set
            {
                if (_unitPrice != value)
                {
                    _unitPrice = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalValue));
                }
            }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity != value)
                {
                    _quantity = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(TotalValue));
                }
            }
        }

        public decimal TotalValue => UnitPrice * Quantity;

        public string? ImagePath
        {
            get => _imagePath;
            set
            {
                if (_imagePath != value)
                {
                    _imagePath = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(ImageDisplayName));
                }
            }
        }

        /// <summary>
        /// Chỉ hiển thị tên tệp ảnh trên DataGridView (không nạp đối tượng Image vào từng dòng để tối ưu hiệu năng).
        /// </summary>
        public string ImageDisplayName =>
            string.IsNullOrWhiteSpace(ImagePath) ? "(Chưa có ảnh)" : Path.GetFileName(ImagePath);

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
