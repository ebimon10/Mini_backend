USE MiniShopDb;
GO

CREATE OR ALTER PROCEDURE usp_CartItems_GetByUserId
    @UserId NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ci.CartItemId,
        ci.ProductId,
        p.ProductName,
        p.Price AS UnitPrice,
        ci.Quantity,
        CAST(ci.Quantity * p.Price AS DECIMAL(18,2)) AS LineTotal,
        (
            SELECT TOP 1 pi.ImagePath
            FROM ProductImages pi
            WHERE pi.ProductId = p.ProductId
            ORDER BY pi.ProductImageId
        ) AS PrimaryImagePath
    FROM CartItems ci
    INNER JOIN Products p ON ci.ProductId = p.ProductId
    WHERE ci.UserId = @UserId
    ORDER BY ci.CartItemId ASC;
END;
GO