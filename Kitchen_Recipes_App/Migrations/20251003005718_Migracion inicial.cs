using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Kitchen_Recipes_App.Migrations
{
    /// <inheritdoc />
    public partial class Migracioninicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Recipes",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    recipeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    preparationTime = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recipes", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Ingredients",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ingredientName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    quantity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    measurementUnit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    recipeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.id);
                    table.ForeignKey(
                        name: "FK_Ingredients_Recipes_recipeId",
                        column: x => x.recipeId,
                        principalTable: "Recipes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PreparationSteps",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    stepDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    stepOrder = table.Column<int>(type: "int", nullable: false),
                    recipeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreparationSteps", x => x.id);
                    table.ForeignKey(
                        name: "FK_PreparationSteps_Recipes_recipeId",
                        column: x => x.recipeId,
                        principalTable: "Recipes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "id", "description", "preparationTime", "recipeName" },
                values: new object[,]
                {
                    { 1, "Ensalada clásica con pollo, lechuga y aderezo césar", 20, "Ensalada César" },
                    { 2, "Pasta con salsa de crema, huevo y queso parmesano", 30, "Pasta Carbonara" },
                    { 3, "Sopa ligera de tomate con albahaca", 40, "Sopa de tomate" }
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "id", "ingredientName", "measurementUnit", "quantity", "recipeId" },
                values: new object[,]
                {
                    { 1, "Lechuga romana", "Unidad", "1", 1 },
                    { 2, "Pollo a la parrilla", "Gramos", "200", 1 },
                    { 3, "Aderezo César", "Mililitros", "50", 1 },
                    { 4, "Pasta espagueti", "Gramos", "250", 2 },
                    { 5, "Crema de leche", "Mililitros", "100", 2 },
                    { 6, "Huevo", "Unidad", "1", 2 },
                    { 7, "Queso parmesano", "Gramos", "50", 2 },
                    { 8, "Tomates frescos", "Gramos", "500", 3 },
                    { 9, "Albahaca", "Hojas", "5", 3 }
                });

            migrationBuilder.InsertData(
                table: "PreparationSteps",
                columns: new[] { "id", "recipeId", "stepDescription", "stepOrder" },
                values: new object[,]
                {
                    { 1, 1, "Lavar la lechuga romana y cortarla en trozos", 1 },
                    { 2, 1, "Asar el pollo a la parrilla y cortarlo en tiras", 2 },
                    { 3, 1, "Mezclar la lechuga, el pollo y el aderezo césar", 3 },
                    { 4, 2, "Cocer la pasta en agua hirviendo con sal.", 1 },
                    { 5, 2, "Mezclar el huevo, la crema y el queso parmesano", 2 },
                    { 6, 2, "Añadir la mezcla a la pasta caliente", 3 },
                    { 7, 3, "Cortar los tomates y hervirlos hasta que se ablanden", 1 },
                    { 8, 3, "Licuar los tomates y agregar albahaca", 2 },
                    { 9, 3, "Cocinar por 10 minutos y servir caliente", 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_recipeId",
                table: "Ingredients",
                column: "recipeId");

            migrationBuilder.CreateIndex(
                name: "IX_PreparationSteps_recipeId",
                table: "PreparationSteps",
                column: "recipeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ingredients");

            migrationBuilder.DropTable(
                name: "PreparationSteps");

            migrationBuilder.DropTable(
                name: "Recipes");
        }
    }
}
