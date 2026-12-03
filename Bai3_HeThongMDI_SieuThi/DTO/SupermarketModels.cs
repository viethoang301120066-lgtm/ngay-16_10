using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Supermarket.DTO
{
    public class SupermarketProductDTO : INotifyPropertyChanged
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
                    OnPropertyChanged(nameof(ImageFileName));
                }
            }
        }

        public string ImageFileName =>
            string.IsNullOrWhiteSpace(ImagePath) ? "(Chưa có ảnh)" : Path.GetFileName(ImagePath);

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RevenueReportRowDTO
    {
        public string BranchName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int OrderCount { get; set; }
        public decimal Revenue { get; set; }
        public double GrowthPercent { get; set; }
    }

    public class ReportProgressDTO
    {
        public int Percent { get; set; }
        public string StepDescription { get; set; } = string.Empty;
    }

    public class LiveOrderSyncDTO
    {
        public int SyncCycle { get; set; }
        public DateTime SyncedAt { get; set; }
        public string CounterName { get; set; } = string.Empty;
        public int NewOrders { get; set; }
        public decimal OrderRevenue { get; set; }
        public string Note { get; set; } = string.Empty;
    }
}
