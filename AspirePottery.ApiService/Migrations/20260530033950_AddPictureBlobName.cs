using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspirePottery.ApiService.Migrations
{
    /// <inheritdoc />
    public partial class AddPictureBlobName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PictureBlobName",
                table: "PotteryItems",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PictureBlobName",
                table: "PotteryItems");
        }
    }
}
