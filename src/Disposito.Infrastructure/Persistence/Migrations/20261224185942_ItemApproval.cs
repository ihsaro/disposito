using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Disposito.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261224185942_ItemApproval : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsApproved",
            table: "Item",
            type: "boolean",
            nullable: false,
            defaultValue: false
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "IsApproved", table: "Item");
    }
}
