/* =====================================================================
   Karnel Travel Guide - gallery photos of hotels, restaurants and resorts
   Run after 05_place_images.sql. Adds up to 2 extra photos of the place
   itself to PlaceImages (the place's ImageUrl stays the main photo).
   Most photos have free licences; some resort and restaurant photos were
   supplied by the project team. Add photos for the other places from the admin Edit page.
   Safe to run many times: places are found by name, and a photo is only
   added when the place does not have that photo yet.
   The site runs this script automatically on start-up (Data/DatabaseSetup.cs).
   Sources and licences: Docs/Image_Credits.md.
   ===================================================================== */
USE KarnelTravelDB;
GO

SET NOCOUNT ON;

-- Remove gallery rows from earlier versions of this script whose photo is no longer
-- part of the set (their files were deleted). Only the files this script manages
-- (/images/{hotels|restaurants|resorts}/<name>-2.jpg or -3.jpg) are touched;
-- photos added from the admin pages are never removed.
DELETE FROM PlaceImages
WHERE (ImageUrl LIKE N'/images/hotels/%-[23].jpg' OR ImageUrl LIKE N'/images/restaurants/%-[23].jpg' OR ImageUrl LIKE N'/images/resorts/%-[23].jpg')
  AND ImageUrl NOT IN (N'/images/restaurants/hong-hanh-3.jpg',
    N'/images/restaurants/quan-hanh-3.jpg',
    N'/images/restaurants/pho-thin-lo-duc-3.jpg',
    N'/images/restaurants/lac-canh-3.jpg',
    N'/images/restaurants/cuc-gach-quan-3.jpg',
    N'/images/restaurants/cha-ca-thang-long-3.jpg',
    N'/images/restaurants/bun-cha-dac-kim-3.jpg',
    N'/images/restaurants/little-sapa-3.jpg',
    N'/images/restaurants/hill-station-sapa-3.jpg',
    N'/images/restaurants/nem-nuong-dang-van-quyen-3.jpg',
    N'/images/restaurants/banh-can-nha-chung-2.jpg',
    N'/images/restaurants/banh-can-nha-chung-3.jpg',
    N'/images/restaurants/banh-xeo-ba-duong-2.jpg',
    N'/images/restaurants/banh-xeo-ba-duong-3.jpg',
    N'/images/restaurants/be-man-2.jpg',
    N'/images/restaurants/be-man-3.jpg',
    N'/images/restaurants/bun-cha-dac-kim-2.jpg',
    N'/images/restaurants/bun-cha-huong-lien-2.jpg',
    N'/images/restaurants/bun-cha-huong-lien-3.jpg',
    N'/images/restaurants/bun-quay-kien-xay-2.jpg',
    N'/images/restaurants/bun-quay-kien-xay-3.jpg',
    N'/images/restaurants/hill-station-sapa-2.jpg',
    N'/images/restaurants/hong-hanh-2.jpg',
    N'/images/restaurants/little-sapa-2.jpg',
    N'/images/restaurants/madam-thu-hue-2.jpg',
    N'/images/restaurants/madam-thu-hue-3.jpg',
    N'/images/restaurants/madame-lan-2.jpg',
    N'/images/restaurants/madame-lan-3.jpg',
    N'/images/restaurants/nem-nuong-dang-van-quyen-2.jpg',
    N'/images/restaurants/quan-hanh-2.jpg',
    N'/images/restaurants/xin-chao-2.jpg',
    N'/images/restaurants/xin-chao-3.jpg',
    N'/images/resorts/topas-ecolodge-3.jpg',
    N'/images/resorts/melia-ho-tram-3.jpg',
    N'/images/resorts/six-senses-ninh-van-3.jpg',
    N'/images/resorts/six-senses-ninh-van-2.jpg',
    N'/images/resorts/vedana-lagoon-2.jpg',
    N'/images/resorts/vedana-lagoon-3.jpg',
    N'/images/resorts/terracotta-dalat-2.jpg',
    N'/images/resorts/terracotta-dalat-3.jpg',
    N'/images/resorts/melia-ba-vi-2.jpg',
    N'/images/resorts/melia-ba-vi-3.jpg',
    N'/images/resorts/melia-ho-tram-2.jpg',
    N'/images/resorts/fusion-phu-quoc-2.jpg',
    N'/images/resorts/fusion-phu-quoc-3.jpg',
    N'/images/hotels/caravelle-saigon-2.jpg',
    N'/images/hotels/caravelle-saigon-3.jpg',
    N'/images/hotels/dalat-palace-2.jpg',
    N'/images/hotels/dalat-palace-3.jpg',
    N'/images/hotels/du-parc-dalat-2.jpg',
    N'/images/hotels/du-parc-dalat-3.jpg',
    N'/images/hotels/majestic-saigon-2.jpg',
    N'/images/hotels/majestic-saigon-3.jpg',
    N'/images/hotels/de-la-coupole-2.jpg',
    N'/images/hotels/intercontinental-nha-trang-2.jpg',
    N'/images/hotels/lotte-hotel-hanoi-2.jpg',
    N'/images/hotels/lotte-hotel-hanoi-3.jpg',
    N'/images/hotels/novotel-danang-2.jpg',
    N'/images/hotels/novotel-danang-3.jpg',
    N'/images/hotels/novotel-ha-long-2.jpg',
    N'/images/hotels/rex-saigon-2.jpg',
    N'/images/hotels/rex-saigon-3.jpg',
    N'/images/hotels/saigon-morin-hue-2.jpg',
    N'/images/hotels/saigon-morin-hue-3.jpg',
    N'/images/hotels/sheraton-nha-trang-2.jpg',
    N'/images/hotels/silk-path-hue-2.jpg',
    N'/images/hotels/metropole-hanoi-2.jpg',
    N'/images/hotels/metropole-hanoi-3.jpg',
    N'/images/restaurants/banh-mi-phuong-2.jpg',
    N'/images/restaurants/banh-mi-phuong-3.jpg',
    N'/images/restaurants/cha-ca-thang-long-2.jpg',
    N'/images/restaurants/cuc-gach-quan-2.jpg',
    N'/images/restaurants/le-rabelais-2.jpg',
    N'/images/restaurants/le-rabelais-3.jpg',
    N'/images/restaurants/lac-canh-2.jpg',
    N'/images/restaurants/morning-glory-2.jpg',
    N'/images/restaurants/morning-glory-3.jpg',
    N'/images/restaurants/pho-hoa-pasteur-2.jpg',
    N'/images/restaurants/pho-hoa-pasteur-3.jpg',
    N'/images/restaurants/pho-thin-lo-duc-2.jpg',
    N'/images/restaurants/pizza-4ps-2.jpg',
    N'/images/restaurants/pizza-4ps-3.jpg',
    N'/images/resorts/ana-mandara-dalat-2.jpg',
    N'/images/resorts/ana-mandara-dalat-3.jpg',
    N'/images/resorts/nam-hai-2.jpg',
    N'/images/resorts/nam-hai-3.jpg',
    N'/images/resorts/intercontinental-danang-2.jpg',
    N'/images/resorts/intercontinental-danang-3.jpg',
    N'/images/resorts/jw-marriott-phu-quoc-2.jpg',
    N'/images/resorts/jw-marriott-phu-quoc-3.jpg',
    N'/images/resorts/pilgrimage-village-2.jpg',
    N'/images/resorts/pilgrimage-village-3.jpg',
    N'/images/resorts/topas-ecolodge-2.jpg',
    N'/images/resorts/vinpearl-ha-long-2.jpg',
    N'/images/resorts/vinpearl-ha-long-3.jpg',
    N'/images/resorts/vinpearl-nha-trang-2.jpg',
    N'/images/resorts/vinpearl-nha-trang-3.jpg');
GO

-- ---------------------------------------------------------------------
-- Hotels
-- ---------------------------------------------------------------------
INSERT INTO PlaceImages (PlaceType, PlaceId, ImageUrl, SortOrder)
SELECT N'Hotel', p.HotelId, v.ImageUrl, v.SortOrder
FROM (VALUES
    (N'Caravelle Saigon', N'/images/hotels/caravelle-saigon-2.jpg', 1),
    (N'Caravelle Saigon', N'/images/hotels/caravelle-saigon-3.jpg', 2),
    (N'Dalat Palace Heritage Hotel', N'/images/hotels/dalat-palace-2.jpg', 1),
    (N'Dalat Palace Heritage Hotel', N'/images/hotels/dalat-palace-3.jpg', 2),
    (N'Du Parc Hotel Dalat', N'/images/hotels/du-parc-dalat-2.jpg', 1),
    (N'Du Parc Hotel Dalat', N'/images/hotels/du-parc-dalat-3.jpg', 2),
    (N'Hotel Majestic Saigon', N'/images/hotels/majestic-saigon-2.jpg', 1),
    (N'Hotel Majestic Saigon', N'/images/hotels/majestic-saigon-3.jpg', 2),
    (N'Hotel de la Coupole – MGallery', N'/images/hotels/de-la-coupole-2.jpg', 1),
    (N'InterContinental Nha Trang', N'/images/hotels/intercontinental-nha-trang-2.jpg', 1),
    (N'Lotte Hotel Hanoi', N'/images/hotels/lotte-hotel-hanoi-2.jpg', 1),
    (N'Lotte Hotel Hanoi', N'/images/hotels/lotte-hotel-hanoi-3.jpg', 2),
    (N'Novotel Danang Premier Han River', N'/images/hotels/novotel-danang-2.jpg', 1),
    (N'Novotel Danang Premier Han River', N'/images/hotels/novotel-danang-3.jpg', 2),
    (N'Novotel Ha Long Bay', N'/images/hotels/novotel-ha-long-2.jpg', 1),
    (N'Rex Hotel Saigon', N'/images/hotels/rex-saigon-2.jpg', 1),
    (N'Rex Hotel Saigon', N'/images/hotels/rex-saigon-3.jpg', 2),
    (N'Saigon Morin Hotel', N'/images/hotels/saigon-morin-hue-2.jpg', 1),
    (N'Saigon Morin Hotel', N'/images/hotels/saigon-morin-hue-3.jpg', 2),
    (N'Sheraton Nha Trang Hotel & Spa', N'/images/hotels/sheraton-nha-trang-2.jpg', 1),
    (N'Silk Path Grand Hue Hotel', N'/images/hotels/silk-path-hue-2.jpg', 1),
    (N'Sofitel Legend Metropole Hanoi', N'/images/hotels/metropole-hanoi-2.jpg', 1),
    (N'Sofitel Legend Metropole Hanoi', N'/images/hotels/metropole-hanoi-3.jpg', 2)
) AS v(Name, ImageUrl, SortOrder)
JOIN Hotels p ON p.Name = v.Name
WHERE NOT EXISTS (SELECT 1 FROM PlaceImages x WHERE x.PlaceType = N'Hotel' AND x.PlaceId = p.HotelId AND x.ImageUrl = v.ImageUrl);
GO

-- ---------------------------------------------------------------------
-- Restaurants
-- ---------------------------------------------------------------------
INSERT INTO PlaceImages (PlaceType, PlaceId, ImageUrl, SortOrder)
SELECT N'Restaurant', p.RestaurantId, v.ImageUrl, v.SortOrder
FROM (VALUES
    (N'Bánh Mì Phượng', N'/images/restaurants/banh-mi-phuong-2.jpg', 1),
    (N'Bánh Mì Phượng', N'/images/restaurants/banh-mi-phuong-3.jpg', 2),
    (N'Chả Cá Thăng Long', N'/images/restaurants/cha-ca-thang-long-2.jpg', 1),
    (N'Chả Cá Thăng Long', N'/images/restaurants/cha-ca-thang-long-3.jpg', 2),
    (N'Cục Gạch Quán', N'/images/restaurants/cuc-gach-quan-2.jpg', 1),
    (N'Cục Gạch Quán', N'/images/restaurants/cuc-gach-quan-3.jpg', 2),
    (N'Le Rabelais', N'/images/restaurants/le-rabelais-2.jpg', 1),
    (N'Le Rabelais', N'/images/restaurants/le-rabelais-3.jpg', 2),
    (N'Lạc Cảnh', N'/images/restaurants/lac-canh-2.jpg', 1),
    (N'Lạc Cảnh', N'/images/restaurants/lac-canh-3.jpg', 2),
    (N'Morning Glory', N'/images/restaurants/morning-glory-2.jpg', 1),
    (N'Morning Glory', N'/images/restaurants/morning-glory-3.jpg', 2),
    (N'Phở Hòa Pasteur', N'/images/restaurants/pho-hoa-pasteur-2.jpg', 1),
    (N'Phở Hòa Pasteur', N'/images/restaurants/pho-hoa-pasteur-3.jpg', 2),
    (N'Phở Thìn Lò Đúc', N'/images/restaurants/pho-thin-lo-duc-2.jpg', 1),
    (N'Phở Thìn Lò Đúc', N'/images/restaurants/pho-thin-lo-duc-3.jpg', 2),
    (N'Pizza 4P''s Bến Thành', N'/images/restaurants/pizza-4ps-2.jpg', 1),
    (N'Pizza 4P''s Bến Thành', N'/images/restaurants/pizza-4ps-3.jpg', 2),
    (N'Bánh Căn Nhà Chung', N'/images/restaurants/banh-can-nha-chung-2.jpg', 1),
    (N'Bánh Căn Nhà Chung', N'/images/restaurants/banh-can-nha-chung-3.jpg', 2),
    (N'Bánh Xèo Bà Dưỡng', N'/images/restaurants/banh-xeo-ba-duong-2.jpg', 1),
    (N'Bánh Xèo Bà Dưỡng', N'/images/restaurants/banh-xeo-ba-duong-3.jpg', 2),
    (N'Bé Mặn', N'/images/restaurants/be-man-2.jpg', 1),
    (N'Bé Mặn', N'/images/restaurants/be-man-3.jpg', 2),
    (N'Bún Chả Đắc Kim', N'/images/restaurants/bun-cha-dac-kim-2.jpg', 1),
    (N'Bún Chả Đắc Kim', N'/images/restaurants/bun-cha-dac-kim-3.jpg', 2),
    (N'Bún Chả Hương Liên', N'/images/restaurants/bun-cha-huong-lien-2.jpg', 1),
    (N'Bún Chả Hương Liên', N'/images/restaurants/bun-cha-huong-lien-3.jpg', 2),
    (N'Bún Quậy Kiến Xây', N'/images/restaurants/bun-quay-kien-xay-2.jpg', 1),
    (N'Bún Quậy Kiến Xây', N'/images/restaurants/bun-quay-kien-xay-3.jpg', 2),
    (N'Hill Station Signature Restaurant', N'/images/restaurants/hill-station-sapa-2.jpg', 1),
    (N'Hill Station Signature Restaurant', N'/images/restaurants/hill-station-sapa-3.jpg', 2),
    (N'Hồng Hạnh Seafood', N'/images/restaurants/hong-hanh-2.jpg', 1),
    (N'Hồng Hạnh Seafood', N'/images/restaurants/hong-hanh-3.jpg', 2),
    (N'Little Sapa', N'/images/restaurants/little-sapa-2.jpg', 1),
    (N'Little Sapa', N'/images/restaurants/little-sapa-3.jpg', 2),
    (N'Madam Thu', N'/images/restaurants/madam-thu-hue-2.jpg', 1),
    (N'Madam Thu', N'/images/restaurants/madam-thu-hue-3.jpg', 2),
    (N'Madame Lân', N'/images/restaurants/madame-lan-2.jpg', 1),
    (N'Madame Lân', N'/images/restaurants/madame-lan-3.jpg', 2),
    (N'Nem Nướng Đặng Văn Quyên', N'/images/restaurants/nem-nuong-dang-van-quyen-2.jpg', 1),
    (N'Nem Nướng Đặng Văn Quyên', N'/images/restaurants/nem-nuong-dang-van-quyen-3.jpg', 2),
    (N'Quán Hạnh', N'/images/restaurants/quan-hanh-2.jpg', 1),
    (N'Quán Hạnh', N'/images/restaurants/quan-hanh-3.jpg', 2),
    (N'Xin Chào Seafood', N'/images/restaurants/xin-chao-2.jpg', 1),
    (N'Xin Chào Seafood', N'/images/restaurants/xin-chao-3.jpg', 2)
) AS v(Name, ImageUrl, SortOrder)
JOIN Restaurants p ON p.Name = v.Name
WHERE NOT EXISTS (SELECT 1 FROM PlaceImages x WHERE x.PlaceType = N'Restaurant' AND x.PlaceId = p.RestaurantId AND x.ImageUrl = v.ImageUrl);
GO

-- ---------------------------------------------------------------------
-- Resorts
-- ---------------------------------------------------------------------
INSERT INTO PlaceImages (PlaceType, PlaceId, ImageUrl, SortOrder)
SELECT N'Resort', p.ResortId, v.ImageUrl, v.SortOrder
FROM (VALUES
    (N'Ana Mandara Villas Dalat', N'/images/resorts/ana-mandara-dalat-2.jpg', 1),
    (N'Ana Mandara Villas Dalat', N'/images/resorts/ana-mandara-dalat-3.jpg', 2),
    (N'Four Seasons Resort The Nam Hai', N'/images/resorts/nam-hai-2.jpg', 1),
    (N'Four Seasons Resort The Nam Hai', N'/images/resorts/nam-hai-3.jpg', 2),
    (N'InterContinental Danang Sun Peninsula Resort', N'/images/resorts/intercontinental-danang-2.jpg', 1),
    (N'InterContinental Danang Sun Peninsula Resort', N'/images/resorts/intercontinental-danang-3.jpg', 2),
    (N'JW Marriott Phu Quoc Emerald Bay', N'/images/resorts/jw-marriott-phu-quoc-2.jpg', 1),
    (N'JW Marriott Phu Quoc Emerald Bay', N'/images/resorts/jw-marriott-phu-quoc-3.jpg', 2),
    (N'Pilgrimage Village Boutique Resort', N'/images/resorts/pilgrimage-village-2.jpg', 1),
    (N'Pilgrimage Village Boutique Resort', N'/images/resorts/pilgrimage-village-3.jpg', 2),
    (N'Topas Ecolodge', N'/images/resorts/topas-ecolodge-2.jpg', 1),
    (N'Topas Ecolodge', N'/images/resorts/topas-ecolodge-3.jpg', 2),
    (N'Vinpearl Resort & Spa Ha Long', N'/images/resorts/vinpearl-ha-long-2.jpg', 1),
    (N'Vinpearl Resort & Spa Ha Long', N'/images/resorts/vinpearl-ha-long-3.jpg', 2),
    (N'Vinpearl Resort & Spa Nha Trang Bay', N'/images/resorts/vinpearl-nha-trang-2.jpg', 1),
    (N'Vinpearl Resort & Spa Nha Trang Bay', N'/images/resorts/vinpearl-nha-trang-3.jpg', 2),
    (N'Six Senses Ninh Van Bay', N'/images/resorts/six-senses-ninh-van-2.jpg', 1),
    (N'Six Senses Ninh Van Bay', N'/images/resorts/six-senses-ninh-van-3.jpg', 2),
    (N'Vedana Lagoon Resort & Spa', N'/images/resorts/vedana-lagoon-2.jpg', 1),
    (N'Vedana Lagoon Resort & Spa', N'/images/resorts/vedana-lagoon-3.jpg', 2),
    (N'Terracotta Hotel & Resort Dalat', N'/images/resorts/terracotta-dalat-2.jpg', 1),
    (N'Terracotta Hotel & Resort Dalat', N'/images/resorts/terracotta-dalat-3.jpg', 2),
    (N'Melia Ba Vi Mountain Retreat', N'/images/resorts/melia-ba-vi-2.jpg', 1),
    (N'Melia Ba Vi Mountain Retreat', N'/images/resorts/melia-ba-vi-3.jpg', 2),
    (N'Melia Ho Tram Beach Resort', N'/images/resorts/melia-ho-tram-2.jpg', 1),
    (N'Melia Ho Tram Beach Resort', N'/images/resorts/melia-ho-tram-3.jpg', 2),
    (N'Fusion Resort Phu Quoc', N'/images/resorts/fusion-phu-quoc-2.jpg', 1),
    (N'Fusion Resort Phu Quoc', N'/images/resorts/fusion-phu-quoc-3.jpg', 2)
) AS v(Name, ImageUrl, SortOrder)
JOIN Resorts p ON p.Name = v.Name
WHERE NOT EXISTS (SELECT 1 FROM PlaceImages x WHERE x.PlaceType = N'Resort' AND x.PlaceId = p.ResortId AND x.ImageUrl = v.ImageUrl);
GO
