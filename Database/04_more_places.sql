/* =====================================================================
   Karnel Travel Guide - extra hotels, restaurants and resorts
   Run after 02_seed_data.sql. Safe to run on a database that already
   has data: places are matched to their city by name and a row is only
   added when no place with the same name exists yet, so running the
   script twice adds nothing the second time.
   Places are real; prices, ratings, room counts and seats are
   ILLUSTRATIVE sample values, like the rest of the sample data.
   Photos come from Wikimedia Commons; see Docs/Image_Credits.md.
   ===================================================================== */
USE KarnelTravelDB;
GO

SET NOCOUNT ON;

-- ---------------------------------------------------------------------
-- Hotels
-- ---------------------------------------------------------------------
INSERT INTO Hotels (LocationId, Name, Stars, Address, Phone, PricePerNight, TotalRooms, RoomsAvailable, Rating, Description, ImageUrl, IsNew)
SELECT l.LocationId, v.Name, v.Stars, v.Address, NULL, v.Price, v.Total, v.Available, v.Rating, v.Description, NULL, v.IsNew
FROM (VALUES
 (N'Hà Nội',          N'Lotte Hotel Hanoi',                     5, N'54 Liễu Giai, Ba Đình, Hà Nội',          3800000, 318, 60, 4.7, N'High-rise hotel with city views from the Lotte Center tower.', 0),
 (N'Hà Nội',          N'Hanoi La Siesta Hotel & Spa',           4, N'94 Mã Mây, Hoàn Kiếm, Hà Nội',           1500000, 50, 14, 4.8, N'Boutique hotel in the Old Quarter, a short walk from Hoan Kiem Lake.', 1),
 (N'Hạ Long',         N'Wyndham Legend Halong',                 5, N'12 Hạ Long, Bãi Cháy, Quảng Ninh',       2000000, 498, 90, 4.4, N'Bay-front hotel next to the Bai Chay cruise area.', 0),
 (N'Hạ Long',         N'Mường Thanh Luxury Quảng Ninh',         5, N'Hùng Thắng, Bãi Cháy, Quảng Ninh',       1300000, 508, 120, 4.1, N'Large hotel close to Sun World Ha Long and the beach.', 0),
 (N'Sa Pa',           N'Pao''s Sapa Leisure Hotel',              4, N'Mường Hoa, Sa Pa, Lào Cai',              1900000, 223, 40, 4.6, N'Hotel with balconies over the Muong Hoa valley and an indoor pool.', 1),
 (N'Huế',             N'Indochine Palace',                      5, N'105A Hùng Vương, Huế',                   2200000, 222, 45, 4.5, N'Riverside-area hotel with a large pool and spa.', 0),
 (N'Huế',             N'Saigon Morin Hotel',                    4, N'30 Lê Lợi, Huế',                         1400000, 180, 35, 4.3, N'Hotel from 1901 on the Perfume River near Truong Tien Bridge.', 0),
 (N'Đà Nẵng',         N'Grand Mercure Danang',                  5, N'Lô A1 Đảo Xanh, Hải Châu, Đà Nẵng',      1800000, 271, 50, 4.4, N'Hotel on Xanh Island with views of the Han River.', 0),
 (N'Hội An',          N'Little Riverside Hoi An',               4, N'9 Phan Bội Châu, Hội An',                1700000, 39, 10, 4.7, N'Small hotel on the Thu Bon River, close to the ancient town.', 1),
 (N'Nha Trang',       N'InterContinental Nha Trang',            5, N'32–34 Trần Phú, Nha Trang',              3000000, 279, 55, 4.6, N'Beachfront hotel on Tran Phu with sea-view rooms.', 0),
 (N'Nha Trang',       N'Liberty Central Nha Trang',             4, N'9 Biệt Thự, Nha Trang',                  1100000, 205, 40, 4.3, N'City-centre hotel one street from the beach.', 0),
 (N'Đà Lạt',          N'Ladalat Hotel',                         5, N'106A Mai Anh Đào, Đà Lạt',               1900000, 400, 80, 4.4, N'Large hotel near the flower park with mountain views.', 0),
 (N'Đà Lạt',          N'Du Parc Hotel Dalat',                   4, N'15 Trần Phú, Đà Lạt',                    1300000, 140, 25, 4.3, N'1932 French-era building in the town centre.', 0),
 (N'TP. Hồ Chí Minh', N'Caravelle Saigon',                      5, N'19–23 Công Trường Lam Sơn, Quận 1',      3200000, 335, 60, 4.6, N'Classic hotel facing the Opera House.', 0),
 (N'TP. Hồ Chí Minh', N'Hotel Majestic Saigon',                 5, N'1 Đồng Khởi, Quận 1',                    2400000, 175, 30, 4.4, N'1925 riverside hotel at the end of Dong Khoi street.', 0),
 (N'Phú Quốc',        N'Seashells Phu Quoc Hotel & Spa',        5, N'1 Võ Thị Sáu, Dương Đông, Phú Quốc',     2600000, 253, 50, 4.6, N'Beach hotel in Duong Dong with a rooftop pool.', 1),
 (N'Phú Quốc',        N'Best Western Premier Sonasea Phu Quoc', 5, N'Bãi Trường, Dương Tơ, Phú Quốc',         1800000, 662, 150, 4.3, N'Long Beach hotel with several pools.', 0)
) AS v(City, Name, Stars, Address, Price, Total, Available, Rating, Description, IsNew)
JOIN Locations l ON l.City = v.City
WHERE NOT EXISTS (SELECT 1 FROM Hotels h WHERE h.Name = v.Name);
GO

-- ---------------------------------------------------------------------
-- Restaurants
-- ---------------------------------------------------------------------
INSERT INTO Restaurants (LocationId, Name, Cuisine, Address, Phone, PriceLevel, AvgPricePerPerson, TotalSeats, SeatsAvailable, Rating, OpenHours, Description, ImageUrl, IsNew)
SELECT l.LocationId, v.Name, v.Cuisine, v.Address, NULL, v.PriceLevel, v.Price, v.Total, v.Available, v.Rating, v.OpenHours, v.Description, NULL, v.IsNew
FROM (VALUES
 (N'Hà Nội',          N'Phở Thìn Lò Đúc',            N'Vietnamese', N'13 Lò Đúc, Hai Bà Trưng, Hà Nội',        1, 70000, 60, 25, 4.3, N'06:00 - 21:00', N'Beef pho with stir-fried beef, a Hanoi classic.', 0),
 (N'Hà Nội',          N'Bún Chả Đắc Kim',            N'Vietnamese', N'1 Hàng Mành, Hoàn Kiếm, Hà Nội',         1, 80000, 80, 30, 4.2, N'09:00 - 21:00', N'Grilled pork with rice noodles and herbs in the Old Quarter.', 0),
 (N'Sa Pa',           N'Hill Station Signature Restaurant', N'Vietnamese', N'37 Fansipan, Sa Pa, Lào Cai',     2, 250000, 70, 30, 4.5, N'07:00 - 22:00', N'Dishes of the H''mong and Dao people with a valley view.', 1),
 (N'Sa Pa',           N'Little Sapa',                N'Vietnamese', N'Cầu Mây, Sa Pa, Lào Cai',                1, 120000, 50, 20, 4.3, N'08:00 - 22:00', N'Family restaurant with local mountain dishes and hot pot.', 0),
 (N'Huế',             N'Madam Thu',                  N'Vietnamese', N'45 Võ Thị Sáu, Huế',                     1, 120000, 60, 25, 4.4, N'09:00 - 22:00', N'Set menus of Hue specialities such as banh beo and banh khoai.', 0),
 (N'Đà Nẵng',         N'Bánh Xèo Bà Dưỡng',          N'Vietnamese', N'K280/23 Hoàng Diệu, Hải Châu, Đà Nẵng',  1, 80000, 120, 50, 4.3, N'09:00 - 21:30', N'Crispy pancakes and grilled pork skewers in a small alley.', 0),
 (N'Hội An',          N'Bánh Mì Phượng',             N'Vietnamese', N'2B Phan Châu Trinh, Hội An',             1, 40000, 30, 10, 4.5, N'06:30 - 21:30', N'Famous banh mi shop in the ancient town.', 0),
 (N'Nha Trang',       N'Nem Nướng Đặng Văn Quyên',   N'Vietnamese', N'16A Lãn Ông, Nha Trang',                 1, 70000, 150, 60, 4.2, N'07:00 - 21:00', N'Grilled pork rolls wrapped with rice paper and herbs.', 0),
 (N'Đà Lạt',          N'Bánh Căn Nhà Chung',         N'Vietnamese', N'1 Nhà Chung, Đà Lạt',                    1, 50000, 40, 15, 4.3, N'06:00 - 18:00', N'Small rice cakes from clay moulds, served with meatball dip.', 0),
 (N'TP. Hồ Chí Minh', N'Phở Hòa Pasteur',            N'Vietnamese', N'260C Pasteur, Quận 3',                   2, 100000, 120, 50, 4.2, N'05:30 - 23:00', N'Long-running Saigon pho shop with southern-style toppings.', 0),
 (N'Phú Quốc',        N'Bún Quậy Kiến Xây',          N'Vietnamese', N'28 Bạch Đằng, Dương Đông, Phú Quốc',     1, 60000, 80, 30, 4.4, N'06:00 - 22:00', N'Island noodle soup with fresh shrimp and fish paste stirred to order.', 1)
) AS v(City, Name, Cuisine, Address, PriceLevel, Price, Total, Available, Rating, OpenHours, Description, IsNew)
JOIN Locations l ON l.City = v.City
WHERE NOT EXISTS (SELECT 1 FROM Restaurants r WHERE r.Name = v.Name);
GO

-- ---------------------------------------------------------------------
-- Resorts
-- ---------------------------------------------------------------------
INSERT INTO Resorts (LocationId, Name, Stars, Address, Phone, PricePerNight, TotalUnits, UnitsAvailable, Rating, Facilities, Description, ImageUrl, IsNew)
SELECT l.LocationId, v.Name, v.Stars, v.Address, NULL, v.Price, v.Total, v.Available, v.Rating, v.Facilities, v.Description, NULL, v.IsNew
FROM (VALUES
 (N'Hà Nội',          N'Melia Ba Vi Mountain Retreat',   5, N'Vườn quốc gia Ba Vì, Hà Nội',          3500000, 89, 15, 4.5, N'Infinity pool, Forest trails, Restaurant',    N'Mountain retreat inside Ba Vi National Park, about 1.5 hours from Hanoi.', 1),
 (N'Hạ Long',         N'Vinpearl Resort & Spa Ha Long',  5, N'Đảo Rều, Bãi Cháy, Quảng Ninh',        2800000, 384, 70, 4.4, N'Private island, Pool, Spa, Kids club',        N'Resort on its own island, reached by boat from Bai Chay.', 0),
 (N'Huế',             N'Vedana Lagoon Resort & Spa',     5, N'Phú Lộc, Huế',                         3200000, 74, 12, 4.6, N'Lagoon villas, Spa, Pool, Cycling',           N'Villas on stilts over the Tam Giang - Cau Hai lagoon.', 0),
 (N'Đà Lạt',          N'Terracotta Hotel & Resort Dalat', 4, N'Hồ Tuyền Lâm, Đà Lạt',                1600000, 200, 40, 4.3, N'Lake view, Pool, Spa, Garden',               N'Resort on the edge of Tuyen Lam Lake among pine hills.', 0),
 (N'TP. Hồ Chí Minh', N'Melia Ho Tram Beach Resort',     5, N'Hồ Tràm, TP. Hồ Chí Minh',             3000000, 159, 30, 4.5, N'Private beach, Pool, Spa, Kids club',        N'Beach resort on the Ho Tram coast, about 2.5 hours from the city centre.', 1),
 (N'Phú Quốc',        N'Fusion Resort Phu Quoc',         5, N'Vũng Bầu, Cửa Cạn, Phú Quốc',          6500000, 97, 15, 4.7, N'Private beach, Pool villas, Spa included',   N'All-villa resort on a quiet north-west beach, daily spa included.', 0)
) AS v(City, Name, Stars, Address, Price, Total, Available, Rating, Facilities, Description, IsNew)
JOIN Locations l ON l.City = v.City
WHERE NOT EXISTS (SELECT 1 FROM Resorts r WHERE r.Name = v.Name);
GO

-- ---------------------------------------------------------------------
-- Photos (only fills rows that have no photo yet)
-- ---------------------------------------------------------------------
UPDATE x SET ImageUrl = v.ImageUrl
FROM Hotels x JOIN (VALUES
 (N'Lotte Hotel Hanoi', N'/images/hotels/lotte-hotel-hanoi.jpg'),
 (N'Hanoi La Siesta Hotel & Spa', N'/images/hotels/la-siesta-hanoi.jpg'),
 (N'Wyndham Legend Halong', N'/images/hotels/wyndham-legend-halong.jpg'),
 (N'Mường Thanh Luxury Quảng Ninh', N'/images/hotels/muong-thanh-quang-ninh.jpg'),
 (N'Pao''s Sapa Leisure Hotel', N'/images/hotels/paos-sapa.jpg'),
 (N'Indochine Palace', N'/images/hotels/indochine-palace-hue.jpg'),
 (N'Saigon Morin Hotel', N'/images/hotels/saigon-morin-hue.jpg'),
 (N'Grand Mercure Danang', N'/images/hotels/grand-mercure-danang.jpg'),
 (N'Little Riverside Hoi An', N'/images/hotels/little-riverside-hoi-an.jpg'),
 (N'InterContinental Nha Trang', N'/images/hotels/intercontinental-nha-trang.jpg'),
 (N'Liberty Central Nha Trang', N'/images/hotels/liberty-central-nha-trang.jpg'),
 (N'Ladalat Hotel', N'/images/hotels/ladalat-hotel.jpg'),
 (N'Du Parc Hotel Dalat', N'/images/hotels/du-parc-dalat.jpg'),
 (N'Caravelle Saigon', N'/images/hotels/caravelle-saigon.jpg'),
 (N'Hotel Majestic Saigon', N'/images/hotels/majestic-saigon.jpg'),
 (N'Seashells Phu Quoc Hotel & Spa', N'/images/hotels/seashells-phu-quoc.jpg'),
 (N'Best Western Premier Sonasea Phu Quoc', N'/images/hotels/sonasea-phu-quoc.jpg')
) AS v(Name, ImageUrl) ON x.Name = v.Name
WHERE x.ImageUrl IS NULL;
GO

UPDATE x SET ImageUrl = v.ImageUrl
FROM Restaurants x JOIN (VALUES
 (N'Phở Thìn Lò Đúc', N'/images/restaurants/pho-thin-lo-duc.jpg'),
 (N'Bún Chả Đắc Kim', N'/images/restaurants/bun-cha-dac-kim.jpg'),
 (N'Hill Station Signature Restaurant', N'/images/restaurants/hill-station-sapa.jpg'),
 (N'Little Sapa', N'/images/restaurants/little-sapa.jpg'),
 (N'Madam Thu', N'/images/restaurants/madam-thu-hue.jpg'),
 (N'Bánh Xèo Bà Dưỡng', N'/images/restaurants/banh-xeo-ba-duong.jpg'),
 (N'Bánh Mì Phượng', N'/images/restaurants/banh-mi-phuong.jpg'),
 (N'Nem Nướng Đặng Văn Quyên', N'/images/restaurants/nem-nuong-dang-van-quyen.jpg'),
 (N'Bánh Căn Nhà Chung', N'/images/restaurants/banh-can-nha-chung.jpg'),
 (N'Phở Hòa Pasteur', N'/images/restaurants/pho-hoa-pasteur.jpg'),
 (N'Bún Quậy Kiến Xây', N'/images/restaurants/bun-quay-kien-xay.jpg')
) AS v(Name, ImageUrl) ON x.Name = v.Name
WHERE x.ImageUrl IS NULL;
GO

UPDATE x SET ImageUrl = v.ImageUrl
FROM Resorts x JOIN (VALUES
 (N'Melia Ba Vi Mountain Retreat', N'/images/resorts/melia-ba-vi.jpg'),
 (N'Vinpearl Resort & Spa Ha Long', N'/images/resorts/vinpearl-ha-long.jpg'),
 (N'Vedana Lagoon Resort & Spa', N'/images/resorts/vedana-lagoon.jpg'),
 (N'Terracotta Hotel & Resort Dalat', N'/images/resorts/terracotta-dalat.jpg'),
 (N'Melia Ho Tram Beach Resort', N'/images/resorts/melia-ho-tram.jpg'),
 (N'Fusion Resort Phu Quoc', N'/images/resorts/fusion-phu-quoc.jpg')
) AS v(Name, ImageUrl) ON x.Name = v.Name
WHERE x.ImageUrl IS NULL;
GO

PRINT 'Extra hotels, restaurants and resorts added.';
GO
