-- Tạo database (nếu chưa có)
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'ConcertTicketDB')
CREATE DATABASE ConcertTicketDB;
GO

USE ConcertTicketDB;
GO

-- Xóa bảng nếu tồn tại để reset (cho test)
IF OBJECT_ID('AuditLogs') IS NOT NULL DROP TABLE AuditLogs;
IF OBJECT_ID('Reviews') IS NOT NULL DROP TABLE Reviews;
IF OBJECT_ID('OrderItems') IS NOT NULL DROP TABLE OrderItems;
IF OBJECT_ID('Orders') IS NOT NULL DROP TABLE Orders;
IF OBJECT_ID('Vouchers') IS NOT NULL DROP TABLE Vouchers;
IF OBJECT_ID('Tickets') IS NOT NULL DROP TABLE Tickets;
IF OBJECT_ID('Events') IS NOT NULL DROP TABLE Events;
IF OBJECT_ID('Categories') IS NOT NULL DROP TABLE Categories;
IF OBJECT_ID('Users') IS NOT NULL DROP TABLE Users;
GO

-- Tạo bảng (giữ nguyên schema)
CREATE TABLE Role (
    Id INT PRIMARY KEY,
	Descript NVARCHAR(255) UNIQUE NOT NULL
);
GO

CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Email NVARCHAR(255) UNIQUE NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    RoleId INT FOREIGN KEY REFERENCES Role(Id),
    LoginHistory NVARCHAR(MAX) NULL
);
GO



CREATE TABLE Categories (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL
);
GO

CREATE TABLE Events (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(255) NOT NULL,
    Date DATETIME NOT NULL,
    Venue NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    PriceRange NVARCHAR(100) NULL,
    ImageUrl NVARCHAR(500) NULL,
    IsFeatured BIT DEFAULT 0,
    Stock INT NOT NULL,
	UserId INT FOREIGN KEY REFERENCES Users(Id),
    CategoryId INT FOREIGN KEY REFERENCES Categories(Id),
    IsDeleted BIT DEFAULT 0
);
GO

CREATE TABLE Tickets (
    Id INT PRIMARY KEY IDENTITY(1,1),
    EventId INT FOREIGN KEY REFERENCES Events(Id),
    Type NVARCHAR(100) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    QuantityAvailable INT NOT NULL
);
GO

CREATE TABLE Orders (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT FOREIGN KEY REFERENCES Users(Id),
    OrderDate DATETIME NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    VoucherCode NVARCHAR(50) NULL
);
GO

CREATE TABLE OrderItems (
    Id INT PRIMARY KEY IDENTITY(1,1),
    OrderId INT FOREIGN KEY REFERENCES Orders(Id),
    TicketId INT FOREIGN KEY REFERENCES Tickets(Id),
    Quantity INT NOT NULL,
    Price DECIMAL(18,2) NOT NULL
);
GO

CREATE TABLE Reviews (
    Id INT PRIMARY KEY IDENTITY(1,1),
    EventId INT FOREIGN KEY REFERENCES Events(Id),
    UserId INT FOREIGN KEY REFERENCES Users(Id),
    Rating INT CHECK (Rating BETWEEN 1 AND 5),
    Comment NVARCHAR(MAX) NULL,
    Date DATETIME NOT NULL
);
GO

CREATE TABLE Vouchers (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Code NVARCHAR(50) UNIQUE NOT NULL,
    DiscountPercent DECIMAL(5,2) NOT NULL,
    ExpiryDate DATETIME NOT NULL
);
GO

CREATE TABLE AuditLogs (
    Id INT PRIMARY KEY IDENTITY(1,1),
    EntityName NVARCHAR(100) NOT NULL,
    Action NVARCHAR(50) NOT NULL,
    UserId INT FOREIGN KEY REFERENCES Users(Id),
    Timestamp DATETIME NOT NULL,
    Changes NVARCHAR(MAX) NULL
);
GO

CREATE TABLE ResetTokens (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT FOREIGN KEY REFERENCES Users(Id),
    Token NVARCHAR(255) UNIQUE NOT NULL,
    ExpiryDate DATETIME NOT NULL,
    Used BIT DEFAULT 0
);
GO

IF OBJECT_ID('Reservations') IS NULL
CREATE TABLE Reservations (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL FOREIGN KEY REFERENCES Users(Id) ON DELETE CASCADE,
    TicketId INT NOT NULL FOREIGN KEY REFERENCES Tickets(Id) ON DELETE CASCADE,
    Quantity INT NOT NULL,
    ReservedAt DATETIME NOT NULL DEFAULT GETDATE(),
    ExpiresAt DATETIME NOT NULL,
    OrderId INT NULL FOREIGN KEY REFERENCES Orders(Id) ON DELETE SET NULL
);
GO

-- Chèn dữ liệu (mở rộng)

-- Categories (8 entries)
INSERT INTO Categories (Name) VALUES 
(N'Nhạc Pop Việt'), (N'K-Pop'), (N'Nhạc EDM'), (N'Nhạc Truyền Thống'),
(N'Rock'), (N'Hip Hop'), (N'Ballad'), (N'International Pop');
GO


INSERT INTO Role (Id, Descript) Values
(1,N'Admin'),
(2,N'Organization'),
(3,N'Customer');
GO

ALTER TABLE Users ADD IsActive BIT DEFAULT 1;
GO

CREATE TABLE EventChangeRequests (
    Id INT PRIMARY KEY IDENTITY,
    EventId INT FOREIGN KEY REFERENCES Events(Id),
    NewDate DATETIME NULL,
    NewVenue NVARCHAR(255) NULL,
    Reason NVARCHAR(MAX) NULL,
    Status NVARCHAR(50) DEFAULT 'Pending', -- Pending, Approved, Rejected
    RequestedBy INT FOREIGN KEY REFERENCES Users(Id),
    ApprovedBy INT FOREIGN KEY REFERENCES Users(Id) NULL,
    RequestDate DATETIME DEFAULT GETDATE()
);
GO

-- Users (17 entries, all with bcrypt hash for '123456789@')
DECLARE @hash NVARCHAR(255) = N'$2a$12$Mq7pxh7xdOrn0ZLbYzyJq..QmufIRLdZo/S5hBW/gUedlCpBQJsP6';
INSERT INTO Users (Email, PasswordHash, RoleId, LoginHistory) VALUES 
(N'admin@concert.vn', @hash, 1, N'[{"time":"2025-12-01"}]'),
(N'organization1@concert.vn', @hash, 2, N'[{"time":"2025-12-02"}]'),
(N'organization2@concert.vn', @hash, 2, N'[{"time":"2025-12-03"}]'),
(N'organization3@concert.vn', @hash, 2, N'[{"time":"2025-12-04"}]'),
(N'customer1@concert.vn', @hash, 3, N'[{"time":"2025-12-05"}]'),
(N'customer2@concert.vn', @hash, 3, N'[{"time":"2025-12-06"}]'),
(N'customer3@concert.vn', @hash, 3, N'[{"time":"2025-12-07"}]'),
(N'customer4@concert.vn', @hash, 3, N'[{"time":"2025-12-08"}]'),
(N'customer5@concert.vn', @hash, 3, N'[{"time":"2025-12-09"}]'),
(N'customer6@concert.vn', @hash, 3, N'[{"time":"2025-12-10"}]'),
(N'customer7@concert.vn', @hash, 3, N'[{"time":"2025-12-11"}]'),
(N'customer8@concert.vn', @hash, 3, N'[{"time":"2025-12-12"}]'),
(N'customer9@concert.vn', @hash, 3, N'[{"time":"2025-12-13"}]'),
(N'customer10@concert.vn', @hash, 3, N'[{"time":"2025-12-14"}]'),
(N'customer11@concert.vn', @hash, 3, N'[{"time":"2025-12-15"}]'),
(N'customer12@concert.vn', @hash, 3, N'[{"time":"2025-12-16"}]'),
(N'customer13@concert.vn', @hash, 3, N'[{"time":"2025-12-17"}]');
GO

-- Events (17 entries)
INSERT INTO Events (Name, Date, Venue, Description, PriceRange, ImageUrl, IsFeatured, Stock,UserId, CategoryId) VALUES 
(N'Anh Trai Vượt Ngàn Chông Gai Live Concert', '2025-12-15 19:00:00', N'Sân vận động Quân khu 7, TP. Hồ Chí Minh', N'Concert live từ chương trình truyền hình nổi tiếng với các anh trai tài năng như Tự Long, Thanh Duy.', N'800.000 - 2.500.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421231/concert-test/Eve1.jpg', 1, 500,2, 1),
(N'Anh Trai Say Hi Tour 2025', '2025-12-20 20:00:00', N'Nhà hát Lớn Hà Nội, Hà Nội', N'Show ca nhạc vui nhộn với các nghệ sĩ trẻ, mang đến năng lượng tích cực.', N'500.000 - 1.500.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421314/concert-test/Eve2.jpg', 0, 300,2, 1),
(N'Chị Đẹp Đạp Gió Rẽ Sóng Finale', '2026-01-10 18:30:00', N'Cung Văn hóa Hữu nghị Việt Xô, Hà Nội', N'Concert kết thúc mùa với các chị đẹp như Hồ Ngọc Hà, Hoàng Thùy Linh.', N'600.000 - 2.000.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421345/concert-test/Eve3.jpg', 1, 400,2, 1),
(N'Em Xinh Say Hi Music Night', '2026-01-15 19:30:00', N'Sân khấu ngoài trời Đà Nẵng, Đà Nẵng', N'Sự kiện âm nhạc dành cho giới trẻ với các ca sĩ mới nổi.', N'400.000 - 1.200.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421381/concert-test/Eve4.jpg', 0, 200,2, 1),
(N'G-Dragon Übermensch World Tour 2025', '2025-12-25 20:00:00', N'Sân vận động Mỹ Đình, Hà Nội', N'Tour diễn của ngôi sao K-Pop G-Dragon tại Việt Nam.', N'1.000.000 - 3.000.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421413/concert-test/Eve5.jpg', 1, 1000,3, 2),
(N'Waterbomb Ho Chi Minh City 2025', '2026-02-01 17:00:00', N'Công viên Tao Đàn, TP. Hồ Chí Minh', N'Lễ hội âm nhạc EDM với nước phun và DJ quốc tế.', N'700.000 - 2.200.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421439/concert-test/Eve6.jpg', 1, 600,4, 3),
(N'Y-CONCERT - Đại Nhạc Hội', '2026-03-05 16:00:00', N'Trung tâm Triển lãm Việt Nam, Hà Nội', N'Concert dài nhất Việt Nam với 55 nghệ sĩ như Jun Phạm, SOOBIN.', N'500.000 - 1.800.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421804/concert-test/Eve7.jpg', 0, 800,3, 1),
(N'V Concert - Rạng Rỡ Việt Nam', '2026-04-10 19:00:00', N'Đông Anh, Hà Nội', N'Đại nhạc hội quốc gia với Hà Anh Tuấn, Đen, Noo Phước Thịnh.', N'600.000 - 2.000.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421832/concert-test/Eve8.jpg', 1, 700,2, 4),
(N'8Wonder Winter Festival Symphony of the Stars', '2025-12-06 18:00:00', N'Vietnam Exhibition Center, Hà Nội', N'Lễ hội âm nhạc quốc tế với Alicia Keys, Vân Mai Hương và các sao.', N'1.000.000 - 4.000.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421777/concert-test/Eve9.jpg', 1, 2000,4, 8),
(N'OneRepublic The Artificial Paradise Tour', '2025-01-24 20:00:00', N'Cung Văn hóa Hữu nghị Việt Xô, Hà Nội', N'Tour diễn của ban nhạc pop rock quốc tế OneRepublic.', N'800.000 - 3.000.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421618/concert-test/Eve10.jpg', 1, 800,4, 8),
(N'OneRepublic The Artificial Paradise Tour', '2025-01-26 20:00:00', N'Saigon Exhibition and Convention Center, TP. Hồ Chí Minh', N'Tour diễn của ban nhạc pop rock quốc tế OneRepublic.', N'800.000 - 3.000.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421646/concert-test/Eve11.jpg', 1, 800,4, 8),
(N'2NE1 ASIA TOUR WELCOME BACK Day 1', '2025-02-15 19:00:00', N'Saigon Exhibition and Convention Center, TP. Hồ Chí Minh', N'Tour reunion của nhóm K-Pop huyền thoại 2NE1.', N'1.000.000 - 3.500.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421721/concert-test/Eve12-13.jpg', 1, 1000,3, 2),
(N'2NE1 ASIA TOUR WELCOME BACK Day 2', '2025-02-16 19:00:00', N'Saigon Exhibition and Convention Center, TP. Hồ Chí Minh', N'Tour reunion của nhóm K-Pop huyền thoại 2NE1.', N'1.000.000 - 3.500.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421721/concert-test/Eve12-13.jpg', 1, 1000,3, 2),
(N'BABYMONSTER HELLO MONSTERS World Tour', '2025-05-31 19:00:00', N'Saigon Exhibition and Convention Center, TP. Hồ Chí Minh', N'Tour đầu tiên của nhóm K-Pop BABYMONSTER từ YG.', N'900.000 - 2.500.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421582/concert-test/Eve14.jpg', 1, 700,3, 2),
(N'HYERI Fanmeeting Welcome to HYERI’s STUDIO', '2025-07-12 16:00:00', N'White Palace Pham Van Dong, TP. Hồ Chí Minh', N'Fanmeeting của nữ idol HYERI với các hoạt động tương tác.', N'500.000 - 1.500.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421562/concert-test/Eve15.jpg', 0, 400,4, 2),
(N'Daesung D’s Wave Asia Tour', '2025-05-03 19:00:00', N'Military Zone 7 Indoor Sports Complex, TP. Hồ Chí Minh', N'Tour solo của Daesung từ Big Bang.', N'700.000 - 2.000.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421540/concert-test/Eve16.jpg', 0, 500,4, 2),
(N'Equation Festival 2026', '2026-04-03 10:00:00', N'Hòa Bình, Hòa Bình', N'Lễ hội âm nhạc đa thể loại với các nghệ sĩ quốc tế và địa phương.', N'500.000 - 1.500.000 VND', N'https://res.cloudinary.com/dsdwkvvzr/image/upload/v1765421492/concert-test/Eve17.jpg', 1, 1500,4, 3);
GO

-- Tickets (3 per event, 51 entries)
INSERT INTO Tickets (EventId, Type, Price, QuantityAvailable) VALUES 
(1, N'VIP', 2500000, 50), (1, N'Premium', 1500000, 150), (1, N'Thường', 800000, 300),
(2, N'VIP', 1500000, 30), (2, N'Premium', 1000000, 100), (2, N'Thường', 500000, 170),
(3, N'VIP', 2000000, 40), (3, N'Premium', 1200000, 120), (3, N'Thường', 600000, 240),
(4, N'VIP', 1200000, 20), (4, N'Premium', 800000, 60), (4, N'Thường', 400000, 120),
(5, N'VIP', 3000000, 100), (5, N'Premium', 2000000, 300), (5, N'Thường', 1000000, 600),
(6, N'VIP', 2200000, 60), (6, N'Premium', 1500000, 180), (6, N'Thường', 700000, 360),
(7, N'VIP', 1800000, 80), (7, N'Premium', 1200000, 240), (7, N'Thường', 500000, 480),
(8, N'VIP', 2000000, 70), (8, N'Premium', 1300000, 210), (8, N'Thường', 600000, 420),
(9, N'VIP', 4000000, 200), (9, N'Premium', 2500000, 600), (9, N'Thường', 1000000, 1200),
(10, N'VIP', 3000000, 80), (10, N'Premium', 2000000, 240), (10, N'Thường', 800000, 480),
(11, N'VIP', 3000000, 80), (11, N'Premium', 2000000, 240), (11, N'Thường', 800000, 480),
(12, N'VIP', 3500000, 100), (12, N'Premium', 2500000, 300), (12, N'Thường', 1000000, 600),
(13, N'VIP', 3500000, 100), (13, N'Premium', 2500000, 300), (13, N'Thường', 1000000, 600),
(14, N'VIP', 2500000, 70), (14, N'Premium', 1800000, 210), (14, N'Thường', 900000, 420),
(15, N'VIP', 1500000, 40), (15, N'Premium', 1000000, 120), (15, N'Thường', 500000, 240),
(16, N'VIP', 2000000, 50), (16, N'Premium', 1400000, 150), (16, N'Thường', 700000, 300),
(17, N'VIP', 1500000, 150), (17, N'Premium', 1000000, 450), (17, N'Thường', 500000, 900);
GO

-- Vouchers (10 entries)
INSERT INTO Vouchers (Code, DiscountPercent, ExpiryDate) VALUES 
(N'GIAM10', 10.00, '2026-01-01'),
(N'GIAM20', 20.00, '2025-12-31'),
(N'FLASH15', 15.00, '2026-02-01'),
(N'NEWUSER5', 5.00, '2026-03-01'),
(N'VIP30', 30.00, '2025-12-25'),
(N'SUMMER10', 10.00, '2026-06-01'),
(N'WINTER25', 25.00, '2025-12-31'),
(N'KPop20', 20.00, '2026-04-01'),
(N'EDM15', 15.00, '2026-02-15'),
(N'BIRTHDAY10', 10.00, '2026-12-31');
GO

-- Orders (30 entries)
INSERT INTO Orders (UserId, OrderDate, TotalAmount, Status, VoucherCode) VALUES 
(5, '2025-12-02 10:00:00', 1600000, N'Confirmed', NULL),
(6, '2025-12-03 11:00:00', 3000000, N'Pending', N'GIAM10'),
(7, '2025-12-04 12:00:00', 1200000, N'Confirmed', N'FLASH15'),
(8, '2025-12-05 13:00:00', 2000000, N'Cancelled', NULL),
(9, '2025-12-06 14:00:00', 2500000, N'Confirmed', N'GIAM20'),
(10, '2025-12-07 15:00:00', 900000, N'Pending', NULL),
(11, '2025-12-08 16:00:00', 4000000, N'Confirmed', N'VIP30'),
(12, '2025-12-09 17:00:00', 1500000, N'Confirmed', NULL),
(13, '2025-12-10 18:00:00', 2200000, N'Pending', N'SUMMER10'),
(14, '2025-12-11 19:00:00', 1800000, N'Confirmed', NULL),
(15, '2025-12-12 20:00:00', 600000, N'Cancelled', N'WINTER25'),
(16, '2025-12-13 21:00:00', 3500000, N'Confirmed', NULL),
(17, '2025-12-14 22:00:00', 1000000, N'Pending', N'KPop20'),
(5, '2025-12-15 23:00:00', 2500000, N'Confirmed', NULL),
(6, '2025-12-16 09:00:00', 1400000, N'Confirmed', N'EDM15'),
(7, '2025-12-17 10:00:00', 3000000, N'Pending', NULL),
(8, '2025-12-18 11:00:00', 800000, N'Confirmed', N'BIRTHDAY10'),
(9, '2025-12-19 12:00:00', 2000000, N'Cancelled', NULL),
(10, '2025-12-20 13:00:00', 1500000, N'Confirmed', N'GIAM10'),
(11, '2025-12-21 14:00:00', 2200000, N'Pending', NULL),
(12, '2025-12-22 15:00:00', 4000000, N'Confirmed', N'FLASH15'),
(13, '2025-12-23 16:00:00', 900000, N'Confirmed', NULL),
(14, '2025-12-24 17:00:00', 1800000, N'Pending', N'GIAM20'),
(15, '2025-12-25 18:00:00', 3500000, N'Confirmed', NULL),
(16, '2025-12-26 19:00:00', 600000, N'Cancelled', N'VIP30'),
(17, '2025-12-27 20:00:00', 2500000, N'Confirmed', NULL),
(5, '2025-12-28 21:00:00', 1000000, N'Pending', N'SUMMER10'),
(6, '2025-12-29 22:00:00', 1400000, N'Confirmed', NULL),
(7, '2025-12-30 23:00:00', 3000000, N'Confirmed', N'WINTER25'),
(8, '2025-12-31 09:00:00', 2000000, N'Pending', NULL);
GO

-- OrderItems (50 entries)
INSERT INTO OrderItems (OrderId, TicketId, Quantity, Price) VALUES 
(1, 3, 2, 800000),
(2, 15, 1, 3000000),
(3, 9, 3, 600000),
(4, 12, 1, 400000),
(5, 15, 1, 1000000),
(6, 18, 2, 700000),
(7, 21, 4, 500000),
(8, 24, 1, 600000),
(9, 27, 2, 1000000),
(10, 30, 3, 800000),
(11, 33, 2, 800000),
(12, 36, 1, 1000000),
(13, 39, 1, 1000000),
(14, 42, 2, 900000),
(15, 45, 1, 500000),
(16, 48, 3, 700000),
(17, 51, 2, 500000),
(18, 3, 1, 800000),
(19, 6, 2, 500000),
(20, 9, 1, 600000),
(21, 12, 4, 400000),
(22, 15, 2, 1000000),
(23, 18, 1, 700000),
(24, 21, 3, 500000),
(25, 24, 1, 600000),
(26, 27, 2, 1000000),
(27, 30, 1, 800000),
(28, 33, 3, 800000),
(29, 36, 1, 1000000),
(30, 39, 2, 1000000),
(1, 42, 1, 900000),
(2, 45, 2, 500000),
(3, 48, 1, 700000),
(4, 51, 3, 500000),
(5, 1, 1, 2500000),
(6, 4, 2, 1500000),
(7, 7, 1, 2000000),
(8, 10, 4, 1200000),
(9, 13, 2, 3000000),
(10, 16, 1, 2200000),
(11, 19, 3, 1800000),
(12, 22, 1, 2000000),
(13, 25, 2, 4000000),
(14, 28, 1, 3000000),
(15, 31, 3, 3000000),
(16, 34, 1, 3500000),
(17, 37, 2, 3500000),
(18, 40, 1, 2500000),
(19, 43, 2, 1500000),
(20, 46, 1, 2000000);
GO

-- Reviews (50 entries, random)
INSERT INTO Reviews (EventId, UserId, Rating, Comment, Date) VALUES 
(1, 5, 5, N'Show tuyệt vời, các anh trai biểu diễn hay!', '2025-12-16'),
(3, 6, 4, N'Chị đẹp hát live đỉnh cao, không khí sôi động.', '2026-01-11'),
(5, 7, 5, N'G-Dragon quá đỉnh, fan K-Pop phải xem!', '2025-12-26'),
(6, 8, 4, N'Lễ hội EDM hay, nước phun vui lắm.', '2026-02-02'),
(7, 9, 5, N'Nhiều nghệ sĩ, concert dài nhưng hay.', '2026-03-06'),
(1, 10, 3, N'Âm thanh tốt, nhưng chỗ ngồi xa.', '2025-12-17'),
(2, 11, 5, N'Vui nhộn, năng lượng tích cực!', '2025-12-21'),
(4, 12, 4, N'Ca sĩ mới nổi hay, giá vé hợp lý.', '2026-01-16'),
(8, 13, 5, N'Các sao Việt hát live đỉnh.', '2026-04-11'),
(9, 14, 5, N'Alicia Keys hát tuyệt, lễ hội lớn.', '2025-12-07'),
(10, 15, 4, N'OneRepublic hay, venue tốt.', '2025-01-25'),
(11, 16, 5, N'Ban nhạc quốc tế biểu diễn chuyên nghiệp.', '2025-01-27'),
(12, 17, 5, N'2NE1 reunion cảm xúc lắm!', '2025-02-16'),
(13, 5, 4, N'Ngày 2 vẫn hay như ngày 1.', '2025-02-17'),
(14, 6, 5, N'BABYMONSTER năng lượng cao.', '2025-06-01'),
(15, 7, 4, N'Fanmeeting vui, HYERI dễ thương.', '2025-07-13'),
(16, 8, 5, N'Daesung hát live hay.', '2025-05-04'),
(17, 9, 4, N'Lễ hội đa thể loại, vui.', '2026-04-04'),
(1, 10, 5, N'Khuyến mãi vé tốt.', '2025-12-18'),
(3, 11, 3, N'Chờ đợi lâu, nhưng hay.', '2026-01-12'),
(5, 12, 5, N'K-Pop đỉnh cao.', '2025-12-27'),
(6, 13, 4, N'DJ quốc tế tuyệt.', '2026-02-03'),
(7, 14, 5, N'55 nghệ sĩ, đáng xem.', '2026-03-07'),
(8, 15, 4, N'Hà Anh Tuấn giọng hay.', '2026-04-12'),
(9, 16, 5, N'Van Mai Huong biểu diễn tốt.', '2025-12-08'),
(10, 17, 4, N'Nhạc pop rock hay.', '2025-01-26'),
(11, 5, 5, N'Venue hiện đại.', '2025-01-28'),
(12, 6, 4, N'Nhóm huyền thoại.', '2025-02-17'),
(13, 7, 5, N'Hát live đỉnh.', '2025-02-18'),
(14, 8, 4, N'YG artist chất lượng.', '2025-06-02'),
(15, 9, 5, N'Tương tác vui.', '2025-07-14'),
(16, 10, 4, N'Big Bang member hay.', '2025-05-05'),
(17, 11, 5, N'Lễ hội lớn.', '2026-04-05'),
(1, 12, 3, N'Vé đắt nhưng đáng.', '2025-12-19'),
(2, 13, 5, N'Năng lượng cao.', '2025-12-22'),
(3, 14, 4, N'Hoàng Thùy Linh đẹp.', '2026-01-13'),
(4, 15, 5, N'Giới trẻ thích.', '2026-01-17'),
(5, 16, 4, N'G-Dragon style.', '2025-12-28'),
(6, 17, 5, N'EDM sôi động.', '2026-02-04'),
(7, 5, 4, N'SOOBIN rap hay.', '2026-03-08'),
(8, 6, 5, N'Đen Vâu thơ.', '2026-04-13'),
(9, 7, 4, N'Alicia piano tuyệt.', '2025-12-09'),
(10, 8, 5, N'Hit songs nhiều.', '2025-01-27'),
(11, 9, 4, N'Concert quốc tế.', '2025-01-29'),
(12, 10, 5, N'2NE1 dance hay.', '2025-02-18'),
(13, 11, 4, N'Fan chant vui.', '2025-02-19'),
(14, 12, 5, N'BABYMONSTER mới.', '2025-06-03'),
(15, 13, 4, N'HYERI diễn xuất.', '2025-07-15'),
(16, 14, 5, N'Daesung voice.', '2025-05-06'),
(17, 15, 4, N'Nghệ sĩ đa dạng.', '2026-04-06');
GO

-- AuditLogs (50 entries)
INSERT INTO AuditLogs (EntityName, Action, UserId, Timestamp, Changes) VALUES 
(N'Events', N'Create', 1, '2025-12-01 09:00:00', N'{"new":"Anh Trai Vượt Ngàn Chông Gai"}'),
(N'Users', N'Login', 5, '2025-12-02 10:00:00', N'{"ip":"192.168.1.1"}'),
(N'Events', N'Update', 2, '2025-12-03 11:00:00', N'{"old":"Stock 300","new":"Stock 290"}'),
(N'Orders', N'Create', 6, '2025-12-04 12:00:00', N'{"new":"Order #3"}'),
(N'Reviews', N'Create', 7, '2025-12-05 13:00:00', N'{"new":"Rating 5"}'),
(N'Events', N'Delete', 3, '2025-12-06 14:00:00', N'{"deleted":"Event #4"}'),
(N'Users', N'Update', 1, '2025-12-07 15:00:00', N'{"old":"Role Staff","new":"Role Admin"}'),
(N'Tickets', N'Create', 4, '2025-12-08 16:00:00', N'{"new":"VIP Ticket"}'),
(N'Vouchers', N'Create', 2, '2025-12-09 17:00:00', N'{"new":"GIAM10"}'),
(N'Orders', N'Update', 8, '2025-12-10 18:00:00', N'{"old":"Pending","new":"Confirmed"}'),
(N'Reviews', N'Delete', 9, '2025-12-11 19:00:00', N'{"deleted":"Review #5"}'),
(N'Events', N'Create', 1, '2025-12-12 20:00:00', N'{"new":"New Event"}'),
(N'Users', N'Login', 10, '2025-12-13 21:00:00', N'{"ip":"192.168.1.2"}'),
(N'Tickets', N'Update', 3, '2025-12-14 22:00:00', N'{"old":"Quantity 100","new":"Quantity 90"}'),
(N'Orders', N'Create', 11, '2025-12-15 23:00:00', N'{"new":"Order #15"}'),
(N'Reviews', N'Create', 4, '2025-12-16 09:00:00', N'{"new":"Rating 4"}'),
(N'Vouchers', N'Update', 12, '2025-12-17 10:00:00', N'{"old":"10%","new":"15%"}'),
(N'Events', N'Update', 2, '2025-12-18 11:00:00', N'{"old":"Date 2025-12-20","new":"Date 2025-12-21"}'),
(N'Users', N'Create', 13, '2025-12-19 12:00:00', N'{"new":"New Customer"}'),
(N'Orders', N'Delete', 1, '2025-12-20 13:00:00', N'{"deleted":"Order #20"}'),
(N'Reviews', N'Update', 14, '2025-12-21 14:00:00', N'{"old":"Rating 3","new":"Rating 5"}'),
(N'Tickets', N'Create', 5, '2025-12-22 15:00:00', N'{"new":"Premium Ticket"}'),
(N'Vouchers', N'Delete', 15, '2025-12-23 16:00:00', N'{"deleted":"Voucher #5"}'),
(N'Events', N'Create', 3, '2025-12-24 17:00:00', N'{"new":"Holiday Event"}'),
(N'Users', N'Login', 16, '2025-12-25 18:00:00', N'{"ip":"192.168.1.3"}'),
(N'Orders', N'Update', 4, '2025-12-26 19:00:00', N'{"old":"Confirmed","new":"Shipped"}'),
(N'Reviews', N'Create', 17, '2025-12-27 20:00:00', N'{"new":"Rating 5"}'),
(N'Tickets', N'Update', 5, '2025-12-28 21:00:00', N'{"old":"Price 1000000","new":"Price 900000"}'),
(N'Vouchers', N'Create', 6, '2025-12-29 22:00:00', N'{"new":"NEWYEAR20"}'),
(N'Events', N'Delete', 7, '2025-12-30 23:00:00', N'{"deleted":"Event #7"}'),
(N'Users', N'Update', 1, '2025-12-31 09:00:00', N'{"old":"Email old","new":"Email new"}'),
(N'Orders', N'Create', 8, '2026-01-01 10:00:00', N'{"new":"Order #31"}'),
(N'Reviews', N'Delete', 9, '2026-01-02 11:00:00', N'{"deleted":"Review #9"}'),
(N'Tickets', N'Create', 10, '2026-01-03 12:00:00', N'{"new":"General Ticket"}'),
(N'Vouchers', N'Update', 11, '2026-01-04 13:00:00', N'{"old":"Expiry 2026-01-01","new":"Expiry 2026-02-01"}'),
(N'Events', N'Update', 12, '2026-01-05 14:00:00', N'{"old":"IsFeatured 0","new":"IsFeatured 1"}'),
(N'Users', N'Create', 13, '2026-01-06 15:00:00', N'{"new":"New Staff"}'),
(N'Orders', N'Update', 14, '2026-01-07 16:00:00', N'{"old":"Total 1600000","new":"Total 1400000"}'),
(N'Reviews', N'Create', 15, '2026-01-08 17:00:00', N'{"new":"Rating 4"}'),
(N'Tickets', N'Delete', 16, '2026-01-09 18:00:00', N'{"deleted":"Ticket #16"}'),
(N'Vouchers', N'Create', 17, '2026-01-10 19:00:00', N'{"new":"JAN10"}'),
(N'Events', N'Create', 1, '2026-01-11 20:00:00', N'{"new":"New Year Event"}'),
(N'Users', N'Login', 5, '2026-01-12 21:00:00', N'{"ip":"192.168.1.4"}'),
(N'Orders', N'Create', 6, '2026-01-13 22:00:00', N'{"new":"Order #43"}'),
(N'Reviews', N'Update', 7, '2026-01-14 23:00:00', N'{"old":"Comment old","new":"Comment new"}'),
(N'Tickets', N'Update', 8, '2026-01-15 09:00:00', N'{"old":"Type VIP","new":"Type Super VIP"}'),
(N'Vouchers', N'Delete', 9, '2026-01-16 10:00:00', N'{"deleted":"Voucher #9"}'),
(N'Events', N'Update', 10, '2026-01-17 11:00:00', N'{"old":"Venue old","new":"Venue new"}'),
(N'Users', N'Delete', 11, '2026-01-18 12:00:00', N'{"deleted":"User #11"}'),
(N'Orders', N'Create', 12, '2026-01-19 13:00:00', N'{"new":"Order #50"}');
GO