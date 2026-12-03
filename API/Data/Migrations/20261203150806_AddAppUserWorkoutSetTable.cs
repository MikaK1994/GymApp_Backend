using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAppUserWorkoutSetTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AppUserWorkoutSets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Sets = table.Column<int>(type: "INTEGER", nullable: false),
                    Reps = table.Column<int>(type: "INTEGER", nullable: false),
                    UserWorkoutId = table.Column<int>(type: "INTEGER", nullable: false),
                    ExerciseId = table.Column<int>(type: "INTEGER", nullable: false),
                    AppUserWorkoutId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AppUserWorkoutSets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AppUserWorkoutSets_AppUserWorkouts_AppUserWorkoutId",
                        column: x => x.AppUserWorkoutId,
                        principalTable: "AppUserWorkouts",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AppUserWorkoutSets_Exercises_ExerciseId",
                        column: x => x.ExerciseId,
                        principalTable: "Exercises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AppUserWorkoutSets_AppUserWorkoutId",
                table: "AppUserWorkoutSets",
                column: "AppUserWorkoutId");

            migrationBuilder.CreateIndex(
                name: "IX_AppUserWorkoutSets_ExerciseId",
                table: "AppUserWorkoutSets",
                column: "ExerciseId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AppUserWorkoutSets");
        }
    }
}
