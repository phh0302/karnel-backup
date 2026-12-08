/* =====================================================================
   Karnel Travel Guide - photo gallery for hotels, restaurants and resorts
   Adds table PlaceImages. The ImageUrl column of Hotels / Restaurants /
   Resorts stays the main (cover) photo; PlaceImages holds the extra photos
   shown on the detail page.
   Safe to run many times: the table is only created when it is missing.
   The site runs this script automatically on start-up (Data/DatabaseSetup.cs).
   ===================================================================== */
USE KarnelTravelDB;
GO

IF OBJECT_ID(N'dbo.PlaceImages', N'U') IS NULL
BEGIN
    -- PlaceType + PlaceId point to a row in Hotels / Restaurants / Resorts,
    -- the same way Bookings.ServiceType + ServiceId do. The application deletes
    -- the photos of a place when the place is deleted.
    CREATE TABLE PlaceImages (
        ImageId     INT IDENTITY(1,1) CONSTRAINT PK_PlaceImages PRIMARY KEY,
        PlaceType   NVARCHAR(20) NOT NULL
                    CONSTRAINT CK_PlaceImages_PlaceType CHECK (PlaceType IN (N'Hotel', N'Restaurant', N'Resort')),
        PlaceId     INT NOT NULL,
        ImageUrl    NVARCHAR(250) NOT NULL,
        SortOrder   INT NOT NULL CONSTRAINT DF_PlaceImages_SortOrder DEFAULT 0,
        CreatedAt   DATETIME2 NOT NULL CONSTRAINT DF_PlaceImages_CreatedAt DEFAULT SYSDATETIME()
    );

    CREATE INDEX IX_PlaceImages_Place ON PlaceImages (PlaceType, PlaceId, SortOrder);
END
GO
