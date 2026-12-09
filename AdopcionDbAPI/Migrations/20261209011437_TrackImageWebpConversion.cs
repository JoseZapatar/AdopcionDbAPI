using AdopcionDbAPI.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AdopcionDbAPI.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261209011437_TrackImageWebpConversion")]
public sealed class TrackImageWebpConversion : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        throw new NotSupportedException(
            "La conversión de imágenes a WebP no se puede revertir.");
    }
}
