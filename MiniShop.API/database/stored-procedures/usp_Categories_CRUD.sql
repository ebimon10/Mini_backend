
USE MiniShopDb;
GO

CREATE OR ALTER PROCEDURE usp_Categories_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CategoryId, CategoryName
    FROM Categories
    ORDER BY CategoryName;
END;
GO

CREATE OR ALTER PROCEDURE usp_Categories_GetById
    @CategoryId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CategoryId, CategoryName
    FROM Categories
    WHERE CategoryId = @CategoryId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Categories_Create
    @CategoryName NVARCHAR(100),
    @UserId NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Categories
        (CategoryName, CreatedBy, CreatedOn, UpdatedBy, UpdatedOn)
    VALUES
        (@CategoryName, @UserId, SYSUTCDATETIME(), @UserId, SYSUTCDATETIME());

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CategoryId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Categories_Update
    @CategoryId INT,
    @CategoryName NVARCHAR(100),
    @UserId NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Categories
    SET
        CategoryName = @CategoryName,
        UpdatedBy = @UserId,
        UpdatedOn = SYSUTCDATETIME()
    WHERE CategoryId = @CategoryId;
END;
GO

CREATE OR ALTER PROCEDURE usp_Categories_Delete
    @CategoryId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Categories
    WHERE CategoryId = @CategoryId;
END;
GO
