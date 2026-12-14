
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    INSERT INTO dbo.Products
    (
        ProductName,
        Category,
        SubCategory,
        Capital,
        Price,
        Stocks,
        ImagePath,
        IsActive
    )
    SELECT
        seed.ProductName,
        seed.Category,
        seed.SubCategory,
        seed.Capital,
        seed.Price,
        seed.Stocks,
        seed.ImagePath,
        seed.IsActive
    FROM
    (
        VALUES

        -- ==========================================
        -- WHOLE BIKES
        -- ==========================================

        -- Mountain Bikes
        (N'Trinx Edge 26er Mountain Bike', N'Whole Bikes', N'Mountain Bikes', 7200.00, 9290.00, 3, CONVERT(NVARCHAR(500), NULL), 1),
        (N'Mountainpeak BROSS 1x11 MTB', N'Whole Bikes', N'Mountain Bikes', 16500.00, 21999.00, 2, CONVERT(NVARCHAR(500), NULL), 1),

        -- Road Bikes
        (N'Mountainpeak EXPERT4700 2x10 Road Bike', N'Whole Bikes', N'Road Bikes', 25800.00, 32999.00, 1, CONVERT(NVARCHAR(500), NULL), 1),

        -- Fixie Bikes
        (N'Tsunami SNM100 Complete Fixie Track Bike', N'Whole Bikes', N'Fixie Bikes', 18000.00, 22999.00, 2, CONVERT(NVARCHAR(500), NULL), 1),

        -- Gravel Bikes
        (N'Triban GRVL 120 Gravel Bike', N'Whole Bikes', N'Gravel Bikes', 28500.00, 34999.00, 1, CONVERT(NVARCHAR(500), NULL), 1),

        -- Kids Bikes
        (N'RoyalBaby Freestyle 16-inch Kids Bike', N'Whole Bikes', N'Kids Bikes', 3300.00, 4499.00, 4, CONVERT(NVARCHAR(500), NULL), 1),

        -- Folding Bikes
        (N'Dahon Vybe D7 Folding Bike', N'Whole Bikes', N'Folding Bikes', 14500.00, 18999.00, 1, CONVERT(NVARCHAR(500), NULL), 1),

        -- BMX Bikes
        (N'GT Performer 20-inch BMX Bike', N'Whole Bikes', N'BMX Bikes', 17500.00, 22999.00, 1, CONVERT(NVARCHAR(500), NULL), 1),

        -- Electric Bikes
        (N'Fiido D3 Pro Electric Folding Bike', N'Whole Bikes', N'Electric Bikes', 27000.00, 32999.00, 0, CONVERT(NVARCHAR(500), NULL), 1),

        -- Fat Bikes
        (N'Trinx 26-inch Fat Bike', N'Whole Bikes', N'Fat Bikes', 8500.00, 10999.00, 2, CONVERT(NVARCHAR(500), NULL), 1),


        -- ==========================================
        -- BIKE PARTS
        -- ==========================================

        -- Framesets
        (N'Tsunami SNM100 Track Frameset', N'Bike Parts', N'Framesets', 8000.00, 9999.00, 2, CONVERT(NVARCHAR(500), NULL), 1),
        (N'Mountainpeak EXPERT Alloy Road Frameset', N'Bike Parts', N'Framesets', 10500.00, 13999.00, 1, CONVERT(NVARCHAR(500), NULL), 1),

        -- Cockpit
        (N'UNO Alloy Drop Handlebar 31.8mm', N'Bike Parts', N'Cockpit', 650.00, 899.00, 5, CONVERT(NVARCHAR(500), NULL), 1),
        (N'ZTTO Alloy Stem 31.8mm 90mm', N'Bike Parts', N'Cockpit', 350.00, 499.00, 8, CONVERT(NVARCHAR(500), NULL), 1),

        -- Wheelsets
        (N'Weinmann DP18 700C Road Wheelset', N'Bike Parts', N'Wheelsets', 2500.00, 3299.00, 2, CONVERT(NVARCHAR(500), NULL), 1),
        (N'Sagmit EVO 3.0 29er MTB Wheelset', N'Bike Parts', N'Wheelsets', 3200.00, 4299.00, 1, CONVERT(NVARCHAR(500), NULL), 1),

        -- Drivetrain
        (N'Shimano Tourney TY300 Rear Derailleur', N'Bike Parts', N'Drivetrain', 480.00, 699.00, 4, CONVERT(NVARCHAR(500), NULL), 1),
        (N'Shimano Altus M2000 9-Speed Shifter Set', N'Bike Parts', N'Drivetrain', 1100.00, 1499.00, 3, CONVERT(NVARCHAR(500), NULL), 1),
        (N'KMC Z8.3 8-Speed Chain', N'Bike Parts', N'Drivetrain', 300.00, 449.00, 6, CONVERT(NVARCHAR(500), NULL), 1),

        -- Braking System
        (N'Shimano MT200 Hydraulic Disc Brake Set', N'Bike Parts', N'Braking System', 2200.00, 2999.00, 2, CONVERT(NVARCHAR(500), NULL), 1),
        (N'Tektro MD-M300 Mechanical Disc Brake Set', N'Bike Parts', N'Braking System', 850.00, 1199.00, 2, CONVERT(NVARCHAR(500), NULL), 1),

        -- Miscellaneous
        (N'Maxxis Pace 29x2.10 MTB Tire', N'Bike Parts', N'Miscellaneous', 850.00, 1199.00, 3, CONVERT(NVARCHAR(500), NULL), 1),
        (N'CST Jack Rabbit 29x2.25 MTB Tire', N'Bike Parts', N'Miscellaneous', 750.00, 999.00, 0, CONVERT(NVARCHAR(500), NULL), 1),
        (N'Shimano BB-UN300 Square Taper Bottom Bracket', N'Bike Parts', N'Miscellaneous', 350.00, 499.00, 4, CONVERT(NVARCHAR(500), NULL), 1),


        -- ==========================================
        -- ACCESSORIES
        -- ==========================================

        -- Safety Gear
        (N'RockBros Adult Cycling Helmet', N'Accessories', N'Safety Gear', 650.00, 999.00, 4, CONVERT(NVARCHAR(500), NULL), 1),
        (N'Giro Register MIPS Helmet', N'Accessories', N'Safety Gear', 2300.00, 2999.00, 1, CONVERT(NVARCHAR(500), NULL), 1),

        -- Bike Attachments
        (N'CatEye Velo 9 Wired Bike Computer', N'Accessories', N'Bike Attachments', 650.00, 899.00, 2, CONVERT(NVARCHAR(500), NULL), 1),
        (N'RockBros Alloy Bottle Cage', N'Accessories', N'Bike Attachments', 150.00, 249.00, 8, CONVERT(NVARCHAR(500), NULL), 1),

        -- Security
        (N'Kryptonite Keeper 785 Chain Lock', N'Accessories', N'Security', 1600.00, 2199.00, 1, CONVERT(NVARCHAR(500), NULL), 1),
        (N'RockBros Combination Cable Lock', N'Accessories', N'Security', 220.00, 349.00, 0, CONVERT(NVARCHAR(500), NULL), 1),

        -- Storage
        (N'Topeak Aero Wedge Pack Saddle Bag', N'Accessories', N'Storage', 850.00, 1199.00, 2, CONVERT(NVARCHAR(500), NULL), 1),
        (N'RockBros Rear Rack Bag 15L', N'Accessories', N'Storage', 900.00, 1299.00, 2, CONVERT(NVARCHAR(500), NULL), 1),

        -- Maintenance
        (N'Finish Line Dry Bike Lubricant 120ml', N'Accessories', N'Maintenance', 280.00, 399.00, 5, CONVERT(NVARCHAR(500), NULL), 1),
        (N'Park Tool TL-1.2 Tire Lever Set', N'Accessories', N'Maintenance', 250.00, 349.00, 5, CONVERT(NVARCHAR(500), NULL), 1),

        -- Miscellaneous
        (N'Supacaz Super Sticky Kush Bar Tape', N'Accessories', N'Miscellaneous', 950.00, 1299.00, 3, CONVERT(NVARCHAR(500), NULL), 1),
        (N'RockBros Aluminum Bicycle Bell', N'Accessories', N'Miscellaneous', 180.00, 299.00, 4, CONVERT(NVARCHAR(500), NULL), 1)

    ) AS seed
    (
        ProductName,
        Category,
        SubCategory,
        Capital,
        Price,
        Stocks,
        ImagePath,
        IsActive
    )
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Products AS existing
        WHERE existing.ProductName = seed.ProductName
    );

    COMMIT TRANSACTION;

    PRINT '36 sample products inserted successfully.';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
GO
