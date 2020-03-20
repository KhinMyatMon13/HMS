using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace HMS.Migrations
{
    public partial class RoomTableCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Room",
                columns: table => new
                {
                    RoomID = table.Column<int>(nullable: false)
                        .Annotation("SqlServer:ValueGenerationStrategy", SqlServerValueGenerationStrategy.IdentityColumn),
                    RoomTypeID = table.Column<int>(nullable: false),
                    RoomName = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    RoomCode = table.Column<string>(type: "varchar(25)", nullable: false),
                    NoOfBed = table.Column<int>(nullable: false),
                    NoOfBedRoom = table.Column<int>(nullable: false),
                    NoOfBathroom = table.Column<int>(nullable: false),
                    ExtraBed = table.Column<bool>(nullable: false),
                    PoolView = table.Column<bool>(nullable: false),
                    MountainView = table.Column<bool>(nullable: false),
                    GardenView = table.Column<bool>(nullable: false),
                    SeaView = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Room", x => x.RoomID);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Room");
        }
    }
}
