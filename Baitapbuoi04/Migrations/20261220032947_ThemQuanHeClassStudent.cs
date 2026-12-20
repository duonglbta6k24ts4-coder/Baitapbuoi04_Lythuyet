
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Baitapbuoi04.Migrations
{
    public partial class ThemQuanHeClassStudent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // B1: Tao bang Classes truoc
            migrationBuilder.CreateTable(
                name: "Classes",
                columns: table => new
                {
                    Id = table.Column<int>(
                        type: "int",
                        nullable: false)
                        .Annotation(
                            "SqlServer:Identity", "1, 1"),

                    Name = table.Column<string>(
                        type: "nvarchar(max)",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey(
                        "PK_Classes",
                        x => x.Id);
                });

            // B2: Tao lop mac dinh cho sinh vien cu
            migrationBuilder.InsertData(
                table: "Classes",
                columns: new[] { "Id", "Name" },
                values: new object[] { 1, "CNTT01" });

            // B3: Them cot ClassId
            // Sinh vien cu se duoc gan vao lop CNTT01
            migrationBuilder.AddColumn<int>(
                name: "ClassId",
                table: "Students",
                type: "int",
                nullable: false,
                defaultValue: 1);

            // B4: Tao Index
            migrationBuilder.CreateIndex(
                name: "IX_Students_ClassId",
                table: "Students",
                column: "ClassId");

            // B5: Tao khoa ngoai
            migrationBuilder.AddForeignKey(
                name: "FK_Students_Classes_ClassId",
                table: "Students",
                column: "ClassId",
                principalTable: "Classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Students_Classes_ClassId",
                table: "Students");

            migrationBuilder.DropIndex(
                name: "IX_Students_ClassId",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "ClassId",
                table: "Students");

            migrationBuilder.DropTable(
                name: "Classes");
        }
    }
}
