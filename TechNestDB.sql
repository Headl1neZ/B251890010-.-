/* =========================================================
   ТехНест цахим дэлгүүр – MSSQL өгөгдлийн сан
   SSMS дээр бүтнээр нь ажиллуулна (F5). Програм анх асахад
   өгөгдлийн сан байхгүй бол энэ скриптийг өөрөө ажиллуулна.
   АНХААР: дахин ажиллуулбал өгөгдлийн санг устгаад шинээр үүсгэнэ.
   ========================================================= */
USE master;
IF DB_ID('TechNestDB') IS NOT NULL
BEGIN
    ALTER DATABASE TechNestDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE TechNestDB;
END
CREATE DATABASE TechNestDB;
GO
USE TechNestDB;
GO

CREATE TABLE Categories(
    Code    VARCHAR(20)   PRIMARY KEY,
    Name    NVARCHAR(50)  NOT NULL,
    SortNo  INT           NOT NULL,
    Image   VARBINARY(MAX) NULL           -- Images/<Code>.png
);

CREATE TABLE Products(
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Cat       VARCHAR(20)    NOT NULL REFERENCES Categories(Code),
    Part      VARCHAR(20)    NULL,              -- PC Build-ийн эд ангийн төрөл
    Name      NVARCHAR(200)  NOT NULL,
    Brand     NVARCHAR(50)   NULL,
    Price     DECIMAL(12,0)  NOT NULL,
    OldPrice  DECIMAL(12,0)  NULL,              -- хямдралаас өмнөх үнэ
    Rating    DECIMAL(2,1)   NULL,
    Stock     INT            NOT NULL DEFAULT 0,
    Descr     NVARCHAR(500)  NULL,
    Specs     NVARCHAR(1000) NULL,              -- үзүүлэлтүүд, мөр бүр нэг
    Image     VARBINARY(MAX) NULL
);

CREATE TABLE Users(
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL,
    Email     NVARCHAR(100) NOT NULL UNIQUE,
    Phone     NVARCHAR(20)  NULL,
    Address   NVARCHAR(200) NULL,
    PassHash  CHAR(64)      NOT NULL,           -- SHA-256
    IsAdmin   BIT           NOT NULL DEFAULT 0,
    Created   DATETIME      NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Orders(
    Id        INT IDENTITY(1001,1) PRIMARY KEY,
    UserId    INT           NOT NULL REFERENCES Users(Id),
    OrderDate DATETIME      NOT NULL DEFAULT GETDATE(),
    Total     DECIMAL(12,0) NOT NULL,
    Address   NVARCHAR(200) NOT NULL,
    Phone     NVARCHAR(20)  NOT NULL,
    Payment   NVARCHAR(30)  NOT NULL,
    Status    NVARCHAR(30)  NOT NULL DEFAULT N'Шинэ'
);

CREATE TABLE OrderItems(
    OrderId   INT           NOT NULL REFERENCES Orders(Id) ON DELETE CASCADE,
    ProductId INT           NOT NULL REFERENCES Products(Id),
    Qty       INT           NOT NULL,
    Price     DECIMAL(12,0) NOT NULL,
    PRIMARY KEY(OrderId, ProductId)
);

CREATE TABLE News(
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Title     NVARCHAR(200) NOT NULL,
    NewsDate  DATE          NOT NULL,
    Body      NVARCHAR(MAX) NOT NULL
);

CREATE TABLE ServiceRequests(                   -- PC Care цаг захиалга
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    Name      NVARCHAR(100) NOT NULL,
    Phone     NVARCHAR(20)  NOT NULL,
    Service   NVARCHAR(50)  NOT NULL,
    VisitDate DATE          NOT NULL,
    Note      NVARCHAR(300) NULL,
    Created   DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

-- ===== Ангилал (зургийг програм Images хавтаснаас оруулна) =====
INSERT INTO Categories(Code, Name, SortNo) VALUES('pc', N'Бэлэн компьютер', 1);
INSERT INTO Categories(Code, Name, SortNo) VALUES('comp', N'Эд анги', 2);
INSERT INTO Categories(Code, Name, SortNo) VALUES('laptop', N'Зөөврийн компьютер', 3);
INSERT INTO Categories(Code, Name, SortNo) VALUES('periph', N'Дагалдах хэрэгсэл', 4);
INSERT INTO Categories(Code, Name, SortNo) VALUES('furn', N'Гейминг сандал, ширээ', 5);
INSERT INTO Categories(Code, Name, SortNo) VALUES('console', N'Консол, тоглоом', 6);
INSERT INTO Categories(Code, Name, SortNo) VALUES('phone', N'Гар утас, гаджет', 7);
INSERT INTO Categories(Code, Name, SortNo) VALUES('net', N'Сүлжээний төхөөрөмж', 8);

-- ===== Бараа =====
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('pc', NULL, N'Intel i5-12400F / RTX 3050 тоглоомын компьютер', N'Phanteks', 2835000, NULL, 4.8, 10, N'Өдөр тутам болон Full HD тоглоомд тохирсон бэлэн компьютер.', N'CPU: Intel Core i5-12400F
GPU: RTX 3050 8GB
RAM: 16GB DDR4
SSD: 512GB NVMe');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('pc', NULL, N'Ryzen 5 7500F / RTX 4060 Gaming PC', N'Gigabyte', 3410000, 3690000, 4.9, 10, N'Орчин үеийн тоглоомыг өндөр тохиргоогоор тоглуулна.', N'CPU: Ryzen 5 7500F
GPU: RTX 4060 8GB
RAM: 16GB DDR5
SSD: 1TB NVMe');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('pc', NULL, N'Intel i7-14700 / RTX 4070 Super Pro', N'Corsair', 6850000, NULL, 4.9, 10, N'Дизайн, видео засвар болон 2K тоглоомд зориулсан хүчирхэг компьютер.', N'CPU: Intel Core i7-14700
GPU: RTX 4070 Super
RAM: 32GB DDR5
SSD: 2TB NVMe');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('pc', NULL, N'Ryzen 7 7800X3D / RTX 4070 Ti Streaming', N'NZXT', 8750000, NULL, 5.0, 10, N'Стрийминг болон 4K тоглоомд зориулсан флагман багц.', N'CPU: Ryzen 7 7800X3D
GPU: RTX 4070 Ti
RAM: 32GB DDR5
SSD: 2TB NVMe');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('pc', NULL, N'Office PC i3-12100 / 16GB / SSD 512GB', N'ТехНест', 1650000, 1790000, 4.5, 10, N'Оффис, сургуулийн ажилд зориулсан хэмнэлттэй компьютер.', N'CPU: Intel Core i3-12100
RAM: 16GB DDR4
SSD: 512GB
Windows суулгасан');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('pc', NULL, N'Mini PC Ryzen 5 / 16GB', N'Minisforum', 1950000, NULL, 4.6, 10, N'Бага зай эзэлдэг, чимээгүй ажилладаг жижиг компьютер.', N'CPU: Ryzen 5
RAM: 16GB
SSD: 512GB
Wi-Fi 6');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('comp', N'cpu', N'Intel Core i5-12400F процессор', N'Intel', 420000, NULL, 4.8, 10, N'6 цөмт, 12 урсгалтай процессор.', N'6 цөм / 12 урсгал
LGA1700
Хөргөгчтэй');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('comp', N'cpu', N'AMD Ryzen 5 7500F процессор', N'AMD', 520000, 560000, 4.8, 10, N'AM5 сокет, DDR5 дэмжинэ.', N'6 цөм / 12 урсгал
AM5
5.0GHz хүртэл');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('comp', N'motherboard', N'ASUS PRIME B760M-K эх хавтан', N'ASUS', 380000, NULL, 4.6, 10, N'Intel 12/13/14-р үеийн процессорт тохирно.', N'LGA1700
DDR5
mATX');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('comp', N'motherboard', N'MSI B650 GAMING PLUS эх хавтан', N'MSI', 640000, NULL, 4.7, 10, N'AMD Ryzen 7000 цувралд зориулсан эх хавтан.', N'AM5
DDR5
ATX
PCIe 4.0');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('comp', N'ram', N'Kingston FURY 16GB DDR5 5600', N'Kingston', 190000, NULL, 4.7, 10, N'Тоглоомд зориулсан хурдан санах ой.', N'16GB
DDR5-5600
CL40');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('comp', N'ram', N'Corsair Vengeance 32GB DDR5 6000', N'Corsair', 420000, NULL, 4.9, 10, N'2x16GB иж бүрдэл.', N'32GB (2x16)
DDR5-6000
RGB');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('comp', N'ssd', N'Samsung 980 NVMe 1TB SSD', N'Samsung', 280000, NULL, 4.8, 10, N'Хурдан, найдвартай хадгалах төхөөрөмж.', N'1TB
NVMe M.2
3,500MB/s');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('comp', N'gpu', N'ZOTAC RTX 4060 8GB дэлгэцийн карт', N'ZOTAC', 1250000, 1350000, 4.7, 10, N'Full HD болон 2K тоглоомд тохирсон.', N'8GB GDDR6
DLSS 3
2 сэнс');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('comp', N'gpu', N'Gigabyte RTX 4070 Super дэлгэцийн карт', N'Gigabyte', 2450000, NULL, 4.9, 10, N'2K ба 4K тоглоомд зориулсан.', N'12GB GDDR6X
DLSS 3
3 сэнс');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('comp', N'psu', N'Corsair RM750e тэжээлийн блок', N'Corsair', 360000, NULL, 4.8, 10, N'750W, 80+ Gold.', N'750W
80+ Gold
Модульт');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('comp', N'case', N'Phanteks G370A корпус', N'Phanteks', 290000, NULL, 4.6, 10, N'Шилэн хажуутай, сайн агааржуулалттай.', N'ATX
Шилэн хавтан
3 ARGB сэнс');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('comp', N'cooler', N'DeepCool AK400 хөргөгч', N'DeepCool', 120000, NULL, 4.7, 10, N'Процессорын агаарын хөргөгч.', N'120мм сэнс
4 дулаан дамжуулах хоолой
Intel/AMD');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('laptop', NULL, N'ASUS TUF A15 RTX 4050', N'ASUS', 3290000, NULL, 4.7, 10, N'Тоглоомын зөөврийн компьютер.', N'Ryzen 7
RTX 4050
16GB
144Hz');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('laptop', NULL, N'Lenovo IdeaPad Slim 5 i5', N'Lenovo', 2190000, NULL, 4.6, 10, N'Сурагч, оюутанд тохирсон хөнгөн зөөврийн.', N'Core i5
16GB
512GB SSD
14 инч');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('laptop', NULL, N'HP Victus 16 RTX 4060', N'HP', 3890000, 4190000, 4.8, 10, N'Өндөр гүйцэтгэлтэй тоглоомын зөөврийн.', N'Core i7
RTX 4060
16GB
16.1 инч 144Hz');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('periph', NULL, N'Logitech G Pro X гар', N'Logitech', 340000, NULL, 4.8, 10, N'Механик тоглоомын гар.', N'Tenkeyless
GX Blue
USB');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('periph', NULL, N'Razer DeathAdder V3 хулгана', N'Razer', 230000, NULL, 4.8, 10, N'Хөнгөн, өндөр нарийвчлалтай хулгана.', N'30,000 DPI
59г
USB');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('periph', NULL, N'HyperX Cloud II чихэвч', N'HyperX', 260000, 290000, 4.7, 10, N'7.1 орчны дуутай тоглоомын чихэвч.', N'7.1 virtual
Микрофонтой
USB');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('periph', NULL, N'LG 27 инч 165Hz монитор', N'LG', 780000, NULL, 4.7, 10, N'2K нягтралтай тоглоомын монитор.', N'27 инч
2560x1440
165Hz
IPS');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('furn', NULL, N'Gray Fabric гейминг сандал', N'ТехНест', 690000, NULL, 4.6, 10, N'Даавуун бүрээстэй эргономик сандал.', N'Даавуун бүрээс
4D гар тулгуур
Хэвтүүлдэг');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('furn', NULL, N'Тохируулдаг ширээ 1.4м', N'ТехНест', 540000, NULL, 4.5, 10, N'Өндрийг нь тохируулдаг ширээ.', N'140см
Модон гадаргуу
Металл хөл');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('console', NULL, N'PlayStation 5 Slim', N'Sony', 1990000, NULL, 4.9, 10, N'Дараагийн үеийн тоглоомын консол.', N'1TB SSD
4K
Диск уншигч');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('console', NULL, N'Xbox Series S', N'Microsoft', 1250000, NULL, 4.7, 10, N'Жижиг, хурдан консол.', N'512GB SSD
1440p
Digital');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('phone', NULL, N'Samsung Galaxy S24', N'Samsung', 2890000, NULL, 4.8, 10, N'Флагман гар утас.', N'6.2 инч
8GB RAM
256GB');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('phone', NULL, N'Xiaomi Redmi Note 13 Pro', N'Xiaomi', 890000, 990000, 4.6, 10, N'Хямд үнэтэй, сайн камертай.', N'6.67 инч AMOLED
200MP камер
8GB / 256GB');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('net', NULL, N'TP-Link Archer AX55 Wi-Fi 6 роутер', N'TP-Link', 190000, NULL, 4.7, 10, N'Wi-Fi 6 дэмждэг гэрийн роутер.', N'AX3000
Wi-Fi 6
Gigabit порт');
INSERT INTO Products(Cat, Part, Name, Brand, Price, OldPrice, Rating, Stock, Descr, Specs) VALUES('net', NULL, N'Ubiquiti UniFi AP Wi-Fi 6', N'Ubiquiti', 320000, NULL, 4.8, 10, N'Оффис, дэлгүүрт зориулсан access point.', N'Wi-Fi 6
PoE
Тааз/хана');

-- ===== Мэдээ =====
INSERT INTO News(Title, NewsDate, Body) VALUES(N'Тоглоомын компьютер сонгох 5 зөвлөгөө', '2026-10-20', N'Тоглоомын компьютер сонгохдоо эхлээд төсвөө тодорхойлж, дараа нь процессор болон дэлгэцийн картын тэнцвэрийг анхаарна. Дэлгэцийн нягтрал, хөргөлт, тэжээлийн блокийн хүчин чадал зэргийг мөн харгалзах хэрэгтэй.');
INSERT INTO News(Title, NewsDate, Body) VALUES(N'SSD ба HDD-ийн ялгаа', '2026-10-25', N'SSD нь HDD-ээс хэд дахин хурдан, чимээгүй ажилладаг. Харин HDD нь их багтаамжтай байхдаа хямд. Үйлдлийн систем болон тоглоомыг SSD дээр, том файлыг HDD дээр хадгалах нь тохиромжтой.');
INSERT INTO News(Title, NewsDate, Body) VALUES(N'Компьютерээ хэрхэн цэвэрлэх вэ', '2026-11-02', N'Компьютерийн дотор тоос хуримтлагдвал халалт ихэсч гүйцэтгэл буурдаг. Сэнс, хөргөгчийг 6 сар тутамд шахсан агаараар цэвэрлэж, термо тосыг шинэчилж байх нь зүйтэй.');
INSERT INTO News(Title, NewsDate, Body) VALUES(N'Шинэ жилийн урамшуулал эхэллээ', '2026-11-10', N'11 дүгээр сарын турш сонгосон бэлэн компьютер, дэлгэцийн карт, гар хулганад 20% хүртэл хямдрал зарлагдсан. Урамшууллын хугацаа хязгаарлагдмал.');

-- ===== Хэрэглэгч (нууц үг SHA-256: admin → admin123, бусад → 123456) =====
INSERT INTO Users(Name, Email, Phone, Address, PassHash, IsAdmin) VALUES
 (N'Админ',     N'admin@technest.mn', N'77001122', N'Улаанбаатар, СБД',               CONVERT(CHAR(64), HASHBYTES('SHA2_256', N'admin123'), 2), 1),
 (N'Бат-Эрдэнэ', N'bat@gmail.com',     N'99112233', N'БЗД, 26-р хороо, 12-р байр',      CONVERT(CHAR(64), HASHBYTES('SHA2_256', N'123456'), 2), 0),
 (N'Сарангэрэл', N'saraa@gmail.com',   N'88114455', N'ХУД, 3-р хороо, Зайсан',          CONVERT(CHAR(64), HASHBYTES('SHA2_256', N'123456'), 2), 0),
 (N'Тэмүүлэн',  N'temuulen@gmail.com', N'95556677', N'СХД, 9-р хороо',                  CONVERT(CHAR(64), HASHBYTES('SHA2_256', N'123456'), 2), 0),
 (N'Номин',     N'nomin@gmail.com',    N'80998877', N'ЧД, 4-р хороо',                   CONVERT(CHAR(64), HASHBYTES('SHA2_256', N'123456'), 2), 0);

-- ===== Жишээ захиалга =====
INSERT INTO Orders(UserId, OrderDate, Total, Address, Phone, Payment, Status) VALUES
 (2, '2026-11-12', 3410000, N'БЗД, 26-р хороо, 12-р байр', N'99112233', N'Карт', N'Хүргэгдсэн'),
 (3, '2026-11-18', 1230000, N'ХУД, 3-р хороо, Зайсан',     N'88114455', N'QPay', N'Хүргэлтэнд гарсан'),
 (4, '2026-11-25', 940000,  N'СХД, 9-р хороо',             N'95556677', N'Бэлэн', N'Баталгаажсан');
INSERT INTO OrderItems(OrderId, ProductId, Qty, Price)
 SELECT 1001, Id, 1, Price FROM Products WHERE Id = 2;
INSERT INTO OrderItems(OrderId, ProductId, Qty, Price)
 SELECT TOP 2 1002, Id, 1, Price FROM Products WHERE Cat = 'periph' ORDER BY Id;
INSERT INTO OrderItems(OrderId, ProductId, Qty, Price)
 SELECT TOP 2 1003, Id, 1, Price FROM Products WHERE Part IN ('cpu', 'ram') ORDER BY Id;
UPDATE o SET Total = (SELECT SUM(Qty * Price) FROM OrderItems i WHERE i.OrderId = o.Id) FROM Orders o;
GO
