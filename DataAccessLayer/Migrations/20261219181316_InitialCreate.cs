using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductID = table.Column<Guid>(type: "char(36)", nullable: false),
                    ProductName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    UnitPrice = table.Column<double>(type: "double", nullable: true),
                    QuantityInStock = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductID);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductID", "Category", "ProductName", "QuantityInStock", "UnitPrice" },
                values: new object[,]
                {
                    { new Guid("1a2b3c4d-5e6f-4a1b-8c2d-3e4f5a6b7c8d"), "Furniture", "Office Chair", 40, 189.5 },
                    { new Guid("8f3c6b1e-2a4d-4c1f-9b7e-1d2a3c4b5e6f"), "Electronics", "Laptop", 25, 1299.99 },
                    { new Guid("9e8d7c6b-5a4f-4e3d-ac2b-1f0e9d8c7b6a"), "Groceries", "Coffee Beans 1kg", 120, 24.899999999999999 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
