using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryOrderSystem.Core.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Stock = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Invoices",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InvoiceDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Invoices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Invoices_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Invoices_OrderId",
                table: "Invoices",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ProductId",
                table: "Orders",
                column: "ProductId");

            migrationBuilder.Sql(@"
                CREATE TRIGGER TR_Orders_UpdateStock
                ON Orders
                AFTER INSERT
                AS
                BEGIN
                    UPDATE p
                    SET p.Stock = p.Stock - i.Quantity
                    FROM Products p
                    INNER JOIN inserted i ON p.Id = i.ProductId
                END
            ");

            migrationBuilder.Sql(@"
                CREATE TABLE InvoiceAuditLogs (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    InvoiceId INT NOT NULL,
                    Message NVARCHAR(255) NOT NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
                );
            ");

            migrationBuilder.Sql(@"
                CREATE TRIGGER TR_Invoices_AuditLog
                ON Invoices
                AFTER INSERT
                AS
                BEGIN
                    INSERT INTO InvoiceAuditLogs (InvoiceId, Message)
                    SELECT i.Id, 'Invoice generated for amount: ' + CAST(i.TotalAmount AS NVARCHAR(50))
                    FROM inserted i
                END
            ");

            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_GetTopSellingProducts
                AS
                BEGIN
                    SELECT TOP 5 p.Name, SUM(o.Quantity) AS TotalSold
                    FROM Products p
                    INNER JOIN Orders o ON p.Id = o.ProductId
                    GROUP BY p.Name
                    ORDER BY TotalSold DESC
                END
            ");

            migrationBuilder.Sql(@"
                CREATE PROCEDURE sp_GetMonthlyRevenue
                AS
                BEGIN
                    SELECT YEAR(InvoiceDate) AS [Year], MONTH(InvoiceDate) AS [Month], SUM(TotalAmount) AS Revenue
                    FROM Invoices
                    GROUP BY YEAR(InvoiceDate), MONTH(InvoiceDate)
                    ORDER BY [Year] DESC, [Month] DESC
                END
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetMonthlyRevenue");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS sp_GetTopSellingProducts");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS TR_Invoices_AuditLog");
            migrationBuilder.Sql("DROP TABLE IF EXISTS InvoiceAuditLogs");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS TR_Orders_UpdateStock");

            migrationBuilder.DropTable(
                name: "Invoices");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
