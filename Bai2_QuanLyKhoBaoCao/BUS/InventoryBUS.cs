using System.Globalization;
using System.Text;
using InventoryManager.DAL;
using InventoryManager.DTO;

namespace InventoryManager.BUS
{
    public class InventoryBUS
    {
        private readonly InventoryDAL _dal = new();

        public List<string> GetCategories() => _dal.GetCategories();

        public List<InventoryProductDTO> GetAllProducts() => _dal.GetAll();

        public string GetNextProductIdPreview() => _dal.PeekNextId();

        public (bool Success, string Message, InventoryProductDTO? Created) AddProduct(
            string productName, string categoryName, decimal unitPrice, int quantity, string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(productName))
            {
                return (false, "Tên sản phẩm không được để trống.", null);
            }

            if (string.IsNullOrWhiteSpace(categoryName) || categoryName.StartsWith("--"))
            {
                return (false, "Vui lòng chọn loại sản phẩm.", null);
            }

            if (unitPrice < 0)
            {
                return (false, "Đơn giá không được nhỏ hơn 0.", null);
            }

            var item = new InventoryProductDTO
            {
                ProductId = _dal.GenerateNextId(),
                ProductName = productName.Trim(),
                CategoryName = categoryName.Trim(),
                UnitPrice = unitPrice,
                Quantity = quantity,
                ImagePath = imagePath
            };

            _dal.Insert(item);
            return (true, $"Đã nhập kho sản phẩm '{item.ProductName}' ({item.ProductId}).", item);
        }

        public (bool Success, string Message) UpdateProduct(
            InventoryProductDTO target, string productName, string categoryName, decimal unitPrice, int quantity, string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(productName))
            {
                return (false, "Tên sản phẩm không được để trống.");
            }

            if (string.IsNullOrWhiteSpace(categoryName) || categoryName.StartsWith("--"))
            {
                return (false, "Vui lòng chọn loại sản phẩm.");
            }

            if (unitPrice < 0)
            {
                return (false, "Đơn giá không được nhỏ hơn 0.");
            }

            target.ProductName = productName.Trim();
            target.CategoryName = categoryName.Trim();
            target.UnitPrice = unitPrice;
            target.Quantity = quantity;
            target.ImagePath = imagePath;

            return (true, $"Đã cập nhật thông tin sản phẩm '{target.ProductId}'.");
        }

        public bool DeleteProduct(string productId) => _dal.Delete(productId);

        public void ExportToCsv(IEnumerable<InventoryProductDTO> products, string filePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("MaSP,TenSanPham,LoaiSanPham,DonGia,SoLuong,ThanhTien,DuongDanAnh");

            foreach (var p in products)
            {
                sb.AppendLine(string.Join(",",
                    EscapeCsv(p.ProductId),
                    EscapeCsv(p.ProductName),
                    EscapeCsv(p.CategoryName),
                    p.UnitPrice.ToString("0", CultureInfo.InvariantCulture),
                    p.Quantity.ToString(CultureInfo.InvariantCulture),
                    p.TotalValue.ToString("0", CultureInfo.InvariantCulture),
                    EscapeCsv(p.ImagePath ?? string.Empty)));
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        public List<InventoryProductDTO> ImportFromCsv(string filePath)
        {
            var imported = new List<InventoryProductDTO>();
            var lines = File.ReadAllLines(filePath, Encoding.UTF8);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                // Bỏ qua dòng tiêu đề nếu có
                if (i == 0 && (line.StartsWith("MaSP", StringComparison.OrdinalIgnoreCase) ||
                               line.StartsWith("ProductId", StringComparison.OrdinalIgnoreCase)))
                {
                    continue;
                }

                char delimiter = line.Contains(';') && !line.Contains(',') ? ';' : ',';
                var fields = ParseCsvLine(line, delimiter);
                if (fields.Count < 5)
                {
                    continue;
                }

                string id = fields[0].Trim();
                string name = fields[1].Trim();
                string category = fields[2].Trim();
                if (!decimal.TryParse(fields[3].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price))
                {
                    price = 0;
                }
                if (!int.TryParse(fields[4].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int qty))
                {
                    qty = 0;
                }
                string? imagePath = fields.Count >= 7 && !string.IsNullOrWhiteSpace(fields[6])
                    ? fields[6].Trim()
                    : (fields.Count == 6 && !decimal.TryParse(fields[5].Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out _)
                        ? fields[5].Trim()
                        : null);

                if (string.IsNullOrWhiteSpace(name))
                {
                    continue;
                }

                imported.Add(new InventoryProductDTO
                {
                    ProductId = string.IsNullOrWhiteSpace(id) ? _dal.GenerateNextId() : id,
                    ProductName = name,
                    CategoryName = string.IsNullOrWhiteSpace(category) ? "Phụ kiện" : category,
                    UnitPrice = Math.Max(0, price),
                    Quantity = Math.Max(0, qty),
                    ImagePath = imagePath
                });
            }

            if (imported.Count > 0)
            {
                _dal.ReplaceAll(imported);
            }

            return imported;
        }

        private static string EscapeCsv(string field)
        {
            if (field.Contains(',') || field.Contains(';') || field.Contains('"') || field.Contains('\n'))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }

        private static List<string> ParseCsvLine(string line, char delimiter)
        {
            var result = new List<string>();
            var current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (ch == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (ch == delimiter && !inQuotes)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(ch);
                }
            }

            result.Add(current.ToString());
            return result;
        }
    }
}
