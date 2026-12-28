using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Disposito.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261228135047_Settings : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsAwaitingApproval",
            table: "AspNetUsers",
            type: "boolean",
            nullable: false,
            defaultValue: false
        );

        migrationBuilder.CreateTable(
            name: "ApplicationSettings",
            columns: table => new
            {
                Id = table
                    .Column<int>(type: "integer", nullable: false)
                    .Annotation(
                        "Npgsql:ValueGenerationStrategy",
                        NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                    ),
                IsRegistrationApprovalRequired = table.Column<bool>(
                    type: "boolean",
                    nullable: false
                ),
                PerPersonItemLimit = table.Column<int>(type: "integer", nullable: true),
                PerPersonMegabyteLimit = table.Column<int>(type: "integer", nullable: true),
                CreatedAt = table.Column<DateTime>(
                    type: "timestamp with time zone",
                    nullable: false
                ),
                CreatedBy = table.Column<int>(type: "integer", nullable: false),
                UpdatedAt = table.Column<DateTime>(
                    type: "timestamp with time zone",
                    nullable: false
                ),
                UpdatedBy = table.Column<int>(type: "integer", nullable: false),
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ApplicationSettings", x => x.Id);
            }
        );

        migrationBuilder.InsertData(
            table: "ApplicationSettings",
            columns: new[]
            {
                "Id",
                "CreatedAt",
                "CreatedBy",
                "IsRegistrationApprovalRequired",
                "PerPersonItemLimit",
                "PerPersonMegabyteLimit",
                "UpdatedAt",
                "UpdatedBy",
            },
            values: new object[]
            {
                1,
                new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                0,
                false,
                null,
                null,
                new DateTime(2026, 12, 28, 0, 0, 0, 0, DateTimeKind.Utc),
                0,
            }
        );
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ApplicationSettings");

        migrationBuilder.DropColumn(name: "IsAwaitingApproval", table: "AspNetUsers");
    }
}
