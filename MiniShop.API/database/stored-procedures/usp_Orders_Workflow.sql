USE MiniShopDb;
GO

CREATE OR ALTER PROCEDURE usp_Orders_PlaceFromCart
    @UserId NVARCHAR(450)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM CartItems
            WHERE UserId = @UserId
        )
        BEGIN
            RAISERROR('Cart is empty.', 16, 1);
        END

        DECLARE @Total DECIMAL(18,2);

        SELECT @Total = SUM(ci.Quantity * p.Price)
        FROM CartItems ci
        INNER JOIN Products p ON ci.ProductId = p.ProductId
        WHERE ci.UserId = @UserId;

        INSERT INTO Orders (
            UserId,
            Status,
            TotalAmount,
            AdminRemarks,
            CreatedBy,
            CreatedOn,
            UpdatedBy,
            UpdatedOn
        )
        VALUES (
            @UserId,
            N'PendingApproval',
            @Total,
            NULL,
            @UserId,
            SYSUTCDATETIME(),
            @UserId,
            SYSUTCDATETIME()
        );

        DECLARE @OrderId INT = CAST(SCOPE_IDENTITY() AS INT);

        INSERT INTO OrderItems (
            OrderId,
            ProductId,
            Quantity,
            UnitPrice,
            CreatedBy,
            CreatedOn,
            UpdatedBy,
            UpdatedOn
        )
        SELECT
            @OrderId,
            ci.ProductId,
            ci.Quantity,
            p.Price,
            @UserId,
            SYSUTCDATETIME(),
            @UserId,
            SYSUTCDATETIME()
        FROM CartItems ci
        INNER JOIN Products p ON ci.ProductId = p.ProductId
        WHERE ci.UserId = @UserId;

        DELETE FROM CartItems
        WHERE UserId = @UserId;

        COMMIT TRANSACTION;

        SELECT @OrderId AS OrderId;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE usp_Orders_Approve
    @OrderId INT,
    @AdminUserId NVARCHAR(450),
    @Remarks NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM Orders
            WHERE OrderId = @OrderId
              AND Status = N'PendingApproval'
        )
            RAISERROR('Order not found or not pending approval.', 16, 1);

        UPDATE Orders
        SET
            Status = N'Placed',
            AdminRemarks = @Remarks,
            UpdatedBy = @AdminUserId,
            UpdatedOn = SYSUTCDATETIME()
        WHERE OrderId = @OrderId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE usp_Orders_Reject
    @OrderId INT,
    @AdminUserId NVARCHAR(450),
    @Remarks NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (
            SELECT 1
            FROM Orders
            WHERE OrderId = @OrderId
              AND Status = N'PendingApproval'
        )
            RAISERROR('Order not found or not pending approval.', 16, 1);

        UPDATE Orders
        SET
            Status = N'Rejected',
            AdminRemarks = @Remarks,
            UpdatedBy = @AdminUserId,
            UpdatedOn = SYSUTCDATETIME()
        WHERE OrderId = @OrderId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END;
GO

CREATE OR ALTER PROCEDURE usp_Orders_GetWithItems
    @UserId NVARCHAR(450) = NULL,
    @Status NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        o.OrderId,
        o.UserId,
        u.FullName AS CustomerName,
        u.Email AS CustomerEmail,
        o.Status,
        o.TotalAmount,
        o.AdminRemarks,
        o.CreatedOn,
        oi.OrderItemId,
        oi.ProductId,
        p.ProductName,
        oi.Quantity,
        oi.UnitPrice,
        CAST(oi.Quantity * oi.UnitPrice AS DECIMAL(18,2)) AS LineTotal
    FROM Orders o
    INNER JOIN AspNetUsers u ON o.UserId = u.Id
    INNER JOIN OrderItems oi ON o.OrderId = oi.OrderId
    INNER JOIN Products p ON oi.ProductId = p.ProductId
    WHERE
        (@UserId IS NULL OR o.UserId = @UserId)
        AND (@Status IS NULL OR o.Status = @Status)
    ORDER BY o.OrderId DESC, oi.OrderItemId ASC;
END;
GO