using Microsoft.EntityFrameworkCore.Migrations;

namespace HMS.Migrations
{
    public partial class MenuType : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Room_RoomTypeID",
                table: "Room",
                column: "RoomTypeID");

            migrationBuilder.AddForeignKey(
                name: "FK_Room_RoomTypes_RoomTypeID",
                table: "Room",
                column: "RoomTypeID",
                principalTable: "RoomTypes",
                principalColumn: "RoomType_ID",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Room_RoomTypes_RoomTypeID",
                table: "Room");

            migrationBuilder.DropIndex(
                name: "IX_Room_RoomTypeID",
                table: "Room");
        }
    }
}
