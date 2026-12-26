using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedVietsGreenData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Rau ăn lá hữu cơ", "Cải xanh, rau muống, xà lách, cải bó xôi canh tác hữu cơ" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Củ quả tươi VietGAP", "Cà rốt, khoai tây, bí đỏ, cà chua đạt chuẩn VietGAP" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trái cây nội địa theo mùa", "Xoài cát, bưởi da xanh, cam sành, thanh long tươi ngon" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trái cây nhập khẩu sạch", "Táo Envy, nho xanh không hạt, kiwi vàng, lê Hàn Quốc" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nấm tươi & Thảo mộc", "Nấm hương, nấm đùi gà, nấm kim châm, rau thơm gia vị" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Gạo sạch & Ngũ cốc", "Gạo ST25, gạo lứt huyết rồng, đậu xanh, yến mạch hữu cơ" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trứng & Thịt sạch", "Trứng gà ta thả vườn, thịt heo hữu cơ, ức gà sạch" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Thủy hải sản tươi sạch", "Tôm sú sinh thái, cá hồi phi lê, cá basa tươi bảo quản lạnh" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Sữa hạt & Sản phẩm từ sữa", "Sữa hạt óc chó, sữa đậu nành hữu cơ, sữa tươi thanh trùng" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Mật ong & Đặc sản vùng miền", "Mật ong hoa rừng, phấn hoa, tinh bột nghệ, chè Thái Nguyên" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Gia vị hữu cơ tự nhiên", "Nước mắm truyền thống, muối hồng Himalaya, tiêu đen Phú Quốc, dầu oliu" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nông sản sấy khô & Hạt dinh dưỡng", "Hạt điều rang mộc, macca Đắk Lắk, mít sấy giòn, nho khô" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Trà thảo mộc & Nước ép sạch", "Trà hoa cúc, trà atiso Đà Lạt, nước ép trái cây nguyên chất" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Thực phẩm sơ chế đóng khay", "Rau củ cắt sẵn, salad trộn tươi, bộ gia vị nấu canh" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Vật tư đóng gói sinh học", "Túi phân hủy sinh học, khay giấy, màng bọc thực phẩm, tem nhãn QR" });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 36000m, 18000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 45000m, 3, 15000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 48000m, 2, 24000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 64000m, 32000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 66000m, 3, 22000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 70000m, 2, 35000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 56000m, 2, 28000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 87000m, 3, 29000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 156000m, 2, 78000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 120000m, 60000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 96000m, 3, 32000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 76000m, 2, 38000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 270000m, 2, 135000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 126000m, 3, 42000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 195000m, 1, 195000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints" },
                values: new object[] { 36000m, "VG20261001-001", 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 45000m, "VG20261001-002", 4, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                columns: new[] { "FinalAmount", "OrderCode", "TotalItems" },
                values: new object[] { 48000m, "VG20261001-003", 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints" },
                values: new object[] { 64000m, "VG20261002-001", 6 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 66000m, "VG20261002-002", 6, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 70000m, "VG20261003-001", 7, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 56000m, "VG20261003-002", 5, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 87000m, "VG20261004-001", 8, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 156000m, "VG20261004-002", 15, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints" },
                values: new object[] { 120000m, "VG20261005-001", 12 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 96000m, "VG20261005-002", 9, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 76000m, "VG20261006-001", 7, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 270000m, "VG20261006-002", 27, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 126000m, "VG20261007-001", 12, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 195000m, "VG20261007-002", 19, 1 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "893601001001", 12000m, "Rau cải xanh hữu cơ 300g", 18000m, 85 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893601001002", 10000m, "Rau muống sạch VietGAP 500g", 15000m, 120, "Bó" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "893601001003", 16000m, "Xà lách lô lô xanh thủy canh 250g", 24000m, 12 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "Unit" },
                values: new object[] { "893601001004", 22000m, "Cải bó xôi hữu cơ Đà Lạt 300g", 32000m, "Gói" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893601002001", 14000m, "Cà rốt Đà Lạt VietGAP 500g", 22000m, 140, "Túi" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893601002002", 24000m, "Khoai tây vàng Đà Lạt 1kg", 35000m, 95, "Kg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893601002003", 18000m, "Bí đỏ hồ lô hữu cơ 1kg", 28000m, 70, "Kg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893601002004", 19000m, "Cà chua bi đỏ VietGAP 300g", 29000m, 15, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893601003001", 55000m, "Xoài cát Hòa Lộc loại 1", 78000m, 50, "Kg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893601003002", 42000m, "Bưởi da xanh Bến Tre", 60000m, 45, "Quả" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893601003003", 22000m, "Cam sành Vĩnh Long 1kg", 32000m, 10, "Kg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893601003004", 25000m, "Thanh long ruột đỏ VietGAP", 38000m, 80, "Kg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893601004001", 95000m, "Táo Envy New Zealand size lớn", 135000m, 65, "Kg" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893601005001", 5, 28000m, "Nấm đùi gà tươi sạch 300g", 42000m, 55, "Khay" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893601006001", 6, 145000m, "Gạo ST25 hữu cơ VietsGreen 5kg", 195000m, 40, "Túi" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Bánh kẹo & Đồ ăn vặt", "Snack khoai tây, bánh quy bơ, kẹo trái cây" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Nước giải khát & Trà", "Nước ngọt lon, nước khoáng thiên nhiên, trà đóng chai" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Sữa & Sản phẩm từ sữa", "Sữa tươi, sữa đặc, sữa chua, phô mai" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Mì gói & Thực phẩm ăn liền", "Mì ăn liền, hủ tiếu, phở khô, cháo gói" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Gia vị & Dầu ăn", "Nước mắm, hạt nêm, dầu ăn, muối i-ốt" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đồ hộp & Chế biến sẵn", "Cá hộp, thịt hộp, pate, xúc xích ăn liền" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Hóa phẩm tẩy rửa", "Nước giặt xả, nước lau sàn, nước rửa chén" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Chăm sóc cá nhân", "Dầu gội, sữa tắm, kem đánh răng, xà phòng" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Đồ gia dụng tiện ích", "Màng bọc thực phẩm, túi rác, khăn giấy, pin" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Rau củ tươi sạch", "Rau xanh và củ quả tươi dùng hằng ngày" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Thịt tươi & Thủy sản", "Thịt, gia cầm và thủy sản bảo quản lạnh" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Thực phẩm đông lạnh", "Bánh bao, há cảo, cá viên và thực phẩm đông lạnh" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Cà phê & Ngũ cốc", "Cà phê hòa tan, yến mạch và ngũ cốc dinh dưỡng" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Văn phòng phẩm mini", "Bút, vở và vật dụng văn phòng cơ bản" });

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15,
                columns: new[] { "CategoryName", "Description" },
                values: new object[] { "Vật tư đóng gói POS", "Bao bì, giấy in hóa đơn và tem nhãn" });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 1,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 25000m, 12500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 2,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 135000m, 1, 135000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 3,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 45000m, 3, 15000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 4,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 108000m, 54000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 5,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 40000m, 4, 10000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 6,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 30000m, 5, 6000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 7,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 33000m, 3, 11000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 8,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 29000m, 2, 14500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 9,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 34500m, 1, 34500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 10,
                columns: new[] { "LineTotal", "UnitPrice" },
                values: new object[] { 78000m, 39000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 11,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 56000m, 2, 28000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 12,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 26000m, 1, 26000m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 13,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 45000m, 10, 4500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 14,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 34000m, 4, 8500m });

            migrationBuilder.UpdateData(
                table: "OrderDetails",
                keyColumn: "OrderDetailId",
                keyValue: 15,
                columns: new[] { "LineTotal", "Quantity", "UnitPrice" },
                values: new object[] { 42000m, 3, 14000m });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 1,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints" },
                values: new object[] { 25000m, "HD20261001-001", 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 2,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 135000m, "HD20261001-002", 13, 1 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 3,
                columns: new[] { "FinalAmount", "OrderCode", "TotalItems" },
                values: new object[] { 45000m, "HD20261001-003", 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 4,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints" },
                values: new object[] { 108000m, "HD20261002-001", 10 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 5,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 40000m, "HD20261002-002", 4, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 6,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 30000m, "HD20261003-001", 3, 5 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 7,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 33000m, "HD20261003-002", 3, 3 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 8,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 29000m, "HD20261004-001", 2, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 9,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 34500m, "HD20261004-002", 3, 1 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 10,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints" },
                values: new object[] { 78000m, "HD20261005-001", 7 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 11,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 56000m, "HD20261005-002", 5, 2 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 12,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 26000m, "HD20261006-001", 2, 1 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 13,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 45000m, "HD20261006-002", 4, 10 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 14,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 34000m, "HD20261007-001", 3, 4 });

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "OrderId",
                keyValue: 15,
                columns: new[] { "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[] { 42000m, "HD20261007-002", 4, 3 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "893456789001", 9000m, "Snack khoai tây gói 60g", 12500m, 150 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789002", 100000m, "Bánh quy bơ hộp thiếc 454g", 135000m, 40, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity" },
                values: new object[] { "893456789003", 10000m, "Kẹo dẻo hương trái cây 90g", 15000m, 120 });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "Unit" },
                values: new object[] { "893456789004", 38000m, "Bánh chocopie hộp 12 cái", 54000m, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789005", 7000m, "Nước ngọt cola lon 320ml", 10000m, 320, "Lon" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789006", 3500m, "Nước khoáng chai 500ml", 6000m, 200, "Chai" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789007", 7500m, "Trà xanh chai 455ml", 11000m, 180, "Chai" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789008", 10000m, "Nước tăng lực lon 250ml", 14500m, 150, "Lon" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789009", 27000m, "Sữa tươi tiệt trùng hộp 1L", 34500m, 85, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789010", 30000m, "Phô mai hộp 8 miếng", 39000m, 60, "Hộp" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789011", 20000m, "Sữa chua ăn lốc 4 hộp", 28000m, 14, "Lốc" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789012", 18500m, "Sữa đặc có đường lon 380g", 26000m, 110, "Lon" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                columns: new[] { "Barcode", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789013", 3000m, "Mì tôm chua cay gói 75g", 4500m, 500, "Gói" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789014", 4, 6000m, "Phở bò gói 68g", 8500m, 140, "Gói" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                columns: new[] { "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[] { "893456789015", 4, 10000m, "Mì trộn tương đen gói 115g", 14000m, 80, "Gói" });
        }
    }
}
