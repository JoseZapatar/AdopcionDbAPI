using AdopcionDbAPI.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AdopcionDbAPI.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261209000050_SeedInitialLookupData")]
public sealed class SeedInitialLookupData : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE [name] = N'Administrador')
                INSERT INTO dbo.Roles ([name]) VALUES (N'Administrador');
            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE [name] = N'Adoptante')
                INSERT INTO dbo.Roles ([name]) VALUES (N'Adoptante');
            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE [name] = N'Publicador')
                INSERT INTO dbo.Roles ([name]) VALUES (N'Publicador');
            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE [name] = N'SolicitantePublicador')
                INSERT INTO dbo.Roles ([name]) VALUES (N'SolicitantePublicador');
            IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE [name] = N'PublicadorRechazado')
                INSERT INTO dbo.Roles ([name]) VALUES (N'PublicadorRechazado');

            IF NOT EXISTS (SELECT 1 FROM dbo.Species WHERE [name] = N'Perro')
                INSERT INTO dbo.Species ([name]) VALUES (N'Perro');
            IF NOT EXISTS (SELECT 1 FROM dbo.Species WHERE [name] = N'Gato')
                INSERT INTO dbo.Species ([name]) VALUES (N'Gato');
            IF NOT EXISTS (SELECT 1 FROM dbo.Species WHERE [name] = N'Aves')
                INSERT INTO dbo.Species ([name]) VALUES (N'Aves');
            IF NOT EXISTS (SELECT 1 FROM dbo.Species WHERE [name] = N'Conejo')
                INSERT INTO dbo.Species ([name]) VALUES (N'Conejo');
            IF NOT EXISTS (SELECT 1 FROM dbo.Species WHERE [name] = N'Roedor')
                INSERT INTO dbo.Species ([name]) VALUES (N'Roedor');

            IF NOT EXISTS (SELECT 1 FROM dbo.Sizes WHERE [name] = N'Pequeño')
                INSERT INTO dbo.Sizes ([name]) VALUES (N'Pequeño');
            IF NOT EXISTS (SELECT 1 FROM dbo.Sizes WHERE [name] = N'Mediano')
                INSERT INTO dbo.Sizes ([name]) VALUES (N'Mediano');
            IF NOT EXISTS (SELECT 1 FROM dbo.Sizes WHERE [name] = N'Grande')
                INSERT INTO dbo.Sizes ([name]) VALUES (N'Grande');

            IF NOT EXISTS (SELECT 1 FROM dbo.PetStatuses WHERE [name] = N'Disponible')
                INSERT INTO dbo.PetStatuses ([name]) VALUES (N'Disponible');
            IF NOT EXISTS (SELECT 1 FROM dbo.PetStatuses WHERE [name] = N'Adoptado')
                INSERT INTO dbo.PetStatuses ([name]) VALUES (N'Adoptado');
            IF NOT EXISTS (SELECT 1 FROM dbo.PetStatuses WHERE [name] = N'En tratamiento')
                INSERT INTO dbo.PetStatuses ([name]) VALUES (N'En tratamiento');
            IF NOT EXISTS (SELECT 1 FROM dbo.PetStatuses WHERE [name] = N'No disponible')
                INSERT INTO dbo.PetStatuses ([name]) VALUES (N'No disponible');

            IF NOT EXISTS (SELECT 1 FROM dbo.RequestStatuses WHERE [name] = N'Pendiente')
                INSERT INTO dbo.RequestStatuses ([name]) VALUES (N'Pendiente');
            IF NOT EXISTS (SELECT 1 FROM dbo.RequestStatuses WHERE [name] = N'Aprobada')
                INSERT INTO dbo.RequestStatuses ([name]) VALUES (N'Aprobada');
            IF NOT EXISTS (SELECT 1 FROM dbo.RequestStatuses WHERE [name] = N'Rechazada')
                INSERT INTO dbo.RequestStatuses ([name]) VALUES (N'Rechazada');
            IF NOT EXISTS (SELECT 1 FROM dbo.RequestStatuses WHERE [name] = N'Cancelada')
                INSERT INTO dbo.RequestStatuses ([name]) VALUES (N'Cancelada');
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
    }
}
