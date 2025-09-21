using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Finalproject.Migrations
{
    /// <inheritdoc />
    public partial class AddAllTablesAgain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Electronic devices and gadgets", "Electronics" },
                    { 2, "Books and magazines", "Books" },
                    { 3, "Men and women clothing", "Clothing" },
                    { 4, "Sports equipment and accessories", "Sports" },
                    { 5, "Household items and kitchen tools", "Home & Kitchen" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "FirstName", "LastName", "Password" },
                values: new object[,]
                {
                    { 1, "ahmed@example.com", "Ahmed", "Ali", "12345" },
                    { 2, "sara@example.com", "Sara", "Mohamed", "54321" },
                    { 3, "omar@example.com", "Omar", "Hassan", "67890" },
                    { 4, "laila@example.com", "Laila", "Khaled", "98765" },
                    { 5, "mona@example.com", "Mona", "Said", "11223" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CategoryId", "Description", "ImagePath", "Price", "Quantity", "Title" },
                values: new object[,]
                {
                    { 1, 1, "Gaming Laptop", "laptop.jpg", 15000m, 5, "Laptop" },
                    { 2, 1, "Latest smartphone", "phone.jpg", 8000m, 10, "Smartphone" },
                    { 3, 1, "Wireless headphones", "headphones.jpg", 600m, 20, "Headphones" },
                    { 4, 2, "Learn C# step by step", "csharp.jpg", 250m, 20, "C# Programming" },
                    { 5, 3, "Cotton T-shirt", "tshirt.jpg", 150m, 50, "T-shirt" },
                    { 6, 3, "Blue jeans", "jeans.jpg", 400m, 30, "Jeans" },
                    { 7, 4, "Official size football", "football.jpg", 200m, 15, "Football" },
                    { 8, 4, "Comfortable basketball shoes", "shoes.jpg", 1200m, 8, "Basketball Shoes" },
                    { 9, 5, "Kitchen blender", "blender.jpg", 800m, 12, "Blender" },
                    { 10, 5, "Non-stick cookware set", "cookware.jpg", 1500m, 10, "Cookware Set" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
