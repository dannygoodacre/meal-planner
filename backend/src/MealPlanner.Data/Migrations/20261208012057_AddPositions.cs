using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MealPlanner.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPositions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Position",
                table: "MealPlanMeals",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Position",
                table: "MealPlanIngredients",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Position",
                table: "Ingredients",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Backfill roughly today's order: food ID for ingredients, creation order for plan meals.
            migrationBuilder.Sql("""
                UPDATE "Ingredients" AS t SET "Position" = r.pos
                FROM (SELECT "MealId", "FoodId", ROW_NUMBER() OVER (PARTITION BY "MealId" ORDER BY "FoodId") - 1 AS pos FROM "Ingredients") AS r
                WHERE t."MealId" = r."MealId" AND t."FoodId" = r."FoodId";

                UPDATE "MealPlanIngredients" AS t SET "Position" = r.pos
                FROM (SELECT "MealPlanMealId", "FoodId", ROW_NUMBER() OVER (PARTITION BY "MealPlanMealId" ORDER BY "FoodId") - 1 AS pos FROM "MealPlanIngredients") AS r
                WHERE t."MealPlanMealId" = r."MealPlanMealId" AND t."FoodId" = r."FoodId";

                UPDATE "MealPlanMeals" AS t SET "Position" = r.pos
                FROM (SELECT "Id", ROW_NUMBER() OVER (PARTITION BY "MealPlanId" ORDER BY "Id") - 1 AS pos FROM "MealPlanMeals") AS r
                WHERE t."Id" = r."Id";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Position",
                table: "MealPlanMeals");

            migrationBuilder.DropColumn(
                name: "Position",
                table: "MealPlanIngredients");

            migrationBuilder.DropColumn(
                name: "Position",
                table: "Ingredients");
        }
    }
}
