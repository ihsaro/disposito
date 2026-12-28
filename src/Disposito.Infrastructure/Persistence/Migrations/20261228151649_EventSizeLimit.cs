using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Disposito.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261228151649_EventSizeLimit : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "PerPersonItemLimit", table: "ApplicationSettings");

        migrationBuilder.DropColumn(name: "PerPersonMegabyteLimit", table: "ApplicationSettings");

        migrationBuilder.AddColumn<int>(
            name: "PerPersonMegabyteLimit",
            table: "Event",
            type: "integer",
            nullable: true
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "PerPersonMegabyteLimit", table: "Event");

        migrationBuilder.AddColumn<int>(
            name: "PerPersonItemLimit",
            table: "ApplicationSettings",
            type: "integer",
            nullable: true
        );

        migrationBuilder.AddColumn<int>(
            name: "PerPersonMegabyteLimit",
            table: "ApplicationSettings",
            type: "integer",
            nullable: true
        );

        migrationBuilder.UpdateData(
            table: "ApplicationSettings",
            keyColumn: "Id",
            keyValue: 1,
            columns: new[] { "PerPersonItemLimit", "PerPersonMegabyteLimit" },
            values: new object[] { null, null }
        );
    }
}
