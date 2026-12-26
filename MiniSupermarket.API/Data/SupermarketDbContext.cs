using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Product> Products => Set<Product>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasIndex(category => category.CategoryName).IsUnique();
            });

            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Rau ăn lá hữu cơ", Description = "Cải xanh, rau muống, xà lách, cải bó xôi canh tác hữu cơ" },
                new Category { CategoryId = 2, CategoryName = "Củ quả tươi VietGAP", Description = "Cà rốt, khoai tây, bí đỏ, cà chua đạt chuẩn VietGAP" },
                new Category { CategoryId = 3, CategoryName = "Trái cây nội địa theo mùa", Description = "Xoài cát, bưởi da xanh, cam sành, thanh long tươi ngon" },
                new Category { CategoryId = 4, CategoryName = "Trái cây nhập khẩu sạch", Description = "Táo Envy, nho xanh không hạt, kiwi vàng, lê Hàn Quốc" },
                new Category { CategoryId = 5, CategoryName = "Nấm tươi & Thảo mộc", Description = "Nấm hương, nấm đùi gà, nấm kim châm, rau thơm gia vị" },
                new Category { CategoryId = 6, CategoryName = "Gạo sạch & Ngũ cốc", Description = "Gạo ST25, gạo lứt huyết rồng, đậu xanh, yến mạch hữu cơ" },
                new Category { CategoryId = 7, CategoryName = "Trứng & Thịt sạch", Description = "Trứng gà ta thả vườn, thịt heo hữu cơ, ức gà sạch" },
                new Category { CategoryId = 8, CategoryName = "Thủy hải sản tươi sạch", Description = "Tôm sú sinh thái, cá hồi phi lê, cá basa tươi bảo quản lạnh" },
                new Category { CategoryId = 9, CategoryName = "Sữa hạt & Sản phẩm từ sữa", Description = "Sữa hạt óc chó, sữa đậu nành hữu cơ, sữa tươi thanh trùng" },
                new Category { CategoryId = 10, CategoryName = "Mật ong & Đặc sản vùng miền", Description = "Mật ong hoa rừng, phấn hoa, tinh bột nghệ, chè Thái Nguyên" },
                new Category { CategoryId = 11, CategoryName = "Gia vị hữu cơ tự nhiên", Description = "Nước mắm truyền thống, muối hồng Himalaya, tiêu đen Phú Quốc, dầu oliu" },
                new Category { CategoryId = 12, CategoryName = "Nông sản sấy khô & Hạt dinh dưỡng", Description = "Hạt điều rang mộc, macca Đắk Lắk, mít sấy giòn, nho khô" },
                new Category { CategoryId = 13, CategoryName = "Trà thảo mộc & Nước ép sạch", Description = "Trà hoa cúc, trà atiso Đà Lạt, nước ép trái cây nguyên chất" },
                new Category { CategoryId = 14, CategoryName = "Thực phẩm sơ chế đóng khay", Description = "Rau củ cắt sẵn, salad trộn tươi, bộ gia vị nấu canh" },
                new Category { CategoryId = 15, CategoryName = "Vật tư đóng gói sinh học", Description = "Túi phân hủy sinh học, khay giấy, màng bọc thực phẩm, tem nhãn QR" }
            );

            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Trần Văn Hoàng", PhoneNumber = "0903123456", Address = "123 Lê Lợi, Phường Bến Nghé, TP.HCM", RewardPoints = 120, MembershipRank = "Bạc" },
                new Customer { CustomerId = 2, CustomerName = "Nguyễn Thị Kim Loan", PhoneNumber = "0918234567", Address = "45 Điện Biên Phủ, Phường 25, TP.HCM", RewardPoints = 350, MembershipRank = "Vàng" },
                new Customer { CustomerId = 3, CustomerName = "Lê Minh Trí", PhoneNumber = "0977345678", Address = "88 Nam Kỳ Khởi Nghĩa, Phường Bến Thành, TP.HCM", RewardPoints = 45, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Quang Trung, Phường 10, TP.HCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "15 Phan Xích Long, Phường 2, TP.HCM", RewardPoints = 80, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Phường 4, TP.HCM", RewardPoints = 210, MembershipRank = "Bạc" },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Phường 12, TP.HCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Phường Tân Phong, TP.HCM", RewardPoints = 410, MembershipRank = "Vàng" },
                new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "79 Kinh Dương Vương, Phường An Lạc, TP.HCM", RewardPoints = 95, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Phường 2, TP.HCM", RewardPoints = 650, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "405 Lê Văn Khương, Phường Thới An, TP.HCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "123 Long Thuận, Phường Long Thạnh Mỹ, TP. Thủ Đức", RewardPoints = 180, MembershipRank = "Bạc" },
                new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "67 Lũy Bán Bích, Phường 8, TP.HCM", RewardPoints = 290, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Phường 4, TP.HCM", RewardPoints = 480, MembershipRank = "Vàng" },
                new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "89 An Dương Vương, Phường 4, TP.HCM", RewardPoints = 0, MembershipRank = "Chuẩn" }
            );

            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasIndex(product => product.Barcode).IsUnique();
                entity.Property(product => product.CostPrice).HasColumnType("decimal(18,2)");
                entity.Property(product => product.SellingPrice).HasColumnType("decimal(18,2)");
                entity.Property(product => product.Unit).HasDefaultValue("Cái");
                entity.ToTable(table =>
                {
                    table.HasCheckConstraint("CK_Products_CostPrice_NonNegative", "[CostPrice] >= 0");
                    table.HasCheckConstraint("CK_Products_SellingPrice_NonNegative", "[SellingPrice] >= 0");
                    table.HasCheckConstraint("CK_Products_StockQuantity_NonNegative", "[StockQuantity] >= 0");
                });
                entity.HasOne(product => product.Category)
                    .WithMany(category => category.Products)
                    .HasForeignKey(product => product.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "893601001001", ProductName = "Rau cải xanh hữu cơ 300g", CostPrice = 12000m, SellingPrice = 18000m, StockQuantity = 85, Unit = "Gói", CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "893601001002", ProductName = "Rau muống sạch VietGAP 500g", CostPrice = 10000m, SellingPrice = 15000m, StockQuantity = 120, Unit = "Bó", CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "893601001003", ProductName = "Xà lách lô lô xanh thủy canh 250g", CostPrice = 16000m, SellingPrice = 24000m, StockQuantity = 12, Unit = "Gói", CategoryId = 1 },
                new Product { ProductId = 4, Barcode = "893601001004", ProductName = "Cải bó xôi hữu cơ Đà Lạt 300g", CostPrice = 22000m, SellingPrice = 32000m, StockQuantity = 60, Unit = "Gói", CategoryId = 1 },
                new Product { ProductId = 5, Barcode = "893601002001", ProductName = "Cà rốt Đà Lạt VietGAP 500g", CostPrice = 14000m, SellingPrice = 22000m, StockQuantity = 140, Unit = "Túi", CategoryId = 2 },
                new Product { ProductId = 6, Barcode = "893601002002", ProductName = "Khoai tây vàng Đà Lạt 1kg", CostPrice = 24000m, SellingPrice = 35000m, StockQuantity = 95, Unit = "Kg", CategoryId = 2 },
                new Product { ProductId = 7, Barcode = "893601002003", ProductName = "Bí đỏ hồ lô hữu cơ 1kg", CostPrice = 18000m, SellingPrice = 28000m, StockQuantity = 70, Unit = "Kg", CategoryId = 2 },
                new Product { ProductId = 8, Barcode = "893601002004", ProductName = "Cà chua bi đỏ VietGAP 300g", CostPrice = 19000m, SellingPrice = 29000m, StockQuantity = 15, Unit = "Hộp", CategoryId = 2 },
                new Product { ProductId = 9, Barcode = "893601003001", ProductName = "Xoài cát Hòa Lộc loại 1", CostPrice = 55000m, SellingPrice = 78000m, StockQuantity = 50, Unit = "Kg", CategoryId = 3 },
                new Product { ProductId = 10, Barcode = "893601003002", ProductName = "Bưởi da xanh Bến Tre", CostPrice = 42000m, SellingPrice = 60000m, StockQuantity = 45, Unit = "Quả", CategoryId = 3 },
                new Product { ProductId = 11, Barcode = "893601003003", ProductName = "Cam sành Vĩnh Long 1kg", CostPrice = 22000m, SellingPrice = 32000m, StockQuantity = 10, Unit = "Kg", CategoryId = 3 },
                new Product { ProductId = 12, Barcode = "893601003004", ProductName = "Thanh long ruột đỏ VietGAP", CostPrice = 25000m, SellingPrice = 38000m, StockQuantity = 80, Unit = "Kg", CategoryId = 3 },
                new Product { ProductId = 13, Barcode = "893601004001", ProductName = "Táo Envy New Zealand size lớn", CostPrice = 95000m, SellingPrice = 135000m, StockQuantity = 65, Unit = "Kg", CategoryId = 4 },
                new Product { ProductId = 14, Barcode = "893601005001", ProductName = "Nấm đùi gà tươi sạch 300g", CostPrice = 28000m, SellingPrice = 42000m, StockQuantity = 55, Unit = "Khay", CategoryId = 5 },
                new Product { ProductId = 15, Barcode = "893601006001", ProductName = "Gạo ST25 hữu cơ VietsGreen 5kg", CostPrice = 145000m, SellingPrice = 195000m, StockQuantity = 40, Unit = "Túi", CategoryId = 6 }
            );

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasIndex(customer => customer.PhoneNumber).IsUnique();
                entity.Property(customer => customer.RewardPoints).HasDefaultValue(0);
                entity.Property(customer => customer.MembershipRank).HasDefaultValue("Chuẩn");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(user => user.Username).IsUnique();
                entity.Property(user => user.IsActive).HasDefaultValue(true);
            });

            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "AQAAAAIAAYagAAAAECTujOuzrG1wDC3bKS3ilx64P1Y/ACXbXYCMrVAO3css1/MDhDqdFEIXv4uui/BSDw==", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "manager01", PasswordHash = "AQAAAAIAAYagAAAAEJOBpqMchEURL9/uaxtCZN34CGBAhQ9PPQUk7ratEJi1wP/qC7sAbP40i9VMAjyWBg==", FullName = "Trần Cửa Hàng Trưởng", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier", PasswordHash = "AQAAAAIAAYagAAAAELJ1sR1bJkPtxf1Eo2AsqwUcFBr0SHtXW9O5HLaaOOf9P/PJBRsM/aEkkhtNenlYSg==", FullName = "Lê Thu Ngân 1", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier01", PasswordHash = "AQAAAAIAAYagAAAAEFmO/BuPoNXz4f7gIVSqp6UINIxwQktMGnULm6o8R+9XNXi0QiBP2yp7ji31B9ilQw==", FullName = "Phạm Thu Ngân 2", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier02", PasswordHash = "AQAAAAIAAYagAAAAEB6eHzbwiAyvs87Cz80TW2AT4qSHdhWO62CXcU29ANAuDuQdtL/39oHk7yuvGfZf2g==", FullName = "Hoàng Thu Ngân 3", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier03", PasswordHash = "AQAAAAIAAYagAAAAEHmYFb0m9TZ1KekfMzo5vU9wHVj96isEiapsCWHiusdjqFYJUqxgLbRNK57LZD1n5Q==", FullName = "Vũ Thu Ngân 4", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier04", PasswordHash = "AQAAAAIAAYagAAAAEEXMCBhYzkAhwiEGE3y1eizL4n377r2f+HrrdvnaECmPQwYM9isUULFalmXyYkUEiQ==", FullName = "Đỗ Thu Ngân 5", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier05", PasswordHash = "AQAAAAIAAYagAAAAEJsRZPRoL/gKgPbf6S6NIVGwNMU4Ro71YQmvBLQjk9l9/CYrhXWZeAzO4B1F40gN6g==", FullName = "Ngô Thu Ngân 6", Role = "Cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier06", PasswordHash = "AQAAAAIAAYagAAAAENyTvmX2XO2ry/Djj276iNm8TJi7XXNKnB53pckmW4xYk+nQAYycsb9JgKtqG7EXEA==", FullName = "Bùi Thu Ngân 7", Role = "Cashier", IsActive = true },
                new User { UserId = 10, Username = "warehouse01", PasswordHash = "AQAAAAIAAYagAAAAENK9fVistVNB1upg+jVWg0N2+H3Fjotg4mHK8phV68RBRTfrnpZMwDTOTFCrYgcI/A==", FullName = "Đặng Thủ Kho 1", Role = "Warehouse", IsActive = true },
                new User { UserId = 11, Username = "warehouse02", PasswordHash = "AQAAAAIAAYagAAAAECrMfKw9oUlDH1u3D/4+Fa3rXC6/miQe2kIlnb1wu9l1QxgXcRrrXGjGib03wygJiA==", FullName = "Trương Thủ Kho 2", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "warehouse03", PasswordHash = "AQAAAAIAAYagAAAAEIGA7NZNYgjRbYgH6rYHga6//IIAp3r8t1V2+doWd8iVBtm1vqWnvNCZFHsZSfB3gA==", FullName = "Lý Kiểm Kê", Role = "Warehouse", IsActive = true },
                new User { UserId = 13, Username = "cashier07", PasswordHash = "AQAAAAIAAYagAAAAEC1gt94AHogyg0sECixYTUImsx4NKNBi7RaHep2bDM3RvDNDEAhq5h4ubP3haCrftg==", FullName = "Mai Thu Ngân 8", Role = "Cashier", IsActive = true },
                new User { UserId = 14, Username = "cashier08", PasswordHash = "AQAAAAIAAYagAAAAEBbI6lZRDyBQBDXOScic+8dSHLvuT9DcjT6PIHMFPDOY6e31C3E3NDZbnsm903liFg==", FullName = "Dương Thu Ngân 9", Role = "Cashier", IsActive = true },
                new User { UserId = 15, Username = "staff_lock", PasswordHash = "AQAAAAIAAYagAAAAEB0Ztv9JMgpwx5+QypM3T1dIDn4ll4rzmMpKPz2qJ+xHdhlsHWw6taicTLm1zkU5Bg==", FullName = "Hồ Nhân Viên Tạm Khóa", Role = "Cashier", IsActive = false }
            );

            modelBuilder.Entity<Order>(entity =>
            {
                entity.HasIndex(order => order.OrderCode).IsUnique();
                entity.Property(order => order.OrderCode).IsUnicode(false).HasMaxLength(50);
                entity.Property(order => order.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.Property(order => order.RewardPoints).HasDefaultValue(0);
                entity.Property(order => order.FinalAmount).HasColumnType("decimal(18,2)");
                entity.HasOne(order => order.Customer)
                    .WithMany(customer => customer.Orders)
                    .HasForeignKey(order => order.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "VG20261001-001", CreatedDate = new DateTime(2026, 10, 1, 8, 30, 0), CustomerId = 1, CashierUsername = "cashier01", TotalItems = 2, FinalAmount = 36000m, RewardPoints = 3 },
                new Order { OrderId = 2, OrderCode = "VG20261001-002", CreatedDate = new DateTime(2026, 10, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 45000m, RewardPoints = 4 },
                new Order { OrderId = 3, OrderCode = "VG20261001-003", CreatedDate = new DateTime(2026, 10, 1, 10, 0, 0), CustomerId = 3, CashierUsername = "cashier02", TotalItems = 2, FinalAmount = 48000m, RewardPoints = 4 },
                new Order { OrderId = 4, OrderCode = "VG20261002-001", CreatedDate = new DateTime(2026, 10, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", TotalItems = 2, FinalAmount = 64000m, RewardPoints = 6 },
                new Order { OrderId = 5, OrderCode = "VG20261002-002", CreatedDate = new DateTime(2026, 10, 2, 11, 20, 0), CustomerId = 5, CashierUsername = "cashier03", TotalItems = 3, FinalAmount = 66000m, RewardPoints = 6 },
                new Order { OrderId = 6, OrderCode = "VG20261003-001", CreatedDate = new DateTime(2026, 10, 3, 14, 10, 0), CustomerId = 6, CashierUsername = "cashier03", TotalItems = 2, FinalAmount = 70000m, RewardPoints = 7 },
                new Order { OrderId = 7, OrderCode = "VG20261003-002", CreatedDate = new DateTime(2026, 10, 3, 16, 40, 0), CustomerId = 7, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 56000m, RewardPoints = 5 },
                new Order { OrderId = 8, OrderCode = "VG20261004-001", CreatedDate = new DateTime(2026, 10, 4, 9, 5, 0), CustomerId = 8, CashierUsername = "cashier04", TotalItems = 3, FinalAmount = 87000m, RewardPoints = 8 },
                new Order { OrderId = 9, OrderCode = "VG20261004-002", CreatedDate = new DateTime(2026, 10, 4, 13, 30, 0), CustomerId = 9, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 156000m, RewardPoints = 15 },
                new Order { OrderId = 10, OrderCode = "VG20261005-001", CreatedDate = new DateTime(2026, 10, 5, 10, 50, 0), CustomerId = 10, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 120000m, RewardPoints = 12 },
                new Order { OrderId = 11, OrderCode = "VG20261005-002", CreatedDate = new DateTime(2026, 10, 5, 17, 15, 0), CustomerId = 11, CashierUsername = "cashier06", TotalItems = 3, FinalAmount = 96000m, RewardPoints = 9 },
                new Order { OrderId = 12, OrderCode = "VG20261006-001", CreatedDate = new DateTime(2026, 10, 6, 8, 20, 0), CustomerId = 12, CashierUsername = "cashier06", TotalItems = 2, FinalAmount = 76000m, RewardPoints = 7 },
                new Order { OrderId = 13, OrderCode = "VG20261006-002", CreatedDate = new DateTime(2026, 10, 6, 15, 0, 0), CustomerId = 13, CashierUsername = "cashier07", TotalItems = 2, FinalAmount = 270000m, RewardPoints = 27 },
                new Order { OrderId = 14, OrderCode = "VG20261007-001", CreatedDate = new DateTime(2026, 10, 7, 12, 10, 0), CustomerId = 14, CashierUsername = "cashier07", TotalItems = 3, FinalAmount = 126000m, RewardPoints = 12 },
                new Order { OrderId = 15, OrderCode = "VG20261007-002", CreatedDate = new DateTime(2026, 10, 7, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier", TotalItems = 1, FinalAmount = 195000m, RewardPoints = 19 }
            );

            modelBuilder.Entity<OrderDetail>(entity =>
            {
                entity.Property(detail => detail.UnitPrice).HasColumnType("decimal(18,2)");
                entity.Property(detail => detail.LineTotal).HasColumnType("decimal(18,2)");
                entity.ToTable(table =>
                    table.HasCheckConstraint("CK_OrderDetails_Quantity_Positive", "[Quantity] > 0"));
                entity.HasOne(detail => detail.Order)
                    .WithMany(order => order.OrderDetails)
                    .HasForeignKey(detail => detail.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(detail => detail.Product)
                    .WithMany(product => product.OrderDetails)
                    .HasForeignKey(detail => detail.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 18000m, LineTotal = 36000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 3, UnitPrice = 15000m, LineTotal = 45000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 2, UnitPrice = 24000m, LineTotal = 48000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 2, UnitPrice = 32000m, LineTotal = 64000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 3, UnitPrice = 22000m, LineTotal = 66000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 2, UnitPrice = 35000m, LineTotal = 70000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 2, UnitPrice = 28000m, LineTotal = 56000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 3, UnitPrice = 29000m, LineTotal = 87000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 2, UnitPrice = 78000m, LineTotal = 156000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 2, UnitPrice = 60000m, LineTotal = 120000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 3, UnitPrice = 32000m, LineTotal = 96000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 2, UnitPrice = 38000m, LineTotal = 76000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 2, UnitPrice = 135000m, LineTotal = 270000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 3, UnitPrice = 42000m, LineTotal = 126000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 1, UnitPrice = 195000m, LineTotal = 195000m }
            );
        }
    }
}
