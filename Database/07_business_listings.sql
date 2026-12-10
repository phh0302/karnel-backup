/* =====================================================================
   Karnel Travel Guide - "List your business" requests
   Adds table BusinessListings. Owners of a hotel, restaurant or resort
   fill in the form on /ListYourBusiness; the request waits as Pending
   until an admin approves it (a row is then added to Hotels, Restaurants
   or Resorts and PlaceId points to it) or rejects it.
   Safe to run many times: the table is only created when it is missing.
   The site runs this script automatically on start-up (Data/DatabaseSetup.cs).
   ===================================================================== */
USE KarnelTravelDB;
GO

IF OBJECT_ID(N'dbo.BusinessListings', N'U') IS NULL
BEGIN
    CREATE TABLE BusinessListings (
        ListingId    INT IDENTITY(1,1) CONSTRAINT PK_BusinessListings PRIMARY KEY,
        PlaceType    NVARCHAR(20) NOT NULL
                     CONSTRAINT CK_BusinessListings_PlaceType CHECK (PlaceType IN (N'Hotel', N'Restaurant', N'Resort')),
        LocationId   INT NOT NULL CONSTRAINT FK_BusinessListings_Locations REFERENCES Locations (LocationId),
        Name         NVARCHAR(150) NOT NULL,
        Address      NVARCHAR(250) NOT NULL,
        Phone        NVARCHAR(20) NOT NULL,
        -- Hotel and resort: star class. Restaurant: cuisine, price level and opening hours. Resort: facilities.
        Stars        TINYINT NULL,
        Cuisine      NVARCHAR(50) NULL,
        PriceLevel   TINYINT NULL,
        OpenHours    NVARCHAR(50) NULL,
        Facilities   NVARCHAR(300) NULL,
        -- Price per night (hotel, resort) or average price per person (restaurant), in VND
        Price        DECIMAL(12,0) NOT NULL,
        -- Rooms (hotel), seats (restaurant) or villas / units (resort)
        Capacity     INT NOT NULL,
        Description  NVARCHAR(1000) NOT NULL,
        -- Uploaded photos, separated by '|'; the first one becomes the main photo
        PhotoUrls    NVARCHAR(2000) NULL,
        OwnerName    NVARCHAR(100) NOT NULL,
        OwnerEmail   NVARCHAR(150) NOT NULL,
        OwnerPhone   NVARCHAR(20) NOT NULL,
        Status       NVARCHAR(20) NOT NULL CONSTRAINT DF_BusinessListings_Status DEFAULT N'Pending'
                     CONSTRAINT CK_BusinessListings_Status CHECK (Status IN (N'Pending', N'Approved', N'Rejected')),
        AdminNote    NVARCHAR(500) NULL,
        PlaceId      INT NULL,
        CreatedAt    DATETIME2 NOT NULL CONSTRAINT DF_BusinessListings_CreatedAt DEFAULT SYSDATETIME(),
        ReviewedAt   DATETIME2 NULL
    );

    CREATE INDEX IX_BusinessListings_Status ON BusinessListings (Status, CreatedAt);
END
GO
