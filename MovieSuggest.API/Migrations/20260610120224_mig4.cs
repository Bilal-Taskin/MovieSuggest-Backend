using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovieSuggest.API.Migrations
{
    /// <inheritdoc />
    public partial class mig4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MoviePosterPath",
                table: "WatchedMovies",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MoviePosterPath",
                table: "WatchedMovies");
        }
    }
}
