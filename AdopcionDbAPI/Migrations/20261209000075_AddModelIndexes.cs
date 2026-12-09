using AdopcionDbAPI.Context;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace AdopcionDbAPI.Migrations;

[DbContext(typeof(AppDbContext))]
[Migration("20261209000075_AddModelIndexes")]
public sealed class AddModelIndexes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateIndex(
            name: "IX_AdoptionRequests_statusId",
            table: "AdoptionRequests",
            column: "statusId");

        migrationBuilder.CreateIndex(
            name: "IX_Pets_breedId",
            table: "Pets",
            column: "breedId");

        migrationBuilder.CreateIndex(
            name: "IX_Pets_publisherUserId",
            table: "Pets",
            column: "publisherUserId");

        migrationBuilder.CreateIndex(
            name: "IX_Pets_sizeId",
            table: "Pets",
            column: "sizeId");

        migrationBuilder.CreateIndex(
            name: "IX_Pets_speciesId",
            table: "Pets",
            column: "speciesId");

        migrationBuilder.CreateIndex(
            name: "IX_Pets_statusId",
            table: "Pets",
            column: "statusId");

        migrationBuilder.CreateIndex(
            name: "IX_Recommendations_userId",
            table: "Recommendations",
            column: "userId");

        migrationBuilder.CreateIndex(
            name: "IX_Reviews_petId",
            table: "Reviews",
            column: "petId");

        migrationBuilder.CreateIndex(
            name: "IX_Users_roleId",
            table: "Users",
            column: "roleId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_AdoptionRequests_statusId",
            table: "AdoptionRequests");

        migrationBuilder.DropIndex(
            name: "IX_Pets_breedId",
            table: "Pets");

        migrationBuilder.DropIndex(
            name: "IX_Pets_publisherUserId",
            table: "Pets");

        migrationBuilder.DropIndex(
            name: "IX_Pets_sizeId",
            table: "Pets");

        migrationBuilder.DropIndex(
            name: "IX_Pets_speciesId",
            table: "Pets");

        migrationBuilder.DropIndex(
            name: "IX_Pets_statusId",
            table: "Pets");

        migrationBuilder.DropIndex(
            name: "IX_Recommendations_userId",
            table: "Recommendations");

        migrationBuilder.DropIndex(
            name: "IX_Reviews_petId",
            table: "Reviews");

        migrationBuilder.DropIndex(
            name: "IX_Users_roleId",
            table: "Users");
    }
}
