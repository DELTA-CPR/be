using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Be.Data.Migrations;
[DbContext(typeof(GameDbContext))]
[Migration("20261209000000_BaseScanToggle")]
public sealed class BaseScanToggle : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => migrationBuilder.AddColumn<bool>(
        name: "Config_AllowBaseScanRespawn", table: "Sessions", type: "boolean", nullable: false, defaultValue: true);
    protected override void Down(MigrationBuilder migrationBuilder) => migrationBuilder.DropColumn(
        name: "Config_AllowBaseScanRespawn", table: "Sessions");
}
