using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace API.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixWorkoutSetForeignKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppUserWorkoutSets_AppUserWorkouts_AppUserWorkoutId",
                table: "AppUserWorkoutSets");

            migrationBuilder.DropColumn(
                name: "UserWorkoutId",
                table: "AppUserWorkoutSets");

            migrationBuilder.AlterColumn<int>(
                name: "AppUserWorkoutId",
                table: "AppUserWorkoutSets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_AppUserWorkoutSets_AppUserWorkouts_AppUserWorkoutId",
                table: "AppUserWorkoutSets",
                column: "AppUserWorkoutId",
                principalTable: "AppUserWorkouts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppUserWorkoutSets_AppUserWorkouts_AppUserWorkoutId",
                table: "AppUserWorkoutSets");

            migrationBuilder.AlterColumn<int>(
                name: "AppUserWorkoutId",
                table: "AppUserWorkoutSets",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<int>(
                name: "UserWorkoutId",
                table: "AppUserWorkoutSets",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_AppUserWorkoutSets_AppUserWorkouts_AppUserWorkoutId",
                table: "AppUserWorkoutSets",
                column: "AppUserWorkoutId",
                principalTable: "AppUserWorkouts",
                principalColumn: "Id");
        }
    }
}
