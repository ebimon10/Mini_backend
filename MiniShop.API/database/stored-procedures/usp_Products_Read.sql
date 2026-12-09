USE MiniShopDb;
GO

CREATE OR ALTER PROCEDURE usp_Products_GetAll
    @CategoryId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.ProductId,
        p.CategoryId,
        c.CategoryName,
        p.ProductName,
        p.ProductDescription,
        p.Price,
        pi.ProductImageId,
        pi.ImagePath
    FROM Products p
    INNER JOIN Categories c ON p.CategoryId = c.CategoryId
    LEFT JOIN ProductImages pi ON p.ProductId = pi.ProductId
    WHERE (@CategoryId IS NULL OR p.CategoryId = @CategoryId)
    ORDER BY p.ProductId DESC, pi.ProductImageId ASC;
END;
GO

CREATE OR ALTER PROCEDURE usp_Products_GetById
    @ProductId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.ProductId,
        p.CategoryId,
        c.CategoryName,
        p.ProductName,
        p.ProductDescription,
        p.Price,
        pi.ProductImageId,
        pi.ImagePath
    FROM Products p
    INNER JOIN Categories c ON p.CategoryId = c.CategoryId
    LEFT JOIN ProductImages pi ON p.ProductId = pi.ProductId
    WHERE p.ProductId = @ProductId
    ORDER BY pi.ProductImageId ASC;
END;
GO