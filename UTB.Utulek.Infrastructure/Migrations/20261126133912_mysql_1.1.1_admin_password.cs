using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UTB.Utulek.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_111_admin_password : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "cfe1b584-c967-4c7f-81b2-89f8db220194",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEEHVQAX4005oBG9XSjDx40MGo+Z1xWptGmSdNff3TKaBoNm+sO9ZRYfKF2jz7bkSIg==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "cfe1b584-c967-4c7f-81b2-89f8db220194",
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPjzRiWsnOQ9PXKLHwVKLCOz37SXhsmU1BIAX+gzYDF+4NEQSei8xVi5Iipv0gChyg==");
        }
    }
}
