using System;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AdopcionDbAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    tableName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    actionName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    recordId = table.Column<int>(type: "int", nullable: true),
                    userName = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false, defaultValueSql: "(suser_sname())")
                        .Annotation("Relational:DefaultConstraintName", "DF_AuditLogs_UserName"),
                    actionDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysdatetime())")
                        .Annotation("Relational:DefaultConstraintName", "DF_AuditLogs_ActionDate"),
                    details = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "PetStatuses",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__PetStatu__3213E83F784C9F3F", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "RequestStatuses",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__RequestS__3213E83F8EE9D044", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Roles__3213E83F2B909C37", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Sizes",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Sizes__3213E83F73A1E2B7", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Species",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Species__3213E83F8EA5E937", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    roleId = table.Column<int>(type: "int", nullable: false, defaultValue: 2),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    passwordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Users__3213E83FE4D2ECFA", x => x.id);
                    table.ForeignKey(
                        name: "FK_Users_Roles",
                        column: x => x.roleId,
                        principalTable: "Roles",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Breeds",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    speciesId = table.Column<int>(type: "int", nullable: false),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Breeds__3213E83F1F23554A", x => x.id);
                    table.ForeignKey(
                        name: "FK_Breeds_Species",
                        column: x => x.speciesId,
                        principalTable: "Species",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Adopters",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userId = table.Column<int>(type: "int", nullable: false),
                    phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    address = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    city = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    housingType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    hasOtherPets = table.Column<bool>(type: "bit", nullable: false),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    updatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Adopters__3213E83F2B710420", x => x.id);
                    table.ForeignKey(
                        name: "FK_Adopters_Users",
                        column: x => x.userId,
                        principalTable: "Users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "PublisherRequests",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userId = table.Column<int>(type: "int", nullable: false),
                    status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Pendiente"),
                    requestedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    reviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    reviewedByUserId = table.Column<int>(type: "int", nullable: true),
                    decisionNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    identificationImageData = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    identificationImageContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PublisherRequests", x => x.id);
                    table.ForeignKey(
                        name: "FK_PublisherRequests_ReviewedByUser",
                        column: x => x.reviewedByUserId,
                        principalTable: "Users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_PublisherRequests_Users",
                        column: x => x.userId,
                        principalTable: "Users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "Recommendations",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userId = table.Column<int>(type: "int", nullable: true),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Pendiente"),
                    adminNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    reviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recommendations", x => x.id);
                    table.ForeignKey(
                        name: "FK_Recommendations_Users",
                        column: x => x.userId,
                        principalTable: "Users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Pets",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    speciesId = table.Column<int>(type: "int", nullable: false),
                    sizeId = table.Column<int>(type: "int", nullable: false),
                    statusId = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    publisherUserId = table.Column<int>(type: "int", nullable: true),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    updatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    birthDate = table.Column<DateOnly>(type: "date", nullable: true),
                    breedId = table.Column<int>(type: "int", nullable: true),
                    isVaccinated = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    isSterilized = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    isDewormed = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    medicalNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    rescuedAt = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Pets__3213E83FD4D078A0", x => x.id);
                    table.ForeignKey(
                        name: "FK_Pets_Breeds",
                        column: x => x.breedId,
                        principalTable: "Breeds",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_Pets_PetStatuses",
                        column: x => x.statusId,
                        principalTable: "PetStatuses",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_Pets_Sizes",
                        column: x => x.sizeId,
                        principalTable: "Sizes",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_Pets_Species",
                        column: x => x.speciesId,
                        principalTable: "Species",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_Pets_Users_publisherUserId",
                        column: x => x.publisherUserId,
                        principalTable: "Users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "AdoptionRequests",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    adopterId = table.Column<int>(type: "int", nullable: false),
                    petId = table.Column<int>(type: "int", nullable: false),
                    message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())"),
                    updatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    statusId = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    reviewedByUserId = table.Column<int>(type: "int", nullable: true),
                    reviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    decisionNotes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Adoption__3213E83F9E71C7F3", x => x.id);
                    table.ForeignKey(
                        name: "FK_AdoptionRequests_Adopters",
                        column: x => x.adopterId,
                        principalTable: "Adopters",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_AdoptionRequests_Pets",
                        column: x => x.petId,
                        principalTable: "Pets",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_AdoptionRequests_RequestStatuses",
                        column: x => x.statusId,
                        principalTable: "RequestStatuses",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_AdoptionRequests_ReviewedByUser",
                        column: x => x.reviewedByUserId,
                        principalTable: "Users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "PetImages",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    petId = table.Column<int>(type: "int", nullable: false),
                    imageData = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    imageContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    isPrimary = table.Column<bool>(type: "bit", nullable: false),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__PetImage__3213E83F3A04A786", x => x.id);
                    table.ForeignKey(
                        name: "FK_PetImages_Pets",
                        column: x => x.petId,
                        principalTable: "Pets",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    userId = table.Column<int>(type: "int", nullable: false),
                    petId = table.Column<int>(type: "int", nullable: false),
                    rating = table.Column<int>(type: "int", nullable: false),
                    comment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(sysutcdatetime())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Reviews__3213E83F654BB929", x => x.id);
                    table.ForeignKey(
                        name: "FK_Reviews_Pets",
                        column: x => x.petId,
                        principalTable: "Pets",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_Reviews_Users",
                        column: x => x.userId,
                        principalTable: "Users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "UQ__Adopters__CB9A1CFED694980F",
                table: "Adopters",
                column: "userId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AdoptionRequests_ReviewedByUserId",
                table: "AdoptionRequests",
                column: "reviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "UX_AdoptionRequests_AdopterPet_Pending",
                table: "AdoptionRequests",
                columns: new[] { "adopterId", "petId" },
                unique: true,
                filter: "([statusId]=(1))");

            migrationBuilder.CreateIndex(
                name: "UX_AdoptionRequests_OneApprovedPerPet",
                table: "AdoptionRequests",
                column: "petId",
                unique: true,
                filter: "([statusId]=(2))");

            migrationBuilder.CreateIndex(
                name: "UQ_Breeds_Species_Name",
                table: "Breeds",
                columns: new[] { "speciesId", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_PetImages_OnePrimaryPerPet",
                table: "PetImages",
                column: "petId",
                unique: true,
                filter: "([isPrimary]=(1))");

            migrationBuilder.CreateIndex(
                name: "UQ__PetStatu__72E12F1B1481EED0",
                table: "PetStatuses",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PublisherRequests_ReviewedByUserId",
                table: "PublisherRequests",
                column: "reviewedByUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PublisherRequests_UserId",
                table: "PublisherRequests",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "UX_PublisherRequests_User_Pending",
                table: "PublisherRequests",
                column: "userId",
                unique: true,
                filter: "([status]=N'Pendiente')");

            migrationBuilder.CreateIndex(
                name: "UQ__RequestS__72E12F1B98AE630A",
                table: "RequestStatuses",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UX_Reviews_User_Pet",
                table: "Reviews",
                columns: new[] { "userId", "petId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Roles__72E12F1BE92F9CD4",
                table: "Roles",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Sizes__72E12F1B9D84A21E",
                table: "Sizes",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Species__72E12F1BE38FA7EB",
                table: "Species",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__Users__AB6E616449033E67",
                table: "Users",
                column: "email",
                unique: true);

            var assembly = typeof(InitialCreate).Assembly;
            using var stream = assembly.GetManifestResourceStream(
                "AdopcionDbAPI.Database.InitialApplicationObjects.sql")
                ?? throw new InvalidOperationException(
                    "No se encontro el recurso SQL de objetos iniciales.");
            using var reader = new StreamReader(stream);
            var script = reader.ReadToEnd();

            foreach (var batch in Regex.Split(
                script,
                @"^\s*GO\s*$",
                RegexOptions.Multiline | RegexOptions.IgnoreCase))
            {
                var sql = batch.Trim();
                if (sql.Length > 0)
                    migrationBuilder.Sql(sql);
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.trg_AdoptionRequests_Audit_Delete;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.trg_AdoptionRequests_AutoPetStatus;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.trg_Audit_AdoptionRequests_Delete;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.trg_Audit_Users_Insert;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.trg_Control_AdoptionApproval;");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS dbo.trg_Pets_Audit_Insert;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_AdoptersProfile;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_AdoptionRequestDetails;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_AvailablePets;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_ExecutiveAdoptionReport;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_PetReviewSummary;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_PublisherRequestDetails;");
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_RecommendationsInbox;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.usp_DeleteAdoptionRequest;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.usp_GenerateAdoptionReport;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.usp_RegisterAdopter;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.usp_RegisterAdoptionRequest;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.usp_RegisterPet;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.usp_UpdatePetInfo;");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS dbo.fn_AdoptionHistoryByAdopter;");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS dbo.fn_IsPetAvailable;");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS dbo.fn_PetsBySpecies;");
            migrationBuilder.Sql("DROP FUNCTION IF EXISTS dbo.fn_CalculatePetAge;");

            migrationBuilder.DropTable(
                name: "AdoptionRequests");

            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "PetImages");

            migrationBuilder.DropTable(
                name: "PublisherRequests");

            migrationBuilder.DropTable(
                name: "Recommendations");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Adopters");

            migrationBuilder.DropTable(
                name: "RequestStatuses");

            migrationBuilder.DropTable(
                name: "Pets");

            migrationBuilder.DropTable(
                name: "Breeds");

            migrationBuilder.DropTable(
                name: "PetStatuses");

            migrationBuilder.DropTable(
                name: "Sizes");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Species");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
