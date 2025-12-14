using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Database.Migrations;

/// <inheritdoc />
public partial class AddedSomething : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        
        migrationBuilder.DropColumn(
            name: "labels",
            schema: "dbo",
            table: "todo_items");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        ArgumentNullException.ThrowIfNull(migrationBuilder);
        
        migrationBuilder.AddColumn<string>(
            name: "labels",
            schema: "dbo",
            table: "todo_items",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }
}
