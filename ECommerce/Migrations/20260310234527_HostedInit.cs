using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerce.Migrations
{
    /// <inheritdoc />
    public partial class HostedInit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TbCategory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Photo = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbCategory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbReview",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Supject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbReview", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbUser",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsAdmin = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbUser", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TbProduct",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    Photo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CatId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbProduct", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbProduct_TbCategory",
                        column: x => x.CatId,
                        principalTable: "TbCategory",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TbOrder",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbOrder_TbUser",
                        column: x => x.UserId,
                        principalTable: "TbUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TbCart",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    productId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbCart", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbCart_TbProduct",
                        column: x => x.productId,
                        principalTable: "TbProduct",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TbProductImage",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbProductImage", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbProductImage_TbProduct",
                        column: x => x.ProductId,
                        principalTable: "TbProduct",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TbOrderItem",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TbOrderItem", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TbOrderItem_TbOrder",
                        column: x => x.OrderId,
                        principalTable: "TbOrder",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TbOrderItem_TbProduct",
                        column: x => x.ProductId,
                        principalTable: "TbProduct",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TbCart_productId",
                table: "TbCart",
                column: "productId");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrder_UserId",
                table: "TbOrder",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrderItem_OrderId",
                table: "TbOrderItem",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_TbOrderItem_ProductId",
                table: "TbOrderItem",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_TbProduct_CatId",
                table: "TbProduct",
                column: "CatId");

            migrationBuilder.CreateIndex(
                name: "IX_TbProductImage_ProductId",
                table: "TbProductImage",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_TbUser_Email",
                table: "TbUser",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TbCart");

            migrationBuilder.DropTable(
                name: "TbOrderItem");

            migrationBuilder.DropTable(
                name: "TbProductImage");

            migrationBuilder.DropTable(
                name: "TbReview");

            migrationBuilder.DropTable(
                name: "TbOrder");

            migrationBuilder.DropTable(
                name: "TbProduct");

            migrationBuilder.DropTable(
                name: "TbUser");

            migrationBuilder.DropTable(
                name: "TbCategory");
        }
    }
}
